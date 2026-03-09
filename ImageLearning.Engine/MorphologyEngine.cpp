#include "pch.h"
#include "MorphologyEngine.h"
#include <sstream>

using namespace cv;
using namespace std;

MorphologyEngine::MorphologyEngine(const Mat& input,
    Mode m,
    KernelShape shape)
{
    mode = m;

    // đảm bảo nhị phân
    if (input.channels() > 1) {
        cvtColor(input, src, COLOR_BGR2GRAY);
    }
    else {
        src = input.clone();
    }

    threshold(src, src, 128, 255, THRESH_BINARY);
    result = src.clone();
    initial = result.clone();
    // ==============================
    // tạo kernel
    // ==============================
    if (shape == Square)
    {
        kernel = Mat::ones(3, 3, CV_8U);
    }
    else // Cross
    {
        kernel = (Mat_<uchar>(3, 3) <<
            0, 1, 0,
            1, 1, 1,
            0, 1, 0);
    }

    BuildSteps();
}

void MorphologyEngine::BuildSteps()
{
    int rows = src.rows;
    int cols = src.cols;

    // =====================================================
    // STEP 1 — SHOW KERNEL
    // =====================================================
    AddStep("Init structuring element (kernel)",
        [this]()
        {
            stringstream ss;
            ss << "Anh da duoc chuyen sang anh nhi phan\n";
            ss << "Mode: "
                << (mode == Erode ? "EROSION" : "DILATION");
            ss << "\nKernel 3x3:\n";

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                    ss << (int)kernel.at<uchar>(i, j) << " ";
                ss << "\n";
            }
            ss << "\nPhep bien doi hinh thai\nBat dau...\n";
            steps[current].log = ss.str();
        });

    // =====================================================
    // STEP 2 — PROCESS ROW BY ROW
    // =====================================================
    for (int y = 1; y < rows - 1; y++)
    {
        AddStep("Process row " + to_string(y),
            [this, y, cols]()
            {
                stringstream ss;

                for (int x = 1; x < cols - 1; x++)
                {
                    bool hit = false;
                    bool miss = false;

                    if (x == cols/2) {
                        ss << "Pixel(" << y << "," << x << ") "
                            << "scan: ";
                    }
                    // ===== scan 3x3 window =====
                    for (int ky = -1; ky <= 1; ky++)
                    {
                        for (int kx = -1; kx <= 1; kx++)
                        {
                            if (kernel.at<uchar>(ky + 1, kx + 1) == 0)
                                continue;

                            int val = src.at<uchar>(y + ky, x + kx) > 0 ? 1 : 0;

                            if (val == 1) hit = true;
                            if (val == 0) miss = true;
                            if (x == cols/2) {
							    ss << (int)src.at<uchar>(y + ky, x + kx) << " ";
                            }
                        }
                    }

                    int out;

                    if (mode == Erode)
                        out = miss ? 0 : 255;
                    else
                        out = hit ? 255 : 0;

                    result.at<uchar>(y, x) = out;
                    if (x == cols/2) {
                        ss << ", out = " << out;
                    }
                }

                steps[current].log = ss.str();
            });
    }
}
