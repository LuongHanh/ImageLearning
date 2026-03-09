using System;
using System.Text;
using ImageLearning.UI.Models;

namespace ImageLearning.UI.SampleSolvers
{
    public class HistogramEqualizationSolver : ISampleSolver
    {
        private const int L = 256;
        public SampleSolveResult Solve(int[,,] roi, AlgorithmParameters parameters)
        {
            int rows = roi.GetLength(0);
            int cols = roi.GetLength(1);
            int totalPixels = rows * cols;
            int channels = roi.GetLength(2);
            int[,,] result = new int[rows, cols, channels];
            StringBuilder sb = new StringBuilder();

            // ============================================================
            // LÝ THUYẾT
            // ============================================================

            sb.AppendLine("BÀI TOÁN CÂN BẰNG LƯỢC ĐỒ XÁM");
            sb.AppendLine("(HISTOGRAM EQUALIZATION)");
            sb.AppendLine();

            int[] hg = new int[L];
            int[] tg = new int[L];
            int[] fg = new int[L];

            // ============================================================
            // STEP 1 — INIT
            // ============================================================

            sb.AppendLine("STEP 1 — Khởi tạo");
            sb.AppendLine("hg[g] = 0");
            sb.AppendLine("tg[g] = 0");
            sb.AppendLine("fg[g] = 0");
            sb.AppendLine();

            for (int i = 0; i < L; i++)
            {
                hg[i] = 0;
                tg[i] = 0;
                fg[i] = 0;
            }

            // ============================================================
            // STEP 2 — HISTOGRAM
            // ============================================================

            sb.AppendLine("STEP 2 — Tính Histogram h(g)");

            for (int y = 0; y < rows; y++)
            {
                for (int x = 0; x < cols; x++)
                {
                    int g = roi[y, x, 0];
                    hg[g]++;
                }
            }

            sb.AppendLine("10 giá trị histogram đầu:");
            for (int i = 0; i < 10; i++)
                sb.AppendLine($"h({i}) = {hg[i]}");

            sb.AppendLine();

            // ============================================================
            // STEP 3 — CUMULATIVE
            // ============================================================

            sb.AppendLine("STEP 3 — Histogram tích lũy t(g)");

            tg[0] = hg[0];

            for (int g = 1; g < L; g++)
                tg[g] = tg[g - 1] + hg[g];

            sb.AppendLine("10 giá trị t(g) đầu:");

            for (int i = 0; i < 10; i++)
                sb.AppendLine($"t({i}) = {tg[i]}");

            sb.AppendLine();

            // ============================================================
            // STEP 4 — TB
            // ============================================================

            int TB = totalPixels / L;
            if (TB == 0) TB = 1;

            sb.AppendLine("STEP 4 — Tính TB");
            sb.AppendLine("TB = (M × N) / L");
            sb.AppendLine($"TB = ({rows} × {cols}) / {L}");
            sb.AppendLine($"TB = {TB}");
            sb.AppendLine();

            // ============================================================
            // STEP 5 — MAPPING
            // ============================================================

            sb.AppendLine("STEP 5 — Tính hàm ánh xạ f(g)");
            sb.AppendLine("f(g) = round( t(g) / TB ) - 1");
            sb.AppendLine();

            for (int g = 0; g < L; g++)
            {
                double raw = (double)tg[g] / TB;
                int value = (int)Math.Round(raw) - 1;

                if (value < 0) value = 0;
                if (value > 255) value = 255;

                fg[g] = value;
            }

            sb.AppendLine("10 giá trị f(g) đầu:");

            for (int i = 0; i < 10; i++)
                sb.AppendLine($"f({i}) = {fg[i]}");

            sb.AppendLine();

            // ============================================================
            // STEP 6 — APPLY
            // ============================================================

            sb.AppendLine("STEP 6 — Áp dụng hàm ánh xạ vào ảnh");

            for (int y = 0; y < rows; y++)
            {
                for (int x = 0; x < cols; x++)
                {
                    int oldVal = roi[y, x, 0];
                    int newVal = fg[oldVal];

                    result[y, x, 0] = newVal;

                    sb.AppendLine(
                        $"Pixel ({y},{x}) : " +
                        $"g = {oldVal} → f({oldVal}) = {newVal}");
                }
            }

            // ============================================================
            // RESULT MATRIX
            // ============================================================

            sb.AppendLine();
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

            sb.AppendLine("Histogram Equalization giúp:");
            sb.AppendLine("• Dàn đều histogram.");
            sb.AppendLine("• Tăng độ tương phản toàn cục.");
            sb.AppendLine("• Làm rõ chi tiết ở vùng tối và vùng sáng.");

            sb.AppendLine();
            sb.AppendLine("Phương pháp dựa trên histogram tích lũy.");

            return new SampleSolveResult
            {
                OutputMatrix = result,
                Log = sb.ToString()
            };
        }
    }
}