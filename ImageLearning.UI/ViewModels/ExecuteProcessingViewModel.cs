using ImageLearning.UI.Converters;
using ImageLearning.UI.Extensions;
using ImageLearning.UI.Models;
using ImageLearning.UI.Services;
using ImageLearning.UI.Utils;
using ImageLearning.UI.ViewModels;
using Microsoft.Win32;
using OpenCvSharp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.Remoting.Channels;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Globalization;
using System.Windows;
public class ExecuteProcessingViewModel : INotifyPropertyChanged
{
    private readonly AppState _appState;
    private readonly MainViewModel _mainViewModel;
    private CancellationTokenSource _cts;
    private bool _started;

    private int _progress;
    private bool _isProcessing;
    private BitmapSource _resultImage;
    private BitmapImage _originalImage;

    public string ProcessingName { get; }

    // 👉 Hiển thị tham số đẹp
    public string ProcessingInfo { get; }

    public BitmapImage OriginalImage
    {
        get => _originalImage;
        set { _originalImage = value; OnPropertyChanged(); }
    }

    public BitmapSource ResultImage
    {
        get => _resultImage;
        set { _resultImage = value; OnPropertyChanged(); }
    }

    public int Progress
    {
        get => _progress;
        set
        {
            _progress = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(ProgressText));
            OnPropertyChanged(nameof(IsReady));
        }
    }

    public string ProgressText => $"{Progress}%";

    public bool IsProcessing
    {
        get => _isProcessing;
        set
        {
            _isProcessing = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(IsReady));
        }
    }

    // 👉 Dùng chung cho trigger enable nút
    public bool IsReady => !IsProcessing && Progress == 100;

    public ICommand SaveCommand { get; }
    public ICommand ViewDetailCommand { get; }
    public ICommand StopCommand { get; }

    public ExecuteProcessingViewModel(AppState appState, MainViewModel mainViewModel)
    {
        _appState = appState;
        _mainViewModel = mainViewModel;
        var converter = new AlgorithmToVietnameseConverter();

        ProcessingName = converter.Convert(
            _appState.SelectedAlgorithmDisplay,
            typeof(string),
            null,
            System.Globalization.CultureInfo.CurrentCulture
        )?.ToString();
        ProcessingInfo = BuildProcessingInfo();

        SaveCommand = new RelayCommand(SaveResult);
        ViewDetailCommand = new RelayCommand(ViewDetail);
        StopCommand = new RelayCommand(StopProcessing);

        LoadOriginalImage();
        StartProcessing();
    }
    private string BuildProcessingInfo()
    {
        switch (_appState.SelectedAlgorithmDisplay)
        {
            // ===============================
            case AlgorithmTypeDisplay.Brightness:
                {
                    string mode = _appState.P0 == 0 ? "Màu" :
                                  _appState.P0 == 1 ? "Xám" :
                                  "Không xác định";

                    return "Hệ số C: " + _appState.P1 +
                           " | Ảnh đầu vào: " + mode;
                }

            // ===============================
            case AlgorithmTypeDisplay.Contrast:
                {
                    string mode = _appState.P0 == 0 ? "Màu" :
                                  _appState.P0 == 1 ? "Xám" :
                                  "Không xác định";

                    return "Hệ số tương phản: " + _appState.P1 +
                           " | Ảnh đầu vào: " + mode;
                }

            // ===============================
            case AlgorithmTypeDisplay.Gamma:
                {
                    string mode = _appState.P0 == 0 ? "Màu" :
                                  _appState.P0 == 1 ? "Xám" :
                                  "Không xác định";

                    return "Gamma: " + _appState.P1 +
                           " | Ảnh đầu vào: " + mode;
                }

            // ===============================
            case AlgorithmTypeDisplay.Threshold:
                return "Ngưỡng T: " + _appState.P1;

            // ===============================
            case AlgorithmTypeDisplay.EdgeDetection:
                {
                    string edge = "";

                    if (_appState.P2 == 1)
                        edge = "Sobel";
                    else if (_appState.P2 == 2)
                        edge = "Prewitt";
                    else if (_appState.P2 == 3)
                        edge = "Laplace";
                    else
                        edge = "Không xác định";

                    return "Toán tử: " + edge;
                }

            // ===============================
            case AlgorithmTypeDisplay.Denoise:
            case AlgorithmTypeDisplay.ImageSmoothing:
                {
                    string filter = "";

                    if (_appState.P2 == 1)
                        filter = "Trung bình";
                    else if (_appState.P2 == 2)
                        filter = "Trung vị";
                    else
                        filter = "Không xác định";

                    return "Theta: " + _appState.P1 +
                           " | Bộ lọc: " + filter;
                }

            // ===============================
            case AlgorithmTypeDisplay.Morphology:
                {
                    string mode = "";
                    string kernel = "";

                    // Setup: 1=Erosion, 2=Dilation
                    if (_appState.P2 == 1)
                        mode = "Giãn";
                    else if (_appState.P2 == 2)
                        mode = "Co";
                    else
                        mode = "Không xác định";

                    // Setup: 1=Square, 2=Cross
                    if (_appState.P3 == 1)
                        kernel = "Hình chữ nhật";
                    else if (_appState.P3 == 2)
                        kernel = "Hình chữ thập";
                    else
                        kernel = "Không xác định";

                    return "Phép toán: " + mode +
                           " | Hạt nhân: " + kernel;
                }

            default:
                return "";
        }
    }

    private void LoadOriginalImage()
    {
        if (string.IsNullOrEmpty(_appState.ImagePath) ||
            !File.Exists(_appState.ImagePath))
            return;

        var bitmap = new BitmapImage();

        using (var stream = new FileStream(_appState.ImagePath, FileMode.Open, FileAccess.Read, FileShare.Read))
        {
            bitmap.BeginInit();
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.StreamSource = stream;
            bitmap.EndInit();
            bitmap.Freeze();
        }

        OriginalImage = bitmap;
    }

    private async void StartProcessing()
    {
        if (_started) return;
        _started = true;

        IsProcessing = true;
        Progress = 0;

        try
        {
        
            await Task.Run(() =>
            {
                var bitmap = _appState.Engine.RunFullBitmap(
                    (int)_appState.SelectedAlgorithmDisplay,
                    _appState.ImagePath,
                    _appState.P0,
                    _appState.P1,
                    _appState.P2,
                    _appState.P3
                );
                if (bitmap == null)
                    return;
                ResultImage = bitmap;
                Progress = 100;
            });
        }
        catch
        {
            Progress = 0;
        }

        IsProcessing = false;
    }
    private void StopProcessing()
    {
        _cts?.Cancel();
    }

    private void SaveResult()
    {
        if (!IsReady || ResultImage == null) return;

        var dialog = new SaveFileDialog
        {
            Filter = "PNG Image|*.png|JPEG Image|*.jpg"
        };

        if (dialog.ShowDialog() == true)
        {
            BitmapEncoder encoder;

            if (dialog.FileName.EndsWith(".jpg"))
                encoder = new JpegBitmapEncoder();
            else
                encoder = new PngBitmapEncoder();

            encoder.Frames.Add(BitmapFrame.Create(ResultImage));

            using (var stream = File.Create(dialog.FileName))
            {
                encoder.Save(stream);
            }
        }
    }

    private void ViewDetail()
    {
        if (!IsReady) return;
        _mainViewModel.ShowVisualizationCommand.Execute(null);
    }

    public event PropertyChangedEventHandler PropertyChanged;
    private void OnPropertyChanged([CallerMemberName] string name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}