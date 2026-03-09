using ImageLearning.UI.Services;
using ImageLearning.UI.Utils;
using Microsoft.Win32;
using System.IO;
using System.Windows;
using System.Windows.Input;

namespace ImageLearning.UI.ViewModels
{
    public class ImportImageViewModel
    {
        private readonly AppState _appState;
        private readonly MainViewModel _mainViewModel;

        public ICommand ImportImageCommand { get; }

        public ImportImageViewModel(AppState appState, MainViewModel mainViewModel)
        {
            _appState = appState;
            _mainViewModel = mainViewModel;

            ImportImageCommand = new RelayCommand(ImportImage);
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
                    MessageBox.Show("File không tồn tại!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Lưu vào AppState
                _appState.ImagePath = dialog.FileName;

                // Điều hướng sang SetupProcessingView
                _mainViewModel.ShowSetupCommand.Execute(null);
            }
        }
    }
}