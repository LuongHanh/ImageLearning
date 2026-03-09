using System;
using System.Text;
using ImageLearning.UI.Models;

namespace ImageLearning.UI.SampleSolvers
{
    public class MorphologySolver : ISampleSolver
    {
        public SampleSolveResult Solve(int[,,] roi, AlgorithmParameters parameters)
        {
            int rows = roi.GetLength(0);
            int cols = roi.GetLength(1);
            int channels = roi.GetLength(2);
            var mode = parameters.MorphologyType;
            var shape = parameters.StructShape;
            int[,,] result = new int[rows, cols, channels];

            StringBuilder sb = new StringBuilder();

            sb.AppendLine("BÀI TOÁN HÌNH THÁI HỌC (MORPHOLOGY)");
            sb.AppendLine();
            sb.AppendLine($"Phép toán: {mode}");
            sb.AppendLine($"Kernel: {shape} (3x3)");
            sb.AppendLine();
            
            sb.AppendLine("GIẢI:");
            // =====================================================
            // STEP 2 — KERNEL
            // =====================================================
            if(channels > 1)
            {
                sb.AppendLine("Vui lòng trích ảnh nhị phân!");
                return new SampleSolveResult
                {
                    OutputMatrix = result,
                    Log = sb.ToString()
                };
            }
            int[,] kernel = new int[3, 3];

            if (shape == StructElementShape.Square)
            {
                for (int i = 0; i < 3; i++)
                    for (int j = 0; j < 3; j++)
                        kernel[i, j] = 1;
            }
            else
            {
                kernel = new int[3, 3]
                {
                    {0,1,0},
                    {1,1,1},
                    {0,1,0}
                };
            }

            // =====================================================
            // STEP 3 — MORPHOLOGY
            // =====================================================
            for (int y = 1; y < rows - 1; y++)
            {
                for (int x = 1; x < cols - 1; x++)
                {
                    bool hit = false;
                    bool miss = false;

                    sb.AppendLine($"Pixel ({y},{x})");
                    sb.AppendLine("Cửa sổ 3x3:");

                    for (int ky = -1; ky <= 1; ky++)
                    {
                        for (int kx = -1; kx <= 1; kx++)
                        {
                            if (kernel[ky + 1, kx + 1] == 0)
                                continue;

                            int val = roi[y + ky, x + kx, 0];

                            sb.Append(val.ToString().PadLeft(4));

                            if (val == 255) hit = true;
                            if (val == 0) miss = true;
                        }

                        sb.AppendLine();
                    }

                    int output;

                    if (mode == MorphologyType.Erode)
                    {
                        sb.AppendLine("Erosion rule:");
                        sb.AppendLine("Nếu tồn tại pixel 0 → output = 0");

                        output = miss ? 0 : 255;
                    }
                    else
                    {
                        sb.AppendLine("Dilation rule:");
                        sb.AppendLine("Nếu tồn tại pixel 1 → output = 255");

                        output = hit ? 255 : 0;
                    }

                    result[y, x, 0] = output;

                    sb.AppendLine($"Output = {output}");
                    sb.AppendLine();
                }
            }

            // =====================================================
            // STEP 4 — RESULT
            // =====================================================

            sb.AppendLine("===== MA TRẬN KẾT QUẢ =====");

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                    sb.Append(result[i, j, 0].ToString().PadLeft(5));
                sb.AppendLine();
            }

            sb.AppendLine();
            sb.AppendLine("===== NHẬN XÉT =====");
            sb.AppendLine("• Erosion làm co vật thể.");
            sb.AppendLine("• Dilation làm nở vật thể.");
            sb.AppendLine("• Kernel Square tác động mạnh hơn Cross.");
            sb.AppendLine("• Morphology thường áp dụng trên ảnh nhị phân.");

            return new SampleSolveResult
            {
                OutputMatrix = result,
                Log = sb.ToString()
            };
        }
    }
}