using System;
using System.Text;
using ImageLearning.UI.Models;

namespace ImageLearning.UI.SampleSolvers
{
    public class GrayscaleSolver : ISampleSolver
    {
        public SampleSolveResult Solve(int[,,] matrix, AlgorithmParameters parameters)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            int channels = matrix.GetLength(2);
            bool isGray = channels == 1;
            int[,,] result = new int[rows, cols, 1];
            StringBuilder sb = new StringBuilder();

            // ============================================================
            // LÝ THUYẾT
            // ============================================================

            sb.AppendLine("CHUYỂN ẢNH MÀU SANG ẢNH XÁM (GRAYSCALSE)");
            sb.AppendLine();
            sb.AppendLine("GIẢI:");

            // ============================================================
            // TRƯỜNG HỢP ẢNH XÁM
            // ============================================================

            if (isGray)
            {
                sb.AppendLine("Ảnh đầu vào đã là ảnh xám.");
                sb.AppendLine("Không cần chuyển đổi.");
                sb.AppendLine();

                sb.AppendLine("===== MA TRẬN ẢNH XÁM =====");

                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < cols; j++)
                    {
                        sb.Append(matrix[i, j, 0].ToString().PadLeft(5));
                        result[i, j, 0] = matrix[i, j, 0];
                    }
                    sb.AppendLine();
                }
            }

            // ============================================================
            // TRƯỜNG HỢP ẢNH MÀU
            // ============================================================

            else
            {

                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < cols; j++)
                    {
                        int r = matrix[i, j, 0];
                        int g = matrix[i, j, 1];
                        int b = matrix[i, j, 2];

                        double grayRaw =
                            0.299 * r +
                            0.587 * g +
                            0.114 * b;

                        int gray = (int)Math.Round(grayRaw);

                        result[i, j, 0] = gray;

                        sb.AppendLine($"Pixel ({i},{j})");

                        sb.AppendLine(
                            $"   Gray = 0.299×{r} + 0.587×{g} + 0.114×{b}");

                        sb.AppendLine(
                            $"        = {grayRaw:F2} → làm tròn = {gray}");

                        sb.AppendLine();
                    }
                }

                sb.AppendLine("===== MA TRẬN ẢNH XÁM KẾT QUẢ =====");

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
            // NHẬN XÉT
            // ============================================================

            sb.AppendLine();
            sb.AppendLine("===== NHẬN XÉT =====");

            sb.AppendLine("Ảnh xám chỉ chứa thông tin cường độ sáng.");
            sb.AppendLine("Việc chuyển sang grayscale giúp giảm dữ liệu từ 3 kênh xuống 1 kênh.");
            sb.AppendLine("Điều này giúp tăng tốc nhiều thuật toán xử lý ảnh.");

            return new SampleSolveResult
            {
                OutputMatrix = result,
                Log = sb.ToString()
            };
        }
    }
}