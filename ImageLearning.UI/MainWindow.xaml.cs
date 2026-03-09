using System.Windows;
using ImageLearning.UI.ViewModels;

namespace ImageLearning.UI
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
        }
    }
}