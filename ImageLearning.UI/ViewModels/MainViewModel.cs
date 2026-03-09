using ImageLearning.UI.Models;
using ImageLearning.UI.Services;
using ImageLearning.UI.Utils;
using ImageLearning.UI.Views;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using System;
using System.Linq;
using ImageLearning.UI.Extensions;

namespace ImageLearning.UI.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        // =====================================================
        // GLOBAL APP STATE (sống xuyên suốt app)
        // =====================================================
        private readonly AppState _appState = new AppState();
        private readonly Stack<object> _backStack = new Stack<object>();
        private readonly Stack<object> _forwardStack = new Stack<object>();

        // =====================================================
        // CURRENT VIEW
        // =====================================================
        private object currentView;
        public object CurrentView
        {
            get => currentView;
            set
            {
                if (currentView != null)
                    _backStack.Push(currentView);

                currentView = value;
                OnPropertyChanged();

                _forwardStack.Clear();
                UpdateNavButtons();
            }
        }

        // =====================================================
        // NAVIGATION COMMANDS
        // =====================================================
        public ICommand SelectAlgorithmDisplayCommand { get; }
        public IEnumerable<AlgorithmTypeDisplay> AlgorithmDisplays =>
                Enum.GetValues(typeof(AlgorithmTypeDisplay))
                    .Cast<AlgorithmTypeDisplay>();
        public ICommand GoBackCommand { get; }
        public ICommand GoForwardCommand { get; }
        public ICommand ShowImportCommand { get; }
        public ICommand ShowSetupCommand { get; }
        public ICommand ShowExecuteCommand { get; }
        public ICommand ShowVisualizationCommand { get; }
        public ICommand ShowAboutCommand { get; }
        public ICommand SelectAlgorithmCommand { get; }

        // =====================================================
        // CONSTRUCTOR
        // =====================================================
        public MainViewModel()
        {
            GoBackCommand = new RelayCommand(GoBack, () => _backStack.Count > 0);
            GoForwardCommand = new RelayCommand(GoForward, () => _forwardStack.Count > 0);
            SelectAlgorithmCommand = new RelayCommand<string>(SelectAlgorithm);
            ShowImportCommand = new RelayCommand(ShowImport);
            ShowSetupCommand = new RelayCommand(ShowSetup);
            ShowExecuteCommand = new RelayCommand(ShowExecute);
            ShowVisualizationCommand = new RelayCommand(ShowVisualization);
            ShowAboutCommand = new RelayCommand(ShowAbout);
            SelectAlgorithmDisplayCommand =
                new RelayCommand<AlgorithmTypeDisplay>(SelectAlgorithmDisplay);

            // Trang mặc định
            ShowImport();
        }
        public string SelectedAlgorithmDisplay
        {
            get
            {
                return SelectedAlgorithm.ToVietnamese();
            }
        }
        private AlgorithmTypeDisplay _selectedAlgorithm;
        public AlgorithmTypeDisplay SelectedAlgorithm
        {
            get => _selectedAlgorithm;
            set
            {
                _selectedAlgorithm = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(SelectedAlgorithmDisplay));
            }
        }
        // =====================================================
        // NAVIGATION METHODS
        // =====================================================
        private void SelectAlgorithmDisplay(AlgorithmTypeDisplay displayType)
        {
            _appState.SelectedAlgorithmDisplay = displayType;

            CurrentView = new SetupProcessingView
            {
                DataContext = new SetupProcessingViewModel(_appState, this)
            };
        }
        private void GoBack()
        {
            if (_backStack.Count == 0) return;

            _forwardStack.Push(currentView);
            currentView = _backStack.Pop();
            OnPropertyChanged(nameof(CurrentView));

            UpdateNavButtons();
        }

        private void GoForward()
        {
            if (_forwardStack.Count == 0) return;

            _backStack.Push(currentView);
            currentView = _forwardStack.Pop();
            OnPropertyChanged(nameof(CurrentView));

            UpdateNavButtons();
        }

        private void UpdateNavButtons()
        {
            (GoBackCommand as RelayCommand)?.RaiseCanExecuteChanged();
            (GoForwardCommand as RelayCommand)?.RaiseCanExecuteChanged();
        }
        private void SelectAlgorithm(string algoName)
        {
            if (System.Enum.TryParse<AlgorithmTypeDisplay>(algoName, out var type))
            {
                _appState.SelectedAlgorithmDisplay = type;

                CurrentView = new SetupProcessingView
                {
                    DataContext = new SetupProcessingViewModel(_appState, this)
                };
            }
        }
        private void ShowImport()
        {
            CurrentView = new ImportImageView
            {
                DataContext = new ImportImageViewModel(_appState, this)
            };
        }

        private void ShowSetup()
        {
            CurrentView = new SetupProcessingView
            {
                DataContext = new SetupProcessingViewModel(_appState, this)
            };
        }

        private void ShowExecute()
        {
            CurrentView = new ExecuteProcessingView
            {
                DataContext = new ExecuteProcessingViewModel(_appState, this)
            };
        }
        
        private void ShowVisualization()
        {
            CurrentView = new VisualizationView
            {
                DataContext = new VisualizationViewModel(_appState)
            };
        }
        
        private void ShowAbout()
        {
            CurrentView = new AboutView
            {
                DataContext = new AboutViewModel()
            };
        }


        // =====================================================
        // INotifyPropertyChanged
        // =====================================================
        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}