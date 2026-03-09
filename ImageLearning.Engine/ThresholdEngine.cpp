#include "pch.h"
#include "ThresholdEngine.h"
#include <iostream>

using namespace cv;
using namespace std;

ThresholdEngine::ThresholdEngine(const Mat& input, int threshold)
{
    T = threshold;

	if (input.channels() == 3 || input.channels() == 4) // chuyển sang ảnh xám
        cvtColor(input, src, COLOR_BGR2GRAY);
    else
        src = input.clone();

    result = src.clone();
    initial = result.clone();
    BuildSteps();
}

void ThresholdEngine::BuildSteps()
{
    // ===== STEP 1 — kiểm tra ảnh xám =====
    AddStep("Prepare grayscale image",
        [this]()
        {
            result = src.clone();
            steps[current].log = "Anh xam da san sang\nTach nguong co dinh\nBat dau...\n";
        });

    // ===== STEP theo ROW =====
    for (int y = 0; y < src.rows; y++)
    {
        AddStep("Threshold row " + to_string(y),
            [this, y]()
            {
                if (src.channels() != 1)
                    return;

                for (int x = 0; x < src.cols; x++)
                {
                    uchar& p = result.at<uchar>(y, x);
                    uchar pre = p;
                    if (p < T)
                        p = 255;
                    else
                        p = 0;
                    if (x == (src.cols / 2)) {
                        steps[current].log =
                            "Pixel (" + to_string(y) + ", " + to_string(x) + ")" +
                            " Pre = " + to_string(pre) + " New = " + to_string(p);
                    }
                }
            });
    }
}
