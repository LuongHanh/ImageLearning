using System;
using System.Text;
using ImageLearning.UI.Models;

namespace ImageLearning.UI.SampleSolvers
{
    public class EdgeDetectionSolver : ISampleSolver
    {
        public SampleSolveResult Solve(int[,,] roi, AlgorithmParameters parameters)
        {
            int rows = roi.GetLength(0);
            int cols = roi.GetLength(1);
            int channels = roi.GetLength(2);
            var type = parameters.EdgeType;

            StringBuilder sb = new StringBuilder();

            // ============================================================
            // LÝ THUYẾT
            // ============================================================

            sb.AppendLine("PHÁT HIỆN BIÊN (EDGE DETECTION)");
            sb.AppendLine();
            sb.AppendLine($"Phương pháp sử dụng: {type}");
            sb.AppendLine();
            sb.AppendLine("GIẢI:");

            int[,,] result = new int[rows, cols, channels];

            int r = 1;

            // ============================================================
            // SOBEL / PREWITT
            // ============================================================

            if (type == EdgeType.Sobel || type == EdgeType.Prewitt)
            {
                int[,] Hx = new int[3, 3];
                int[,] Hy = new int[3, 3];

                if (type == EdgeType.Sobel)
                {
                    Hx = new int[,]
                    {
                        { -1, 0, 1 },
                        { -2, 0, 2 },
                        { -1, 0, 1 }
                    };

                    Hy = new int[,]
                    {
                        { -1, -2, -1 },
                        {  0,  0,  0 },
                        {  1,  2,  1 }
                    };
                }
                else
                {
                    Hx = new int[,]
                    {
                        { -1, 0, 1 },
                        { -1, 0, 1 },
                        { -1, 0, 1 }
                    };

                    Hy = new int[,]
                    {
                        { -1, -1, -1 },
                        {  0,  0,  0 },
                        {  1,  1,  1 }
                    };
                }

                sb.AppendLine("Kernel Gx:");
                PrintKernel(sb, Hx);

                sb.AppendLine("Kernel Gy:");
                PrintKernel(sb, Hy);

                sb.AppendLine();
                sb.AppendLine("===== TÍNH TOÁN CHI TIẾT =====");
                sb.AppendLine();

                for (int y = r; y < rows - r; y++)
                {
                    for (int x = r; x < cols - r; x++)
                    {
                        int gx = 0;
                        int gy = 0;

                        sb.AppendLine($"Pixel ({y},{x})");
                        sb.AppendLine("Window:");

                        for (int dy = -r; dy <= r; dy++)
                        {
                            for (int dx = -r; dx <= r; dx++)
                            {
                                int pixel = roi[y + dy, x + dx, 0];

                                int kx = Hx[dy + 1, dx + 1];
                                int ky = Hy[dy + 1, dx + 1];

                                gx += pixel * kx;
                                gy += pixel * ky;

                                sb.Append(pixel.ToString().PadLeft(4));
                            }
                            sb.AppendLine();
                        }

                        int magnitude = (int)Math.Sqrt(gx * gx + gy * gy);
                        magnitude = Clamp255(magnitude);

                        result[y, x, 0] = magnitude;

                        sb.AppendLine();
                        sb.AppendLine($"Gx = {gx}");
                        sb.AppendLine($"Gy = {gy}");
                        sb.AppendLine($"Gradient = sqrt(Gx² + Gy²)");
                        sb.AppendLine($"         = sqrt({gx}² + {gy}²)");
                        sb.AppendLine($"         = {magnitude}");
                        sb.AppendLine();
                    }
                }
            }

            // ============================================================
            // LAPLACE
            // ============================================================

            else if (type == EdgeType.Laplace)
            {
                int[,] H =
                {
                    { 0, 1, 0 },
                    { 1,-4, 1 },
                    { 0, 1, 0 }
                };

                sb.AppendLine("Kernel Laplace:");
                PrintKernel(sb, H);

                sb.AppendLine();
                sb.AppendLine("===== TÍNH TOÁN CHI TIẾT =====");
                sb.AppendLine();

                for (int y = r; y < rows - r; y++)
                {
                    for (int x = r; x < cols - r; x++)
                    {
                        int sum = 0;

                        sb.AppendLine($"Pixel ({y},{x})");
                        sb.AppendLine("Window:");

                        for (int dy = -r; dy <= r; dy++)
                        {
                            for (int dx = -r; dx <= r; dx++)
                            {
                                int pixel = roi[y + dy, x + dx, 0];
                                int k = H[dy + 1, dx + 1];

                                sum += pixel * k;

                                sb.Append(pixel.ToString().PadLeft(4));
                            }
                            sb.AppendLine();
                        }

                        int value = Clamp255(Math.Abs(sum));

                        result[y, x, 0] = value;

                        sb.AppendLine();
                        sb.AppendLine($"Sum = {sum}");
                        sb.AppendLine($"|Sum| = {Math.Abs(sum)}");
                        sb.AppendLine($"Output = {value}");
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

            sb.AppendLine("Sobel:");
            sb.AppendLine("→ Phát hiện biên theo gradient.");
            sb.AppendLine("→ Trọng số trung tâm lớn giúp giảm nhiễu.");

            sb.AppendLine();

            sb.AppendLine("Prewitt:");
            sb.AppendLine("→ Tương tự Sobel nhưng kernel đơn giản hơn.");

            sb.AppendLine();

            sb.AppendLine("Laplace:");
            sb.AppendLine("→ Sử dụng đạo hàm bậc hai.");
            sb.AppendLine("→ Phát hiện biên theo mọi hướng.");

            sb.AppendLine();

            sb.AppendLine("Giá trị gradient càng lớn → biên càng mạnh.");

            return new SampleSolveResult
            {
                OutputMatrix = result,
                Log = sb.ToString()
            };
        }

        private int Clamp255(int v)
        {
            if (v < 0) return 0;
            if (v > 255) return 255;
            return v;
        }

        private void PrintKernel(StringBuilder sb, int[,] k)
        {
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                    sb.Append(k[i, j].ToString().PadLeft(4));

                sb.AppendLine();
            }

            sb.AppendLine();
        }
    }
}