#include "pch.h"
#include "BrightnessEngine.h"
#include <algorithm>

using namespace cv;
using namespace std;

BrightnessEngine::BrightnessEngine(const Mat& input, int value, BrightnessMode m)
{
    src = input.clone();
    C = value;
    mode = m;
    if (m == BrightnessMode::Gray && input.channels() > 1)
    {
        cvtColor(input, src, COLOR_BGRA2GRAY);
    }
    else
    {
        src = input.clone();
    }
    result = src.clone(); // ban đầu hiển thị ảnh gốc
    BuildSteps();
}

void BrightnessEngine::BuildSteps()
{
    AddStep("Clone source image",
        [this]()
        {
            result = src.clone();
            steps[current].log = "San sang xu ly\nNang cao do sang\nBat dau...\n";
        });

    for (int y = 0; y < src.rows; y++)
    {
        AddStep("Process row " + to_string(y),
            [this, y]()
            {
                if (mode == BrightnessMode::Color)
                {
                    for (int x = 0; x < src.cols; x++)
                    {
                        Vec3b srcpi = src.at<Vec3b>(y, x);
                        Vec3b& p = result.at<Vec3b>(y, x);

                        for (int k = 0; k < 3; k++)
                        {
                            int val = srcpi[k] + C;

                            if (val < 0) val = 0;
                            if (val > 255) val = 255;

                            p[k] = (uchar)val;
                        }
                        if (x == (src.cols/2)) {
                            steps[current].log =
                                "Pixel (" + to_string(y) + "," + to_string(x) +
                                ") (color, R=" + to_string((int)p[2]) +
                                " G=" + to_string((int)p[1]) +
                                " B=" + to_string((int)p[0]) +
                                ")";
                        }
                    }
                }
                else // GRAY
                {
                    for (int x = 0; x < src.cols; x++)
                    {
                        uchar srcpi = src.at<uchar>(y, x);
                        uchar& p = result.at<uchar>(y, x);
                        int val = srcpi + C;

                        if (val < 0) val = 0;
                        if (val > 255) val = 255;

                        p = (uchar)val;
                        if (x == (src.cols / 2)) {
                            steps[current].log =
                                "Pixel (" + to_string(y) + "," + to_string(x) + ") (gray, Out = " + to_string(p) + ")";
                        }
                    }
                }
            });
    }
}
