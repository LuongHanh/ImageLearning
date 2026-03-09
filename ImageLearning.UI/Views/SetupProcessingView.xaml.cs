using ImageLearning.UI.Models;
using ImageLearning.UI.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ImageLearning.UI.Views
{
    /// <summary>
    /// Interaction logic for SetupProcessingView.xaml
    /// </summary>
    public partial class SetupProcessingView : UserControl
    {
        public SetupProcessingView()
        {
            InitializeComponent();
        }
        private void Algorithm_Checked(object sender, RoutedEventArgs e)
        {
            if (DataContext is SetupProcessingViewModel vm &&
                sender is RadioButton rb &&
                rb.Tag is AlgorithmTypeDisplay type)
            {
                vm.SelectedAlgorithm = type;
            }
        }
    }
}
