using ImageLearning.UI.Models;
using ImageLearning.UI.Native;
using ImageLearning.UI.Services;
using ImageLearning.UI.Utils;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Forms.VisualStyles;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using ImageLearning.UI.Extensions;

namespace ImageLearning.UI.ViewModels
{
    public class SetupProcessingViewModel : INotifyPropertyChanged
    {
        private readonly AppState _appState;
        private readonly MainViewModel _mainVM;

        public ICommand SelectBasicCommand { get; }
        public ICommand SelectAdvancedCommand { get; }
        public string SelectedAlgorithmDisplay
        {
            get
            {
                return SelectedAlgorithm.ToVietnamese();
            }
        }

        // ==============================
        // GROUP SWITCH
        // ==============================
        private bool isBasicSelected = true;
        public bool IsBasicSelected
        {
            get => isBasicSelected;
            set
            {
                isBasicSelected = value;
                UpdateCurrentAlgorithms();
                OnPropertyChanged();
            }
        }

        // ==============================
        // ALGORITHM LIST
        // ==============================
        public ObservableCollection<AlgorithmTypeDisplay> BasicAlgorithms { get; }
        public ObservableCollection<AlgorithmTypeDisplay> AdvancedAlgorithms { get; }
        public ObservableCollection<AlgorithmTypeDisplay> CurrentAlgorithms { get; }
            = new ObservableCollection<AlgorithmTypeDisplay>();

        private AlgorithmTypeDisplay selectedAlgorithm;
        public AlgorithmTypeDisplay SelectedAlgorithm
        {
            get => selectedAlgorithm;
            set
            {
                if (EqualityComparer<AlgorithmTypeDisplay>.Default.Equals(selectedAlgorithm, value))
                    return;

                selectedAlgorithm = value;
                // Tự động mở đúng group
                if (BasicAlgorithms.Contains(value))
                {
                    if (!IsBasicSelected)
                        IsBasicSelected = true;
                }
                else if (AdvancedAlgorithms.Contains(value))
                {
                    if (IsBasicSelected)
                        IsBasicSelected = false;
                }
                _appState.SelectedAlgorithmDisplay = value;
                UpdateProcessingMethods();
                UpdateParameters();
                OnPropertyChanged();
                OnPropertyChanged(nameof(SelectedAlgorithmDisplay));
                OnPropertyChanged(nameof(IsMethodListEmpty));
                ValidateSetup();
            }
        }

        // ==============================
        // PROCESSING METHODS (Options)
        // ==============================

        private string selectedMethod;
        public string SelectedMethod
        {
            get => selectedMethod;
            set
            {
                selectedMethod = value;
                OnPropertyChanged();
            }
        }

        public bool IsMethodListEmpty => OptionGroups.Count == 0;

        // ==============================
        // PARAMETER
        // ==============================
        public ObservableCollection<ParameterGroup> ParameterGroups { get; }
            = new ObservableCollection<ParameterGroup>();
        public class ParameterGroup : INotifyPropertyChanged
        {
            public string Label { get; set; }

            private double value;
            public double Value
            {
                get => value;
                set
                {
                    this.value = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Value)));
                }
            }

            public event PropertyChangedEventHandler PropertyChanged;
        }
        public bool IsParameterListEmpty => ParameterGroups.Count == 0;
        private void UpdateParameters()
        {
            ParameterGroups.Clear();

            switch (SelectedAlgorithm)
            {
                case AlgorithmTypeDisplay.Brightness:
                    ParameterGroups.Add(new ParameterGroup
                    {
                        Label = "Hệ số C",
                        Value = 30
                    });
                    break;

                case AlgorithmTypeDisplay.Contrast:
                    ParameterGroups.Add(new ParameterGroup
                    {
                        Label = "Hệ số tương phản",
                        Value = 2
                    });
                    break;

                case AlgorithmTypeDisplay.Gamma:
                    ParameterGroups.Add(new ParameterGroup
                    {
                        Label = "Gamma",
                        Value = 2
                    });
                    break;

                case AlgorithmTypeDisplay.Threshold:
                    ParameterGroups.Add(new ParameterGroup
                    {
                        Label = "Ngưỡng",
                        Value = 128
                    });
                    break;
                case AlgorithmTypeDisplay.Denoise:
                case AlgorithmTypeDisplay.ImageSmoothing:
                    ParameterGroups.Add(new ParameterGroup
                    {
                        Label = "Theta",
                        Value = 3
                    });
                    break;
            }
            OnPropertyChanged(nameof(IsParameterListEmpty));
            ValidateSetup();
        }

        private int GetParameterValueAsInt(int index)
        {
            if (index >= ParameterGroups.Count)
                return 0;

            return (int)ParameterGroups[index].Value;
        }
        // ==============================
        // IMAGE PREVIEW
        // ==============================
        private BitmapImage previewImage;
        public BitmapImage PreviewImage
        {
            get => previewImage;
            set
            {
                previewImage = value;
                OnPropertyChanged();
            }
        }

        // ==============================
        // COMMAND
        // ==============================
        public ICommand StartProcessingCommand { get; }
        public ICommand ImportImageCommand { get; }

        public SetupProcessingViewModel(AppState appState, MainViewModel mainVM)
        {
            _appState = appState;
            _mainVM = mainVM;

            SelectBasicCommand = new RelayCommand(() => IsBasicSelected = true);
            SelectAdvancedCommand = new RelayCommand(() => IsBasicSelected = false);
            ImportImageCommand = new RelayCommand(ImportImage);
            ParameterGroups.CollectionChanged += (_, __) => ValidateSetup();
            OptionGroups.CollectionChanged += (_, __) => ValidateSetup();
            // BASIC
            BasicAlgorithms = new ObservableCollection<AlgorithmTypeDisplay>
            {
                AlgorithmTypeDisplay.Grayscale,
                AlgorithmTypeDisplay.Brightness,
                AlgorithmTypeDisplay.Contrast,
                AlgorithmTypeDisplay.Gamma,
                AlgorithmTypeDisplay.Threshold
            };

            // ADVANCED
            AdvancedAlgorithms = new ObservableCollection<AlgorithmTypeDisplay>
            {
                AlgorithmTypeDisplay.Denoise,
                AlgorithmTypeDisplay.ImageSmoothing,
                AlgorithmTypeDisplay.EdgeDetection,
                AlgorithmTypeDisplay.HistogramEqualization,
                AlgorithmTypeDisplay.Morphology
            };

            UpdateCurrentAlgorithms();
            // Nếu có thuật toán được chọn từ navbar
            if (_appState.SelectedAlgorithmDisplay.HasValue)
            {
                var algo = _appState.SelectedAlgorithmDisplay.Value;

                // Xác định group trước
                if (BasicAlgorithms.Contains(algo))
                    isBasicSelected = true;      // dùng field, tránh trigger UpdateCurrentAlgorithms
                else if (AdvancedAlgorithms.Contains(algo))
                    isBasicSelected = false;

                UpdateCurrentAlgorithms();

                SelectedAlgorithm = algo;
            }
            else
            {
                UpdateCurrentAlgorithms();
                SelectedAlgorithm = CurrentAlgorithms.FirstOrDefault();
            }

            LoadPreviewImage();

            StartProcessingCommand = new RelayCommand(StartProcessing, () => IsReady);
            ValidateSetup();
        }
        private void ImportImage()
        {
            var dialog = new OpenFileDialog
            {
                Title = "Chọn ảnh để xử lý",
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp",
                Multiselect = false
            };

            if (dialog.ShowDialog() == true)
            {
                if (!File.Exists(dialog.FileName))
                {
                    MessageBox.Show("File không tồn tại!",
                                    "Lỗi",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Error);
                    return;
                }

                _appState.ImagePath = dialog.FileName;

                LoadPreviewImage(dialog.FileName);
                ValidateSetup();
            }
        }
        private void LoadPreviewImage(string path)
        {
            var bitmap = new BitmapImage();

            using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                bitmap.BeginInit();
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.StreamSource = stream;
                bitmap.EndInit();
                bitmap.Freeze();
            }

            PreviewImage = bitmap;
        }
        // ==============================
        // UPDATE GROUP
        // ==============================
        private void UpdateCurrentAlgorithms()
        {
            CurrentAlgorithms.Clear();

            var source = IsBasicSelected
                ? BasicAlgorithms
                : AdvancedAlgorithms;

            foreach (var algo in source)
                CurrentAlgorithms.Add(algo);

            //SelectedAlgorithm = CurrentAlgorithms.FirstOrDefault();
        }

        public ObservableCollection<OptionGroup> OptionGroups { get; }
            = new ObservableCollection<OptionGroup>();
        public class OptionGroup : INotifyPropertyChanged
        {
            public string Title { get; set; }

            public ObservableCollection<string> Options { get; set; }
                = new ObservableCollection<string>();

            private string selectedOption;
            public string SelectedOption
            {
                get => selectedOption;
                set
                {
                    selectedOption = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SelectedOption)));
                }
            }

            public event PropertyChangedEventHandler PropertyChanged;
        }
        // ==============================
        // UPDATE OPTIONS
        // ==============================
        private void UpdateProcessingMethods()
        {
            OptionGroups.Clear();
            switch (SelectedAlgorithm)
            {
                case AlgorithmTypeDisplay.Brightness:
                case AlgorithmTypeDisplay.Contrast:
                case AlgorithmTypeDisplay.Gamma:

                    var x = new OptionGroup
                    {
                        Title = "Ảnh tải lên là ảnh gì?\n(Lưu ý: Chọn không đúng có thể gây lỗi khi xử lý ảnh)",
                        Options = new ObservableCollection<string>
                        {
                            "Màu",
                            "Xám"
                        }
                    };
                    x.PropertyChanged += OptionGroup_PropertyChanged;
                    OptionGroups.Add(x);
                    break;
                case AlgorithmTypeDisplay.EdgeDetection:

                    var edge = new OptionGroup
                    {
                        Title = "Toán tử",
                        Options = new ObservableCollection<string>
                        {
                            "Sobel",
                            "Prewitt",
                            "Laplace"
                        }
                    };
                    edge.PropertyChanged += OptionGroup_PropertyChanged;
                    OptionGroups.Add(edge);
                    break;

                case AlgorithmTypeDisplay.Morphology:

                    var mode = new OptionGroup
                    {
                        Title = "Phép toán",
                        Options = new ObservableCollection<string>
                        {
                            "Giãn",
                            "Co"
                        }
                    };
                    mode.PropertyChanged += OptionGroup_PropertyChanged;

                    var kernel = new OptionGroup
                    {
                        Title = "Kiểu kernel",
                        Options = new ObservableCollection<string>
                        {
                            "Hình chữ nhật",
                            "Hình chữ thập"
                        }
                    };
                    kernel.PropertyChanged += OptionGroup_PropertyChanged;
                    OptionGroups.Add(mode);
                    OptionGroups.Add(kernel);
                    break;

                case AlgorithmTypeDisplay.Denoise:

                    var de = new OptionGroup
                    {
                        Title = "Bộ lọc",
                        Options = new ObservableCollection<string>
                        {
                            "Trung bình",
                            "Trung vị"
                        }
                    };
                    de.PropertyChanged += OptionGroup_PropertyChanged;
                    OptionGroups.Add(de);
                    break;
                case AlgorithmTypeDisplay.ImageSmoothing:

                    var sm = new OptionGroup
                    {
                        Title = "Bộ lọc",
                        Options = new ObservableCollection<string>
                        {
                            "Trung bình",
                            "Trung vị"
                        }
                    };
                    sm.PropertyChanged += OptionGroup_PropertyChanged;
                    OptionGroups.Add(sm);
                    break;
            }
            Debug.WriteLine("===== UPDATE PROCESSING METHODS =====");
            Debug.WriteLine("SelectedAlgorithm: " + SelectedAlgorithm);

            OnPropertyChanged(nameof(IsMethodListEmpty));
            ValidateSetup();
        } 

        // ==============================
        // PREVIEW
        // ==============================
        private void LoadPreviewImage()
        {
            if (!string.IsNullOrEmpty(_appState.ImagePath) &&
                File.Exists(_appState.ImagePath))
            {
                PreviewImage = new BitmapImage(new Uri(_appState.ImagePath));
            }
        }

        // ==============================
        // START
        // ==============================
        private void StartProcessing()
        {
            int type = (int)SelectedAlgorithm;
            string path = _appState.ImagePath;

            int p0 = 0; // color=0/gray=1
            int p1 = 0; // param
            int p2 = 0; // option 1
            int p3 = 0; // option 2

            switch (SelectedAlgorithm)
            {
                // 1. GRAYSCALE
                case AlgorithmTypeDisplay.Grayscale:
                    break;

                // 2. BRIGHTNESS
                case AlgorithmTypeDisplay.Brightness:
                    p0 = GetSelectedValueAsInt(0); // mode 0=Color/1=Gray
                    p1 = GetParameterValueAsInt(0); // C
                    break;

                // 3. CONTRAST
                case AlgorithmTypeDisplay.Contrast:
                    p0 = GetSelectedValueAsInt(0); // mode 0=Color/1=Gray
                    p1 = GetParameterValueAsInt(0); // C
                    break;

                // 4. GAMMA
                case AlgorithmTypeDisplay.Gamma:
                    p0 = GetSelectedValueAsInt(0); // mode 0=Color/1=Gray
                    p1 = GetParameterValueAsInt(0); // gamma
                    break;

                // 5. THRESHOLD
                case AlgorithmTypeDisplay.Threshold:
                    p0 = 1; //gray
                    p1 = GetParameterValueAsInt(0); // Nguong T
                    break;

                // 6. DENOISE
                case AlgorithmTypeDisplay.Denoise:
                    p1 = GetParameterValueAsInt(0); // theta
                    p2 = GetSelectedValueAsInt(0); // 1=median,2=mean
                    break;

                // 6. SMOOTHING
                case AlgorithmTypeDisplay.ImageSmoothing:
                    p1 = GetParameterValueAsInt(0); // theta
                    p2 = GetSelectedValueAsInt(0); // 1=median,2=mean
                    break;

                // 8. EDGE
                case AlgorithmTypeDisplay.EdgeDetection:
                    p2 = GetSelectedValueAsInt(0); // 1=Sobel,2=Prewitt,3=Laplace
                    break;

                // 9. HISTOGRAM
                case AlgorithmTypeDisplay.HistogramEqualization:
                    p0 = 1; //gray
                    break;

                // 10. AlgorithmTypeDisplay
                case AlgorithmTypeDisplay.Morphology:
                    p2 = GetSelectedValueAsInt(0); // mode 1=Erosion/2=Dilation
                    p3 = GetSelectedValueAsInt(1); // kernel 3x3 1=Square/2=Cross
                    break;
            }

            // ===== DEBUG LOG =====
            Debug.WriteLine("===== START PROCESSING =====");
            Debug.WriteLine($"AlDi: {(AlgorithmTypeDisplay)type}");
            Debug.WriteLine($"Type: {type}");
            Debug.WriteLine($"Path: {path}");
            Debug.WriteLine($"P0: {p0}");
            Debug.WriteLine($"P1: {p1}");
            Debug.WriteLine($"P2: {p2}");
            Debug.WriteLine($"P3: {p3}");
            Debug.WriteLine("============================");

            _appState.SelectedAlgorithmDisplay = (AlgorithmTypeDisplay)type;
            _appState.P0 = p0;
            _appState.P1 = p1;
            _appState.P2 = p2;
            _appState.P3 = p3;

            _mainVM.ShowExecuteCommand.Execute(null);
        }
        private int GetSelectedValueAsInt(int groupIndex)
        {
            if (groupIndex >= OptionGroups.Count)
                return 0;

            var selected = OptionGroups[groupIndex].SelectedOption;
            Debug.WriteLine($"selected: {selected}\n");
            switch (selected)
            {
                case "Màu":
                    return 0;
                case "Xám":
                    return 1;

                case "Trung vị":
                    return 1;
                case "Trung bình":
                    return 2;

                case "Sobel":
                    return 1;
                case "Prewitt":
                    return 2;
                case "Laplace":
                    return 3;

                case "Giãn":
                    return 1;
                case "Co":
                    return 2;

                case "Hình chữ nhật":
                    return 1;
                case "Hình chữ thập":
                    return 2;

                default:
                    return 0;
            }
        }
        private void OptionGroup_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(OptionGroup.SelectedOption))
            {
                Debug.WriteLine("Option changed -> Validate");
                ValidateSetup();
            }
        }
        // ==============================
        // SETUP STATE
        // ==============================

        private string setupMessage;
        public string SetupMessage
        {
            get => setupMessage;
            set
            {
                setupMessage = value;
                OnPropertyChanged();
            }
        }

        private bool isReady;
        public bool IsReady
        {
            get => isReady;
            set
            {
                isReady = value;
                OnPropertyChanged();
                (StartProcessingCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }
        private void ValidateSetup()
        {
            // Check image
            if (_appState.ImagePath.Length == 0)
            {
                SetupMessage = "Chưa tải ảnh";
                IsReady = false;
                return;
            }
            // Check parameter
            if (ParameterGroups.Count > 0)
            {
                foreach (var p in ParameterGroups)
                {
                    if (p.Value == 0)
                    {
                        SetupMessage = "Chưa nhập tham số";
                        IsReady = false;
                        return;
                    }
                }
            }
            // Check option
            if (OptionGroups.Count > 0)
            {
                foreach (var o in OptionGroups)
                {
                    if (string.IsNullOrEmpty(o.SelectedOption))
                    {
                        SetupMessage = "Chưa chọn tuỳ chọn";
                        IsReady = false;
                        return;
                    }
                }
            }

            // OK
            SetupMessage = "Đã sẵn sàng";
            IsReady = true;
        }

        
        // ==============================
        // INotifyPropertyChanged
        // ==============================
        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}