using System.Windows;

namespace ImageLearning.UI.Views
{
    public partial class LogPopupWindow : Window
    {
        public LogPopupWindow(object viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }
    }
}