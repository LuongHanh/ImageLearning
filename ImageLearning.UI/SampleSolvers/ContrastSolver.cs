using System;
using System.Text;
using ImageLearning.UI.Models;

namespace ImageLearning.UI.SampleSolvers
{
    public class ContrastSolver : ISampleSolver
    {
        public SampleSolveResult Solve(int[,,] matrix, AlgorithmParameters parameters)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            int channels = matrix.GetLength(2);
            double C = parameters.ContrastValue;
            int[,,] result = new int[rows, cols, channels];
            bool isGray = channels == 1;

            StringBuilder sb = new StringBuilder();

            // ============================================================
            // LÝ THUYẾT
            // ============================================================

            sb.AppendLine("GIẢI BÀI TOÁN TĂNG CƯỜNG ĐỘ TƯƠNG PHẢN (CONTRAST)");
            sb.AppendLine();
            sb.AppendLine($"Tham số sử dụng: C = {C}");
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

                        double rawDouble = input * C;
                        int raw = (int)Math.Round(rawDouble);

                        int output = Math.Max(0, Math.Min(255, raw));

                        result[i, j, 0] = output;

                        sb.AppendLine(
                            $"Pixel ({i},{j}): {input} × {C} = {rawDouble:F2} → làm tròn = {raw} → clamp = {output}");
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

                        double rRawD = r * C;
                        double gRawD = g * C;
                        double bRawD = b * C;

                        int rRaw = (int)Math.Round(rRawD);
                        int gRaw = (int)Math.Round(gRawD);
                        int bRaw = (int)Math.Round(bRawD);

                        int rOut = Math.Max(0, Math.Min(255, rRaw));
                        int gOut = Math.Max(0, Math.Min(255, gRaw));
                        int bOut = Math.Max(0, Math.Min(255, bRaw));

                        result[i, j, 0] = rOut;
                        result[i, j, 1] = gOut;
                        result[i, j, 2] = bOut;

                        sb.AppendLine($"Pixel ({i},{j})");

                        sb.AppendLine($"   R: {r} × {C} = {rRawD:F2} → làm tròn = {rRaw} → clamp = {rOut}");
                        sb.AppendLine($"   G: {g} × {C} = {gRawD:F2} → làm tròn = {gRaw} → clamp = {gOut}");
                        sb.AppendLine($"   B: {b} × {C} = {bRawD:F2} → làm tròn = {bRaw} → clamp = {bOut}");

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

            if (C > 1)
                sb.AppendLine("C > 1 → Độ tương phản tăng (ảnh sắc nét hơn).");
            else if (C < 1)
                sb.AppendLine("C < 1 → Độ tương phản giảm (ảnh mờ hơn).");
            else
                sb.AppendLine("C = 1 → Ảnh không thay đổi.");

            return new SampleSolveResult
            {
                OutputMatrix = result,
                Log = sb.ToString()
            };
        }
    }
}