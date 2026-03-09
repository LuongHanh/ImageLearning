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
    /// Interaction logic for VisualizationView.xaml
    /// </summary>
    public partial class VisualizationView : UserControl
    {
        public VisualizationView()
        {
            InitializeComponent();
        }
        private void Image_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            var vm = DataContext as VisualizationViewModel;
            if (vm == null || !vm.IsSelectingSample)
                return;

            var imageControl = sender as Image;
            if (imageControl == null)
                return;

            var bitmap = imageControl.Source as BitmapSource;
            if (bitmap == null)
                return;

            Point p = e.GetPosition(imageControl);

            double ratioX = bitmap.PixelWidth / imageControl.RenderSize.Width;
            double ratioY = bitmap.PixelHeight / imageControl.RenderSize.Height;

            int imgX = (int)(p.X * ratioX);
            int imgY = (int)(p.Y * ratioY);

            vm.SetROICenter(imgX, imgY, bitmap);

            vm.IsSelectingSample = false;
        }
        private void OpenLogWindow(object sender, RoutedEventArgs e)
        {
            var vm = DataContext;

            var popup = new LogPopupWindow(vm);

            popup.Owner = Window.GetWindow(this);
            popup.ShowDialog();
        }
    }
}
