#include "pch.h"
#include "GammaEngine.h"
#include <cmath>
#include <iostream>

using namespace cv;
using namespace std;

static inline int clamp255(int v)
{
    if (v < 0) return 0;
    if (v > 255) return 255;
    return v;
}

GammaEngine::GammaEngine(const Mat& input, double g, GammaMode m)
{
    src = input.clone();
    gamma = g;
    mode = m;
    if (m == GammaMode::Gray && input.channels() > 1)
    {
        cvtColor(input, src, COLOR_BGRA2GRAY);
    }
    else
    {
        src = input.clone();
    }
    result = src.clone();
    initial = result.clone();
    // Tạo luôn bảng tra cứu sẵn, chỉ cần tính 1 lần =====
    for (int i = 0; i < 256; i++)
    {
        double p = i / 255.0;
        double pp = pow(p, gamma);
        lut[i] = (uchar)clamp255((int)(255 * pp));
    }

    BuildSteps();
}

void GammaEngine::BuildSteps()
{
    // STEP 1
    AddStep("Clone source image",
        [this]()
        {
            result = src.clone();
            steps[current].log = "San sang xu ly\nHieu chinh gamma\nBat dau...\n";
        });

    // STEP theo ROW
    for (int y = 0; y < src.rows; y++)
    {
        AddStep("Gamma row " + std::to_string(y),
            [this, y]()
            {
                if (mode == GammaMode::Color)
                {
                    for (int x = 0; x < src.cols; x++)
                    {
                        Vec3b& p = result.at<Vec3b>(y, x);
                        p[0] = lut[p[0]];
                        p[1] = lut[p[1]];
                        p[2] = lut[p[2]];
                        if (x == (src.cols / 2)) {
                            steps[current].log =
                                "Last pixel (" + to_string(y) + "," + to_string(x) +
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
                        uchar& p = result.at<uchar>(y, x);
                        p = lut[p];
                        if (x == (src.cols / 2)) {
                            steps[current].log =
                                "Last pixel (" + to_string(y) + "," + to_string(x) + ") (gray, Out = " + to_string(p) + ")";
                        }
                    }
                }
            });
    }
}
