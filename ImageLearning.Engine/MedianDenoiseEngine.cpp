#include "pch.h"
#include "MedianDenoiseEngine.h"
#include <algorithm>

using namespace cv;
using namespace std;

MedianDenoiseEngine::MedianDenoiseEngine(const Mat& input, int t, int k)
{
    theta = t;
    ksize = k;

    // auto gray
    if (input.channels() > 1)
        cvtColor(input, src, COLOR_BGR2GRAY);
    else
        src = input.clone();
    result = src.clone();
    initial = result.clone();

    BuildSteps();
}

void MedianDenoiseEngine::BuildSteps()
{
    int r = ksize / 2;

    AddStep("Init result image",
        [this]()
        {
            result = src.clone();
            steps[current].log = "Anh xam da san sang\nLoc trung vi\nBat dau...\n";
        });

    for (int y = r; y < src.rows - r; y++)
    {
        AddStep("Process row " + to_string(y),
            [this, y, r]()
            {
                string logText = "";

                for (int x = r; x < src.cols - r; x++)
                {
                    vector<uchar> window;

                    for (int dy = -r; dy <= r; dy++)
                    {
                        for (int dx = -r; dx <= r; dx++)
                        {
                            uchar v = src.at<uchar>(y + dy, x + dx);
                            window.push_back(v);
                        }
                    }

                    sort(window.begin(), window.end());
                    if (x == (src.cols / 2)) {
                        logText += "Pixel (" + to_string(y) + ", " + to_string(x) + "):\n";
                        logText += "Sorted: ";
                        for (auto v : window)
                            logText += to_string((int)v) + " ";
                    }
                    uchar median = window[window.size() / 2];
                    uchar origin = src.at<uchar>(y, x);

                    uchar out =
                        (abs(origin - median) <= theta) ? origin : median;

                    result.at<uchar>(y, x) = out;
                    if (x == (src.cols / 2)) {
                        logText += " -> Median=" + to_string((int)out);
                    }
                }

                steps[current].log = logText;
            });
    }
}
