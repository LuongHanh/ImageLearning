using ImageLearning.UI.Models;
using System;
using System.Text;
using System.Windows.Forms;

namespace ImageLearning.UI.SampleSolvers
{
    public class GammaSolver : ISampleSolver
    {
        public SampleSolveResult Solve(int[,,] matrix, AlgorithmParameters parameters)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            int channels = matrix.GetLength(2);
            double gamma = parameters.GammaValue;
            int[,,] result = new int[rows, cols, channels];
            bool isGray = channels == 1;

            StringBuilder sb = new StringBuilder();

            // ============================================================
            // LÝ THUYẾT
            // ============================================================

            sb.AppendLine("===== GIẢI BÀI TOÁN GAMMA CORRECTION =====");
            sb.AppendLine();
            sb.AppendLine($"Tham số sử dụng: gamma = {gamma}");
            sb.AppendLine();
            sb.AppendLine("GIẢI: ");

            // ============================================================
            // TẠO LUT
            // ============================================================

            int[] lut = new int[256];

            for (int i = 0; i < 256; i++)
            {
                double p = i / 255.0;
                double pp = Math.Pow(p, gamma);
                int value = Clamp255((int)(255 * pp));

                lut[i] = value;
            }

            sb.AppendLine();

            // ============================================================
            // ẢNH XÁM
            // ============================================================

            if (isGray)
            {
                sb.AppendLine("ĐẦU VÀO LÀ ẢNH XÁM");

                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < cols; j++)
                    {
                        int input = matrix[i, j, 0];
                        int output = lut[input];
                        double norm = input / 255.0;
                        double pow = Math.Pow(norm, gamma);
                        double raw = 255 * pow;
                        result[i, j, 0] = output;

                        sb.AppendLine($"Pixel ({i},{j}):");
                        sb.AppendLine($"   I = {input}");
                        sb.AppendLine($"   I' = 255 × (I / 255)^{gamma}");
                        sb.AppendLine($"      = 255 × ({input}/255)^{gamma}");
                        sb.AppendLine($"      = 255 × ({norm:F4})^{gamma}");
                        sb.AppendLine($"      = 255 × {pow:F4}");
                        sb.AppendLine($"      = {raw:F2}");
                        sb.AppendLine($"      ≈ {output}");
                        sb.AppendLine();
                    }
                }

                sb.AppendLine();
                sb.AppendLine("===== MA TRẬN KẾT QUẢ =====");

                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < cols; j++)
                    {
                        sb.Append(result[i, j, 0].ToString().PadLeft(5));
                    }
                    sb.AppendLine();
                }
            }

            // ============================================================
            // ẢNH MÀU
            // ============================================================

            else
            {
                sb.AppendLine("ĐẦU VÀO LÀ ẢNH MÀU RGB");

                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < cols; j++)
                    {
                        int r = matrix[i, j, 0];
                        int g = matrix[i, j, 1];
                        int b = matrix[i, j, 2];

                        int rOut = lut[r];
                        int gOut = lut[g];
                        int bOut = lut[b];

                        result[i, j, 0] = rOut;
                        result[i, j, 1] = gOut;
                        result[i, j, 2] = bOut;

                        sb.AppendLine($"Pixel ({i},{j})");

                        PrintGamma(sb, "R", r, rOut, gamma);
                        PrintGamma(sb, "G", g, gOut, gamma);
                        PrintGamma(sb, "B", b, bOut, gamma);

                        sb.AppendLine();
                    }
                }

                sb.AppendLine("===== MA TRẬN KẾT QUẢ (RGB) =====");

                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < cols; j++)
                    {
                        int r = result[i, j, 0];
                        int g = result[i, j, 1];
                        int b = result[i, j, 2];

                        sb.Append($"({r},{g},{b})".PadRight(15));
                    }

                    sb.AppendLine();
                }
            }

            // ============================================================
            // NHẬN XÉT
            // ============================================================

            sb.AppendLine();
            sb.AppendLine("===== NHẬN XÉT =====");

            if (gamma < 1)
                sb.AppendLine("gamma < 1 → ảnh sáng hơn.");
            else if (gamma > 1)
                sb.AppendLine("gamma > 1 → ảnh tối hơn.");
            else
                sb.AppendLine("gamma = 1 → ảnh không thay đổi.");

            sb.AppendLine("Sử dụng LUT giúp tăng tốc xử lý vì hàm pow chỉ được tính 256 lần.");

            return new SampleSolveResult
            {
                OutputMatrix = result,
                Log = sb.ToString()
            };
        }

        private void PrintGamma(StringBuilder sb, string ch, int input, int output, double gamma)
        {
            double norm = input / 255.0;
            double pow = Math.Pow(norm, gamma);
            double raw = 255 * pow;

            sb.AppendLine($"   {ch}:");
            sb.AppendLine($"      I = {input}");
            sb.AppendLine($"      I' = 255 × (I / 255)^{gamma}");
            sb.AppendLine($"         = 255 × ({input}/255)^{gamma}");
            sb.AppendLine($"         = 255 × ({norm:F4})^{gamma}");
            sb.AppendLine($"         = 255 × {pow:F4}");
            sb.AppendLine($"         = {raw:F2}");
            sb.AppendLine($"         ≈ {output}");
        }
        private int Clamp255(int v)
        {
            if (v < 0) return 0;
            if (v > 255) return 255;
            return v;
        }
    }
}