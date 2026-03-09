#include "pch.h"
#include "LaplaceEngine.h"

using namespace cv;
using namespace std;

static inline int clamp255(int v)
{
    if (v < 0) return 0;
    if (v > 255) return 255;
    return v;
}

LaplaceEngine::LaplaceEngine(const Mat& input)
{
    if (input.channels() > 1)
        cvtColor(input, src, COLOR_BGR2GRAY);
    else
        src = input.clone();
    result = src.clone();
    initial = result.clone();
    int k[3][3] = {
        {0,1,0},
        {1,-4,1},
        {0,1,0}
    };

    memcpy(H, k, sizeof(H));
    BuildSteps();
}
void LaplaceEngine::BuildSteps()
{
    int r = 1;

    string logText = "Anh xam da san sang\nPhat hien bien voi Laplace\nBat dau...\n";
    AddStep("Init", [this, logText]()
    {
         steps[current].log = logText;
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
                        for (int dx = -r; dx <= r; dx++)
                            sum += src.at<uchar>(y + dy, x + dx) *
                            H[dy + 1][dx + 1];

                    sum = clamp255(abs(sum));

                    result.at<uchar>(y, x) = sum;
                    if (x == (src.cols / 2)) {
                        logText += "Pixel(" + to_string(y) + "," + to_string(x) +
                            ") result = " + to_string(sum);
                    }
                }

                steps[current].log = logText;
            });
    }
}
