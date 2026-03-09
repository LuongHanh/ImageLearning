using System;
using System.Text;
using ImageLearning.UI.Models;

namespace ImageLearning.UI.SampleSolvers
{
    public class BrightnessSolver : ISampleSolver
    {
        public SampleSolveResult Solve(int[,,] matrix, AlgorithmParameters parameters)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            int channels = matrix.GetLength(2);
            int C = parameters.BrightnessValue;
            int[,,] result = new int[rows, cols, channels];
            // Kiểm tra ảnh xám
            bool isGray = channels == 1;

            StringBuilder sb = new StringBuilder();

            // ============================================================
            // LÝ THUYẾT
            // ============================================================

            sb.AppendLine("GIẢI BÀI TOÁN NÂNG CAO ĐỘ SÁNG (BRIGHTNESS)");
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

                        int raw = input + C;

                        int output = Math.Max(0, Math.Min(255, raw));

                        result[i, j, 0] = output;

                        sb.AppendLine(
                            $"Pixel ({i},{j}): {input} + {C} = {raw} → clamp = {output}");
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

                        int rRaw = r + C;
                        int gRaw = g + C;
                        int bRaw = b + C;

                        int rOut = Math.Max(0, Math.Min(255, rRaw));
                        int gOut = Math.Max(0, Math.Min(255, gRaw));
                        int bOut = Math.Max(0, Math.Min(255, bRaw));

                        result[i, j, 0] = rOut;
                        result[i, j, 1] = gOut;
                        result[i, j, 2] = bOut;

                        sb.AppendLine($"Pixel ({i},{j})");
                        sb.AppendLine($"   R: {r} + {C} = {rRaw} → {rOut}");
                        sb.AppendLine($"   G: {g} + {C} = {gRaw} → {gOut}");
                        sb.AppendLine($"   B: {b} + {C} = {bRaw} → {bOut}");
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

            if (C > 0)
                sb.AppendLine("C > 0 → ảnh sáng hơn.");
            else if (C < 0)
                sb.AppendLine("C < 0 → ảnh tối hơn.");
            else
                sb.AppendLine("C = 0 → ảnh không thay đổi.");

            return new SampleSolveResult
            {
                OutputMatrix = result,
                Log = sb.ToString()
            };
        }
    }
}