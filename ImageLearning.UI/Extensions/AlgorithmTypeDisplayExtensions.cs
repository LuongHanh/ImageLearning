using ImageLearning.UI.Models;

namespace ImageLearning.UI.Extensions
{
    public static class AlgorithmTypeDisplayExtensions
    {
        public static string ToVietnamese(this AlgorithmTypeDisplay type)
        {
            switch (type)
            {
                case AlgorithmTypeDisplay.Grayscale:
                    return "Chuyển ảnh xám";

                case AlgorithmTypeDisplay.Brightness:
                    return "Điều chỉnh độ sáng";

                case AlgorithmTypeDisplay.Contrast:
                    return "Điều chỉnh tương phản";

                case AlgorithmTypeDisplay.Gamma:
                    return "Hiệu chỉnh Gamma";

                case AlgorithmTypeDisplay.Threshold:
                    return "Phân ngưỡng";

                case AlgorithmTypeDisplay.Denoise:
                    return "Khử nhiễu";

                case AlgorithmTypeDisplay.ImageSmoothing:
                    return "Làm mượt ảnh";

                case AlgorithmTypeDisplay.EdgeDetection:
                    return "Phát hiện biên";

                case AlgorithmTypeDisplay.HistogramEqualization:
                    return "Cân bằng Histogram";

                case AlgorithmTypeDisplay.Morphology:
                    return "Toán tử hình thái";

                default:
                    return type.ToString();
            }
        }
    }
}