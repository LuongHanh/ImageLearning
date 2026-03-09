#include "pch.h"
#include "MeanDenoiseEngine.h"

using namespace cv;
using namespace std;

MeanDenoiseEngine::MeanDenoiseEngine(const Mat& input, int t, int k)
{
    theta = t;
    ksize = k;

    if (input.channels() > 1)
        cvtColor(input, src, COLOR_BGR2GRAY);
    else
        src = input.clone();

    result = src.clone();
    initial = result.clone();
    BuildSteps();
}

void MeanDenoiseEngine::BuildSteps()
{
    int r = ksize / 2;

    AddStep("Init result image",
        [this]()
        {
            result = src.clone();
            steps[current].log = "Anh xam da san sang\nLoc trung binh\nBat dau...\n";
        });

    for (int y = r; y < src.rows - r; y++)
    {
        AddStep("Process row " + to_string(y),
            [this, y, r]()
            {
                string logText = "";

                for (int x = r; x < src.cols - r; x++)
                {
                    int sum = 0;

                    for (int dy = -r; dy <= r; dy++)
                    {
                        for (int dx = -r; dx <= r; dx++)
                        {
                            uchar v = src.at<uchar>(y + dy, x + dx);

                            sum += v;
                        }
                    }

                    int mean = sum / (ksize * ksize);
                    uchar origin = src.at<uchar>(y, x);

                    uchar out =
                        (abs(origin - mean) <= theta) ? origin : mean;

                    result.at<uchar>(y, x) = out;
                    if (x == (src.cols / 2)) {
                        logText += "Pixel(" + to_string(y) + "," + to_string(x) + "): ";
                        logText += "Sum=" + to_string(sum);
                        logText += " Mean=" + to_string(mean);
                        logText += " -> Out=" + to_string((int)out);
                    }
                }

                steps[current].log = logText;
            });
    }
}
