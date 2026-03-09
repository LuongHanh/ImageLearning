using ImageLearning.UI.Models;
using ImageLearning.UI.SampleSolvers;
using ImageLearning.UI.Services;
using ImageLearning.UI.Utils;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using ImageLearning.UI.Extensions;
using ImageLearning.UI.Converters;
using System.Globalization;

namespace ImageLearning.UI.ViewModels
{
    public class VisualizationViewModel : INotifyPropertyChanged
    {
        private readonly AppState _appState;
        private readonly DispatcherTimer _timer;
        public string SelectedAlgorithm { get; set; }
        public AlgorithmParameters CurrentParameters { get; set; }
        private string _detailedLog;
        public string DetailedLog
        {
            get => _detailedLog;
            set
            {
                _detailedLog = value;
                OnPropertyChanged();
            }
        }
        //================== UPDATE ROI =============
        public ICommand SelectSampleCommand { get; }
        private bool _isSelectingSample;
        public bool IsSelectingSample
        {
            get => _isSelectingSample;
            set
            {
                _isSelectingSample = value;
                OnPropertyChanged();
            }
        }
        public int InputChannelCount { get; set; }
        public int OutputChannelCount { get; set; }
        //================== POPUP ================
        public string TheoryText
        {
            get => _theoryText;
            set
            {
                _theoryText = value;
                OnPropertyChanged();
            }
        }

        private string _theoryText;
        //================== DETAILS ================
        private const int ROI_WIDTH = 5;
        private const int ROI_HEIGHT = 5;

        private int _roiStartX = 0;
        private int _roiStartY = 0;
        private void UpdateROIMatrixDisplay()
        {
            if (_roiImageData == null)
                return;

            MatrixCells.Clear();

            int rows = _roiImageData.GetLength(0);
            int cols = _roiImageData.GetLength(1);
            int channels = _roiImageData.GetLength(2);

            for (int y = 0; y < rows; y++)
            {
                for (int x = 0; x < cols; x++)
                {
                    byte r = _roiImageData[y, x, 0];
                    byte g = channels > 1 ? _roiImageData[y, x, 1] : r;
                    byte b = channels > 2 ? _roiImageData[y, x, 2] : r;

                    MatrixCells.Add(new PixelCell
                    {
                        R = r,
                        G = g,
                        B = b,
                        ChannelCount = channels,
                        Value = GetValueByChannel(r, g, b, channels)
                    });
                }
            }
        }
        private int GetValueByChannel(byte r, byte g, byte b, int channels)
        {
            if (channels == 1)
                return r;

            switch (SelectedChannel)
            {
                case ChannelType.R:
                    return r;

                case ChannelType.G:
                    return g;

                case ChannelType.B:
                    return b;

                default:
                    return (r + g + b) / 3;
            }
        }
        public void SetROICenter(int centerX, int centerY, BitmapSource sourceImage)
        {
            if (sourceImage == null)
                return;

            _roiStartX = centerX - ROI_WIDTH / 2;
            _roiStartY = centerY - ROI_HEIGHT / 2;

            if (_roiStartX < 0) _roiStartX = 0;
            if (_roiStartY < 0) _roiStartY = 0;

            int maxX = sourceImage.PixelWidth - ROI_WIDTH;
            int maxY = sourceImage.PixelHeight - ROI_HEIGHT;

            if (_roiStartX > maxX) _roiStartX = maxX;
            if (_roiStartY > maxY) _roiStartY = maxY;

            var cropped = new CroppedBitmap(
                sourceImage,
                new Int32Rect(_roiStartX, _roiStartY, ROI_WIDTH, ROI_HEIGHT));

            SampleImage = cropped;

            _roiImageData = ExtractMatrix(cropped);
            UpdateROIMatrixDisplay();
        }
        // ================= IMAGES =================

        private BitmapImage _originalImage;
        public BitmapImage OriginalImage
        {
            get => _originalImage;
            set { _originalImage = value; OnPropertyChanged(); }
        }

        private BitmapSource _currentStepImage;
        public BitmapSource CurrentStepImage
        {
            get => _currentStepImage;
            set { _currentStepImage = value; OnPropertyChanged(); }
        }

        // ================= LOG =================

        private string _log = "";
        public string GetLog
        {
            get => _log;
            set { _log = value; OnPropertyChanged(); }
        }

        // ================= RUN STATE =================

        private bool _isRunning;
        public string RunButtonText => _isRunning ? "Dừng" : "Chạy";

        // ================= INFO =================

        public string AlgorithmTitle { get; }
        public string AlgorithmParameterInfo { get; }

        // ================= PIXEL =================
        private byte[,,] _fullImageData;     // ảnh full step
        private byte[,,] _roiImageData;      // ROI 5x10 đang chọn
        private byte[,,] _sampleImageData;   // sample cố định cấp 1
        public ObservableCollection<PixelCell> PixelCells { get; }
            = new ObservableCollection<PixelCell>();
        public ObservableCollection<PixelCell> MatrixCells { get; }
            = new ObservableCollection<PixelCell>();
        public ObservableCollection<PixelCell> OutputPixelCells { get; }
    = new ObservableCollection<PixelCell>();

        public ObservableCollection<PixelCell> OutputMatrixCells { get; }
            = new ObservableCollection<PixelCell>();
        private void LoadMatrix(byte[,,] data, int channelCount)
        {
            PixelCells.Clear();
            MatrixCells.Clear();
            InputChannelCount = channelCount;   
            OnPropertyChanged(nameof(InputChannelCount));
            int rows = data.GetLength(0);
            int cols = data.GetLength(1);

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    byte r = data[i, j, 0];
                    byte g = channelCount > 1 ? data[i, j, 1] : r;
                    byte b = channelCount > 2 ? data[i, j, 2] : r;

                    PixelCells.Add(new PixelCell
                    {
                        R = r,
                        G = g,
                        B = b
                    });

                    MatrixCells.Add(new PixelCell
                    {
                        R = r,
                        G = g,
                        B = b,
                        Value = r   // mặc định hiển thị kênh R
                    });
                }
            }
        }
        private void LoadOutputMatrix(int[,,] data)
        {
            OutputPixelCells.Clear();
            OutputMatrixCells.Clear();

            int rows = data.GetLength(0);
            int cols = data.GetLength(1);
            int channels = data.GetLength(2);
            OutputChannelCount = channels; 
            OnPropertyChanged(nameof(OutputChannelCount));
            for (int y = 0; y < rows; y++)
            {
                for (int x = 0; x < cols; x++)
                {
                    byte r = (byte)data[y, x, 0];
                    byte g = channels > 1 ? (byte)data[y, x, 1] : r;
                    byte b = channels > 2 ? (byte)data[y, x, 2] : r;

                    OutputPixelCells.Add(new PixelCell
                    {
                        R = r,
                        G = g,
                        B = b,
                        ChannelCount = channels,
                        Value = GetValueByChannel(r, g, b, channels)
                    });

                    OutputMatrixCells.Add(new PixelCell
                    {
                        R = r,
                        G = g,
                        B = b,
                        ChannelCount = channels,
                        Value = GetValueByChannel(r, g, b, channels)
                    });
                }
            }
        }
        private ChannelType _selectedChannel = ChannelType.R;

        public ChannelType SelectedChannel
        {
            get => _selectedChannel;
            set
            {
                _selectedChannel = value;
                OnPropertyChanged();
                UpdateMatrixDisplay();
            }
        }
        private void UpdateMatrixDisplay()
        {
            foreach (var cell in MatrixCells)
            {
                switch (SelectedChannel)
                {
                    case ChannelType.R: cell.Value = cell.R; break;
                    case ChannelType.G: cell.Value = cell.G; break;
                    case ChannelType.B: cell.Value = cell.B; break;
                    case ChannelType.Gray: cell.Value = (cell.R + cell.G + cell.B) / 3; break;
                }
            }

            foreach (var cell in OutputMatrixCells)
            {
                switch (SelectedChannel)
                {
                    case ChannelType.R: cell.Value = cell.R; break;
                    case ChannelType.G: cell.Value = cell.G; break;
                    case ChannelType.B: cell.Value = cell.B; break;
                    case ChannelType.Gray: cell.Value = (cell.R + cell.G + cell.B) / 3; break;
                }
            }
        }
        // ================= COMMANDS =================

        public ICommand StepForwardCommand { get; }
        public ICommand StepBackwardCommand { get; }
        public ICommand RunCommand { get; }
        public ICommand SolveCommand { get; }

        // =========================================================

        public VisualizationViewModel(AppState appState)
        {
            _appState = appState;

            if (_appState.Engine == null)
                throw new Exception("Engine chưa được tạo.");

            _appState.Engine.Create(
                (int)_appState.SelectedAlgorithmDisplay,
                _appState.ImagePath,
                _appState.P0,
                _appState.P1,
                _appState.P2,
                _appState.P3
            );
            var initialSample = _appState.Engine.GetSampleImage(
                0,
                0,
                ROI_WIDTH,
                ROI_HEIGHT);
            
            if (initialSample != null)
            {
                SampleImage = initialSample;
                _sampleImageData = ExtractMatrix(initialSample);
                LoadMatrix(_sampleImageData, _sampleImageData.GetLength(2));

                _roiImageData = _sampleImageData;   // ROI ban đầu chính là sample
                UpdateROIMatrixDisplay();
            }
            Debug.WriteLine("PixelCells count: " + PixelCells.Count);
            Debug.WriteLine("MatrixCells count: " + MatrixCells.Count);
            SelectSampleCommand = new RelayCommand(_ =>
            {
                IsSelectingSample = true;
            });
            SolveCommand = new RelayCommand(_ => SolveSample());
            SummaryLog = "";
            //_appState.Engine.Reset();
            AlgorithmTitle = _appState.SelectedAlgorithmDisplay?.ToVietnamese();
            AlgorithmParameterInfo = BuildParameterInfo();

            LoadTextFromFile("Code");
            LoadOriginalImage();
            LoadTextFromFile("Theories");

            StepForwardCommand = new RelayCommand(StepForward);
            StepBackwardCommand = new RelayCommand(StepBackward);
            RunCommand = new RelayCommand(ToggleRun);

            _timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(400)
            };

            _timer.Tick += (s, e) =>
            {
                if (!_appState.Engine.IsFinished())
                    StepForward();
                else
                    StopRunning();
            };

            UpdateImage();
        }
        private void SolveSample()
        {
            if (_roiImageData == null)
            {
                DetailedLog = "Chưa có ROI.";
                return;
            }

            try
            {
                // giữ nguyên số kênh của ROI
                int rows = _roiImageData.GetLength(0);
                int cols = _roiImageData.GetLength(1);
                int channels = _roiImageData.GetLength(2);
                // nếu là thuật toán grayscale → ép 1 channel
                /*if (_appState.SelectedAlgorithmDisplay == AlgorithmTypeDisplay.Grayscale)
                {
                    channels = 1;
                }*/
                int[,,] roi = new int[rows, cols, channels];

                for (int y = 0; y < rows; y++)
                {
                    for (int x = 0; x < cols; x++)
                    {
                        if (channels == 1)
                        {
                            roi[y, x, 0] = _roiImageData[y, x, 0];
                        }
                        else
                        {
                            roi[y, x, 0] = _roiImageData[y, x, 0];
                            roi[y, x, 1] = _roiImageData[y, x, 1];
                            roi[y, x, 2] = _roiImageData[y, x, 2];
                        }
                    }
                }

                var solver = SampleSolverFactory
                    .Create(_appState.SelectedAlgorithmDisplay);

                var parameters = new AlgorithmParameters
                {
                    BrightnessValue = _appState.P1,
                    ContrastValue = _appState.P1,
                    GammaValue = _appState.P1,
                    ThresholdValue = _appState.P1,
                    CategoryImageType = (CategoryImageType)_appState.P0,

                    Theta = _appState.P1,
                    DenoiseSmoothingType = (DenoiseSmoothingType)_appState.P2,

                    EdgeType = (EdgeType)_appState.P2,

                    MorphologyType = (MorphologyType)_appState.P2,
                    StructShape = (StructElementShape)_appState.P3
                };

                var result = solver.Solve(roi, parameters);

                DetailedLog = result.Log;

                LoadOutputMatrix(result.OutputMatrix);
            }
            catch (Exception ex)
            {
                DetailedLog = "Lỗi: " + ex.Message;
            }
        }

        // =========================================================
        private void LoadOriginalImage()
        {
            if (string.IsNullOrEmpty(_appState.ImagePath) ||
                !File.Exists(_appState.ImagePath))
                return;

            var bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.UriSource = new Uri(_appState.ImagePath, UriKind.Absolute);
            bitmap.EndInit();
            bitmap.Freeze();

            OriginalImage = bitmap;
        }

        private string BuildParameterInfo()
        {
            switch (_appState.SelectedAlgorithmDisplay)
            {
                case AlgorithmTypeDisplay.Brightness:
                    return $"Đầu vào ảnh {GetSelectedValueAsString(0, _appState.P0)} | Hệ số C: {_appState.P1}";

                case AlgorithmTypeDisplay.Contrast:
                    return $"Đầu vào ảnh {GetSelectedValueAsString(0, _appState.P0)} | Hệ số tương phản: {_appState.P1}";

                case AlgorithmTypeDisplay.Gamma:
                    return $"Đầu vào ảnh {GetSelectedValueAsString(0, _appState.P0)} | Gamma: {_appState.P1}";

                case AlgorithmTypeDisplay.Threshold:
                    return $"Ngưỡng: {_appState.P1}";

                case AlgorithmTypeDisplay.Denoise:
                case AlgorithmTypeDisplay.ImageSmoothing:
                    return $"Bộ lọc: {GetSelectedValueAsString(1, _appState.P2)} | Theta: {_appState.P0}";

                case AlgorithmTypeDisplay.EdgeDetection:
                    return $"Toán tử: {GetSelectedValueAsString(2, _appState.P2)}";

                case AlgorithmTypeDisplay.Morphology:
                    return $"Phép {GetSelectedValueAsString(3, _appState.P2)} | Hạt nhân: {GetSelectedValueAsString(4, _appState.P3)}";

                default:
                    return "";
            }
        }
        private string GetSelectedValueAsString(int groupIndex, int value)
        {
            switch (groupIndex)
            {
                // ===== Màu / Xám =====
                case 0:
                    switch (value)
                    {
                        case 0: return "Màu";
                        case 1: return "Xám";
                        default: return "";
                    }

                // ===== Denoise =====
                case 1:
                    switch (value)
                    {
                        case 1: return "Trung vị";
                        case 2: return "Trung bình";
                        default: return "";
                    }

                // ===== Edge Detection =====
                case 2:
                    switch (value)
                    {
                        case 1: return "Sobel";
                        case 2: return "Prewitt";
                        case 3: return "Laplace";
                        default: return "";
                    }

                // ===== Morphology Mode =====
                case 3:
                    switch (value)
                    {
                        case 1: return "Giãn";
                        case 2: return "Co";
                        default: return "";
                    }

                // ===== Morphology Kernel =====
                case 4:
                    switch (value)
                    {
                        case 1: return "Hình chữ nhật";
                        case 2: return "Hình chữ thập";
                        default: return "";
                    }

                default:
                    return "";
            }
        }
        // =========================================================
        // STEP CONTROL
        // =========================================================
        private BitmapSource _sampleImage;
        public BitmapSource SampleImage
        {
            get => _sampleImage;
            set
            {
                _sampleImage = value;
                OnPropertyChanged();

                if (_sampleImage != null)
                {
                    _sampleImageData = ExtractMatrix(_sampleImage);
                    LoadMatrix(_sampleImageData, _sampleImageData.GetLength(2));
                }
            }
        }
        
        private string _summaryLog;
        public string SummaryLog
        {
            get => _summaryLog;
            set
            {
                _summaryLog = value;
                OnPropertyChanged();
            }
        }
        private void StepForward()
        {
            if (_appState.Engine.IsFinished())
            {
                StopRunning();
                return;
            }

            _appState.Engine.StepForward();

            UpdateImage();
            AppendSummary(_appState.Engine.GetLog());
        }

        private void StepBackward()
        {
            _appState.Engine.StepBackward();

            UpdateImage();
            AppendSummary("Backward");
        }

        private void ToggleRun()
        {
            _isRunning = !_isRunning;
            OnPropertyChanged(nameof(RunButtonText));

            if (_isRunning)
                _timer.Start();
            else
                _timer.Stop();
        }

        private void StopRunning()
        {
            _isRunning = false;
            _timer.Stop();
            OnPropertyChanged(nameof(RunButtonText));
        }

        // =========================================================

        private void UpdateImage()
        {
            CurrentStepImage = _appState.Engine.GetImage();

            if (CurrentStepImage != null)
            {
                _fullImageData = ExtractMatrix(CurrentStepImage);
                SetROICenter(_roiStartX + ROI_WIDTH / 2,
                     _roiStartY + ROI_HEIGHT / 2, CurrentStepImage);
            }
        }

        private void AppendSummary(string text)
        {
            if (string.IsNullOrEmpty(text)) return;
            SummaryLog += text + Environment.NewLine;
        }
        private byte[,,] ExtractMatrix(BitmapSource image)
        {
            int width = image.PixelWidth;
            int height = image.PixelHeight;

            // luôn convert sang Bgr24 để đọc pixel ổn định
            var formatted = new FormatConvertedBitmap();
            formatted.BeginInit();
            formatted.Source = image;
            formatted.DestinationFormat = PixelFormats.Bgr24;
            formatted.EndInit();

            int stride = width * 3;
            byte[] pixels = new byte[height * stride];

            formatted.CopyPixels(pixels, stride, 0);

            // ===== kiểm tra ảnh xám =====
            bool isGray = true;

            for (int i = 0; i < pixels.Length; i += 3)
            {
                byte b = pixels[i];
                byte g = pixels[i + 1];
                byte r = pixels[i + 2];

                if (b != g || b != r)
                {
                    isGray = false;
                    break;
                }
            }

            int channels = isGray ? 1 : 3;

            byte[,,] result = new byte[height, width, channels];

            for (int y = 0; y < height; y++)
            {
                int rowStart = y * stride;
                int pixelIndex = rowStart;

                for (int x = 0; x < width; x++)
                {
                    byte b = pixels[pixelIndex++];
                    byte g = pixels[pixelIndex++];
                    byte r = pixels[pixelIndex++];

                    if (channels == 1)
                    {
                        result[y, x, 0] = r; // hoặc b hoặc g đều được
                    }
                    else
                    {
                        result[y, x, 0] = r;
                        result[y, x, 1] = g;
                        result[y, x, 2] = b;
                    }
                }
            }

            return result;
        }

        // ================= CODE DISPLAY =================
        private string _displayCode;
        public string DisplayCode
        {
            get => _displayCode;
            set { _displayCode = value; OnPropertyChanged(); }
        }
        // =========================================================
        // LOAD CODE
        // =========================================================
        private string GetCodeFileName()
        {
            switch (_appState.SelectedAlgorithmDisplay)
            {
                case AlgorithmTypeDisplay.Brightness:
                case AlgorithmTypeDisplay.Contrast:
                case AlgorithmTypeDisplay.Gamma:
                    if (_appState.P0 == 1)  // Gray mode
                        return "Gray.txt";
                    else
                        return "Color.txt";
                case AlgorithmTypeDisplay.Denoise:
                case AlgorithmTypeDisplay.ImageSmoothing:
                    string filter = _appState.P2 == 1 ? "Median" : "Mean";
                    return $"{filter}.txt";
                case AlgorithmTypeDisplay.EdgeDetection:
                    string edge = "";
                    if(_appState.P2 == 1) edge = "Sobel";
                    else if(_appState.P2 == 2) edge = "Prewitt";
                    else if(_appState.P2 == 3) edge = "Laplace";
                    return $"{edge}.txt";
                case AlgorithmTypeDisplay.Morphology:
                    string mode = _appState.P2 == 1 ? "Dilate" : "Erode";
                    string shape = _appState.P3 == 1 ? "Square" : "Cross";
                    return $"{mode}_{shape}.txt";
                default:
                    return _appState.SelectedAlgorithmDisplay.ToString() + ".txt";
            }
        }
        private string GetTheoriesFileName()
        {
            switch (_appState.SelectedAlgorithmDisplay)
            {
                case AlgorithmTypeDisplay.Brightness:
                case AlgorithmTypeDisplay.Contrast:
                case AlgorithmTypeDisplay.Gamma:
                    if (_appState.P0 == 1)  // Gray mode
                        return "TheoriesGray.txt";
                    else
                        return "TheoriesColor.txt";
                case AlgorithmTypeDisplay.Denoise:
                case AlgorithmTypeDisplay.ImageSmoothing:
                    string filter = _appState.P2 == 1 ? "TheoriesMedian" : "TheoriesMean";
                    return $"{filter}.txt";
                case AlgorithmTypeDisplay.EdgeDetection:
                    string edge = "";
                    if (_appState.P2 == 1) edge = "TheoriesSobel";
                    else if (_appState.P2 == 2) edge = "TheoriesPrewitt";
                    else if (_appState.P2 == 3) edge = "TheoriesLaplace";
                    return $"{edge}.txt";
                case AlgorithmTypeDisplay.Morphology:
                    string mode = _appState.P2 == 1 ? "Dilate" : "Erode";
                    string shape = _appState.P3 == 1 ? "Square" : "Cross";
                    return $"Theories{mode}_{shape}.txt";
                default:
                    return "Theories" + _appState.SelectedAlgorithmDisplay.ToString() + ".txt";
            }
        }
        private void InjectParameters(ref string code)
        {
            if (!string.IsNullOrEmpty(_appState.ImagePath))
            {
                string imagePath = _appState.ImagePath.Replace("\\", "\\\\");
                code = code.Replace("{{IMAGE_PATH}}", imagePath);
            }

            code = code.Replace("{{P0}}", _appState.P0.ToString());
            code = code.Replace("{{P1}}", _appState.P1.ToString());
            code = code.Replace("{{P2}}", _appState.P2.ToString());
            code = code.Replace("{{P3}}", _appState.P3.ToString());
        }
        private void LoadTextFromFile(string c)
        {
            string folder = _appState.SelectedAlgorithmDisplay.ToString();
            string fileName = "";
            if(c == "Code") fileName = GetCodeFileName();
            else if(c == "Theories") fileName = GetTheoriesFileName();
                string basePath = AppDomain.CurrentDomain.BaseDirectory;

            string path = Path.Combine(
                basePath,
                "algorithmDisplay",
                folder,
                fileName
            );

            if (!File.Exists(path))
            {
                DisplayCode = "// Không tìm thấy file tại: " + path;
                return;
            }

            string text = File.ReadAllText(path);

            InjectParameters(ref text);

            if (c == "Code") DisplayCode = text;
            else if (c == "Theories") TheoryText = text;
        }
        // =========================================================

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

}