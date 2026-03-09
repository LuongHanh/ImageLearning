using System;
using System.Globalization;
using System.Windows.Data;
using ImageLearning.UI.Models;

namespace ImageLearning.UI.Converters
{
    public class AlgorithmToVietnameseConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null)
                return "";

            var algo = (AlgorithmTypeDisplay)value;

            switch (algo)
            {
                case AlgorithmTypeDisplay.Grayscale:
                    return "Chuyển ảnh màu sang ảnh xám";

                case AlgorithmTypeDisplay.Brightness:
                    return "Nâng cao độ sáng";

                case AlgorithmTypeDisplay.Contrast:
                    return "Tăng cường độ tương phản";

                case AlgorithmTypeDisplay.Gamma:
                    return "Hiệu chỉnh Gamma";

                case AlgorithmTypeDisplay.Threshold:
                    return "Phân ngưỡng cố định";

                case AlgorithmTypeDisplay.Denoise:
                    return "Lọc nhiễu";

                case AlgorithmTypeDisplay.ImageSmoothing:
                    return "Làm mịn ảnh";

                case AlgorithmTypeDisplay.EdgeDetection:
                    return "Phát hiện biên";

                case AlgorithmTypeDisplay.HistogramEqualization:
                    return "Cân bằng Histogram";

                case AlgorithmTypeDisplay.Morphology:
                    return "Hình thái học";

                default:
                    return value.ToString();
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}