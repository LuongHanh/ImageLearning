using System;
using System.Text;
using System.Linq;
using System.Collections.Generic;
using ImageLearning.UI.Models;

namespace ImageLearning.UI.SampleSolvers
{
    public class DenoiseSmoothingSolver : ISampleSolver
    {
        public SampleSolveResult Solve(int[,,] roi, AlgorithmParameters parameters)
        {
            int rows = roi.GetLength(0);
            int cols = roi.GetLength(1);
            int channels = roi.GetLength(2);
            int theta = parameters.Theta;

            int ksize = theta <= 1 ? 3 : theta;
            if (ksize % 2 == 0) ksize += 1;

            int r = ksize / 2;

            var mode = parameters.DenoiseSmoothingType;

            StringBuilder sb = new StringBuilder();

            // ============================================================
            // LÝ THUYẾT
            // ============================================================

            sb.AppendLine("BỘ LỌC KHỬ NHIỄU / LÀM MỊN ẢNH");
            sb.AppendLine();
            sb.AppendLine($"Kernel size = {ksize} x {ksize}");
            sb.AppendLine($"Theta = {theta}");
            sb.AppendLine($"Phương pháp lọc: {mode}");
            sb.AppendLine();
            sb.AppendLine("GIẢI:");

            int[,,] result = new int[rows, cols, channels];

            // copy biên
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    result[i, j, 0] = roi[i, j, 0];

            // ============================================================
            // DUYỆT PIXEL
            // ============================================================

            for (int y = r; y < rows - r; y++)
            {
                for (int x = r; x < cols - r; x++)
                {
                    sb.AppendLine($"Pixel ({y},{x})");

                    int origin = roi[y, x, 0];

                    // ====================================================
                    // MEAN FILTER
                    // ====================================================

                    if (mode == DenoiseSmoothingType.Mean)
                    {
                        sb.AppendLine("Kernel:");

                        int sum = 0;

                        for (int dy = -r; dy <= r; dy++)
                        {
                            for (int dx = -r; dx <= r; dx++)
                            {
                                int v = roi[y + dy, x + dx, 0];
                                sum += v;

                                sb.Append(v.ToString().PadLeft(4));
                            }
                            sb.AppendLine();
                        }

                        int mean = sum / (ksize * ksize);

                        sb.AppendLine();
                        sb.AppendLine($"Sum = {sum}");
                        sb.AppendLine($"Mean = {mean}");

                        int diff = Math.Abs(origin - mean);

                        sb.AppendLine($"|{origin} - {mean}| = {diff}");

                        int output =
                            (diff <= theta)
                            ? origin
                            : mean;

                        result[y, x, 0] = output;

                        sb.AppendLine($"Output = {output}");
                        sb.AppendLine();
                    }

                    // ====================================================
                    // MEDIAN FILTER
                    // ====================================================

                    else if (mode == DenoiseSmoothingType.Median)
                    {
                        sb.AppendLine("Kernel:");

                        List<int> window = new List<int>();

                        for (int dy = -r; dy <= r; dy++)
                        {
                            for (int dx = -r; dx <= r; dx++)
                            {
                                int v = roi[y + dy, x + dx, 0];

                                window.Add(v);

                                sb.Append(v.ToString().PadLeft(4));
                            }
                            sb.AppendLine();
                        }

                        sb.AppendLine();

                        window.Sort();

                        sb.AppendLine("Sorted window:");

                        foreach (var v in window)
                            sb.Append(v.ToString().PadLeft(4));

                        sb.AppendLine();

                        int median = window[window.Count / 2];

                        sb.AppendLine($"Median = {median}");

                        int diff = Math.Abs(origin - median);

                        sb.AppendLine($"|{origin} - {median}| = {diff}");

                        int output =
                            (diff <= theta)
                            ? origin
                            : median;

                        result[y, x, 0] = output;

                        sb.AppendLine($"Output = {output}");
                        sb.AppendLine();
                    }
                }
            }

            // ============================================================
            // MA TRẬN KẾT QUẢ
            // ============================================================

            sb.AppendLine("===== MA TRẬN KẾT QUẢ =====");

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                    sb.Append(result[i, j, 0].ToString().PadLeft(5));

                sb.AppendLine();
            }

            // ============================================================
            // NHẬN XÉT
            // ============================================================

            sb.AppendLine();
            sb.AppendLine("===== NHẬN XÉT =====");

            sb.AppendLine("Mean Filter:");
            sb.AppendLine("→ Làm mượt ảnh bằng cách lấy trung bình các pixel lân cận.");
            sb.AppendLine("→ Có thể làm mờ biên.");

            sb.AppendLine();

            sb.AppendLine("Median Filter:");
            sb.AppendLine("→ Lấy giá trị trung vị của cửa sổ.");
            sb.AppendLine("→ Khử nhiễu muối tiêu rất hiệu quả.");
            sb.AppendLine("→ Giữ biên tốt hơn Mean filter.");

            return new SampleSolveResult
            {
                OutputMatrix = result,
                Log = sb.ToString()
            };
        }
    }
}