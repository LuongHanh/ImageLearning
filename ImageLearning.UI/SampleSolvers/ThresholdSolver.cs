using System;
using System.Text;
using ImageLearning.UI.Models;

namespace ImageLearning.UI.SampleSolvers
{
    public class ThresholdSolver : ISampleSolver
    {
        public SampleSolveResult Solve(int[,,] roi, AlgorithmParameters parameters)
        {
            int rows = roi.GetLength(0);
            int cols = roi.GetLength(1);
            int channels = roi.GetLength(2);
            int T = parameters.ThresholdValue;
            int[,,] result = new int[rows, cols, channels];
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("BÀI TOÁN TÁCH NGƯỠNG CỐ ĐỊNH (THRESHOLD)");
            sb.AppendLine($"Ngưỡng T = {T}");
            sb.AppendLine();
            sb.AppendLine("GIẢI:");

            for (int y = 0; y < rows; y++)
            {
                for (int x = 0; x < cols; x++)
                {
                    int pre = roi[y, x, 0];
                    int output;

                    if (pre < T)
                        output = 255;
                    else
                        output = 0;

                    result[y, x, 0] = output;

                    sb.AppendLine($"Pixel ({y},{x})");
                    sb.AppendLine($"Pre = {pre} → New = {output}");
                    sb.AppendLine();
                }
            }

            sb.AppendLine("===== MA TRẬN KẾT QUẢ =====");

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                    sb.Append(result[i, j, 0].ToString().PadLeft(5));
                sb.AppendLine();
            }

            sb.AppendLine();
            sb.AppendLine("Nhận xét:");
            sb.AppendLine("→ Đây là Binary Inverse Threshold.");
            sb.AppendLine("→ T càng lớn thì vùng trắng càng nhiều.");
            sb.AppendLine("→ Dùng nhiều trong phân đoạn ảnh.");

            return new SampleSolveResult
            {
                OutputMatrix = result,
                Log = sb.ToString()
            };
        }
    }
}