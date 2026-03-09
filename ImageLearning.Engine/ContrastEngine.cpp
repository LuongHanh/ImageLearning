#include "pch.h"
#include "ContrastEngine.h"
#include <iostream>

using namespace cv;
using namespace std;

static inline int clamp255(int v)
{
    if (v < 0) return 0;
    if (v > 255) return 255;
    return v;
}

ContrastEngine::ContrastEngine(const Mat& input, double value, ContrastMode m)
{
    src = input.clone();
    C = value;
    mode = m;
    if (m == ContrastMode::Gray && input.channels() > 1)
    {
        cvtColor(input, src, COLOR_BGRA2GRAY);
    }
    else
    {
        src = input.clone();
    }
    result = src.clone();
    initial = result.clone();
    BuildSteps();
}

void ContrastEngine::BuildSteps()
{
    // ===== STEP 1 =====
    AddStep("Clone source image",
        [this]()
        {
            result = src.clone();
            steps[current].log = "San sang xu ly\nTang cuong do tuong phan\nBat dau...\n";
        });

    // ===== STEP theo ROW =====
    for (int y = 0; y < src.rows; y++)
    {
        AddStep("Contrast row " + to_string(y),
            [this, y]()
            {
                if (mode == ContrastMode::Color)
                {
                    for (int x = 0; x < src.cols; x++)
                    {
                        Vec3b srcpi = src.at<Vec3b>(y, x);
                        Vec3b& p = result.at<Vec3b>(y, x);

                        for (int k = 0; k < 3; k++)
                        {
                            int val = static_cast<int>(srcpi[k] * C);
                            p[k] = (uchar)clamp255(val);
                        }
                        if (x == (src.cols / 2)) {
                            steps[current].log =
                                "Pixel (" + to_string(y) + "," + to_string(x) +
                                ") (color, R=" + to_string((int)p[2]) +
                                " G=" + to_string((int)p[1]) +
                                " B=" + to_string((int)p[0]) +
                                ")";
                        }
                    }
                }
                else
                {
                    for (int x = 0; x < src.cols; x++)
                    {
                        uchar srcpi = src.at<uchar>(y, x);
                        uchar& p = result.at<uchar>(y, x);
                        int val = static_cast<int>(srcpi * C);
                        p = (uchar)clamp255(val);
                        if (x == (src.cols / 2)) {
                            steps[current].log =
                                "Pixel (" + to_string(y) + "," + to_string(x) + ") (gray, Out = " + to_string(p) + ")";
                        }
                    }
                }
            });
    }
}
