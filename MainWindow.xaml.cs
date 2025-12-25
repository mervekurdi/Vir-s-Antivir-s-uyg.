using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using System.IO;
using VirusAntivirusApp.Models;
using VirusAntivirusApp.Services;
using System.Windows.Threading;

namespace VirusAntivirusApp
{
    public partial class MainWindow : Window
    {
        private VirusScanner _scanner;
        private CancellationTokenSource? _cancellationTokenSource;
        private bool _isScanning;

        public MainWindow()
        {
            InitializeComponent();
            _scanner = new VirusScanner();
            _isScanning = false;
            UpdateUI();
        }

        private void SelectFileButton_Click(object sender, RoutedEventArgs e)
        {
            if (_isScanning)
            {
                ShowStatusMessage("⚠️ Lütfen önce taramayı tamamlayın veya iptal edin.", "warning");
                return;
            }

            var openFileDialog = new OpenFileDialog
            {
                Title = "Taranacak Dosyayı Seçin",
                Filter = "Tüm Dosyalar (*.*)|*.*",
                Multiselect = false
            };

            if (openFileDialog.ShowDialog() == true)
            {
                FilePathTextBox.Text = openFileDialog.FileName;
                ClearResults();
            }
        }

        private void SelectFolderButton_Click(object sender, RoutedEventArgs e)
        {
            if (_isScanning)
            {
                ShowStatusMessage("⚠️ Lütfen önce taramayı tamamlayın veya iptal edin.", "warning");
                return;
            }

            using (var dialog = new System.Windows.Forms.FolderBrowserDialog())
            {
                dialog.Description = "Taranacak Klasörü Seçin";
                dialog.ShowNewFolderButton = false;

                if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    FilePathTextBox.Text = dialog.SelectedPath;
                    ClearResults();
                }
            }
        }

        private async void ScanButton_Click(object sender, RoutedEventArgs e)
        {
            if (_isScanning)
            {
                ShowStatusMessage("⚠️ Tarama zaten devam ediyor.", "warning");
                return;
            }

            var path = FilePathTextBox.Text?.Trim();
            if (string.IsNullOrEmpty(path) || path == "Dosya veya klasör seçin...")
            {
                ShowStatusMessage("❌ Lütfen önce bir dosya veya klasör seçin.", "error");
                return;
            }

            if (!File.Exists(path) && !Directory.Exists(path))
            {
                ShowStatusMessage("❌ Seçilen dosya veya klasör bulunamadı.", "error");
                return;
            }

            _isScanning = true;
            _cancellationTokenSource = new CancellationTokenSource();
            UpdateUI();

            ClearResults();
            ProgressContainer.Visibility = Visibility.Visible;
            ProgressBar.Value = 0;
            ProgressText.Text = "Taranıyor...";

            try
            {
                var progress = new Progress<int>(value =>
                {
                    ProgressBar.Value = value;
                    ProgressText.Text = $"Taranıyor... %{value}";
                });

                List<ScanResult> results;

                if (File.Exists(path))
                {
                    results = await _scanner.ScanFileAsync(path, progress, _cancellationTokenSource.Token);
                }
                else
                {
                    results = await _scanner.ScanDirectoryAsync(path, progress, _cancellationTokenSource.Token);
                }

                if (!_cancellationTokenSource.Token.IsCancellationRequested)
                {
                    DisplayResults(results);
                    var threatCount = results.Count(r => r.IsThreat);
                    var cleanCount = results.Count(r => !r.IsThreat);

                    if (threatCount > 0)
                    {
                        ShowStatusMessage($"⚠️ Tarama tamamlandı! {threatCount} tehlikeli dosya bulundu, {cleanCount} dosya temiz.", "warning");
                    }
                    else
                    {
                        ShowStatusMessage($"✅ Tarama tamamlandı! Tüm dosyalar temiz. ({cleanCount} dosya)", "success");
                    }
                }
                else
                {
                    ShowStatusMessage("⏹️ Tarama iptal edildi.", "info");
                }
            }
            catch (OperationCanceledException)
            {
                ShowStatusMessage("⏹️ Tarama iptal edildi.", "info");
            }
            catch (Exception ex)
            {
                ShowStatusMessage($"❌ Hata oluştu: {ex.Message}", "error");
            }
            finally
            {
                _isScanning = false;
                UpdateUI();
                ProgressContainer.Visibility = Visibility.Collapsed;
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            if (_isScanning && _cancellationTokenSource != null)
            {
                _cancellationTokenSource.Cancel();
                ShowStatusMessage("⏹️ Tarama iptal ediliyor...", "info");
            }
        }

        private void DisplayResults(List<ScanResult> results)
        {
            ResultsDataGrid.ItemsSource = null;
            ResultsDataGrid.ItemsSource = results;
            
            ResultCountText.Text = $" ({results.Count} dosya)";
            
            // Tehdit sayısını güncelle
            var threatCount = results.Count(r => r.IsThreat);
            if (threatCount > 0)
            {
                ResultCountText.Text += $" - {threatCount} tehlikeli";
                ResultCountText.Foreground = new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Color.FromRgb(244, 67, 54)); // Danger color
            }
        }

        private void ClearResults()
        {
            ResultsDataGrid.ItemsSource = null;
            ResultCountText.Text = " (0 dosya)";
            StatusMessageContainer.Visibility = Visibility.Collapsed;
        }

        private void ShowStatusMessage(string message, string type)
        {
            StatusMessage.Text = message;
            StatusMessageContainer.Visibility = Visibility.Visible;

            switch (type.ToLower())
            {
                case "success":
                    StatusIcon.Text = "✅";
                    StatusMessageContainer.Background = new System.Windows.Media.SolidColorBrush(
                        System.Windows.Media.Color.FromRgb(76, 175, 80)); // Success color
                    StatusMessage.Foreground = System.Windows.Media.Brushes.White;
                    break;
                case "error":
                    StatusIcon.Text = "❌";
                    StatusMessageContainer.Background = new System.Windows.Media.SolidColorBrush(
                        System.Windows.Media.Color.FromRgb(244, 67, 54)); // Danger color
                    StatusMessage.Foreground = System.Windows.Media.Brushes.White;
                    break;
                case "warning":
                    StatusIcon.Text = "⚠️";
                    StatusMessageContainer.Background = new System.Windows.Media.SolidColorBrush(
                        System.Windows.Media.Color.FromRgb(255, 152, 0)); // Warning color
                    StatusMessage.Foreground = System.Windows.Media.Brushes.White;
                    break;
                default:
                    StatusIcon.Text = "ℹ️";
                    StatusMessageContainer.Background = new System.Windows.Media.SolidColorBrush(
                        System.Windows.Media.Color.FromRgb(33, 150, 243)); // Primary color
                    StatusMessage.Foreground = System.Windows.Media.Brushes.White;
                    break;
            }

            // 5 saniye sonra mesajı gizle
            var timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(5) };
            timer.Tick += (s, e) =>
            {
                StatusMessageContainer.Visibility = Visibility.Collapsed;
                timer.Stop();
            };
            timer.Start();
        }

        private void UpdateUI()
        {
            ScanButton.IsEnabled = !_isScanning;
            CancelButton.IsEnabled = _isScanning;
            SelectFileButton.IsEnabled = !_isScanning;
            SelectFolderButton.IsEnabled = !_isScanning;
        }
    }
}

