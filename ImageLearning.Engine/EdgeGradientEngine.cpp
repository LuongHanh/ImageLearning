#include "pch.h"
#include "EdgeGradientEngine.h"
#include <cmath>

using namespace cv;
using namespace std;

static inline int clamp255(int v)
{
    if (v < 0) return 0;
    if (v > 255) return 255;
    return v;
}

EdgeGradientEngine::EdgeGradientEngine(const Mat& input, GradientType type)
    : mode(type)
{
    if (input.channels() > 1)
        cvtColor(input, src, COLOR_BGR2GRAY);
    else
        src = input.clone();

    result = src.clone();
    initial = result.clone();
    string logText = "Anh xam da san sang\n";
    
    // ===== init kernel =====
    if (mode == GradientType::Sobel)
    {
        int sx[3][3] = {
            {-1,0,1},
            {-2,0,2},
            {-1,0,1}
        };

        int sy[3][3] = {
            {-1,-2,-1},
            {0,0,0},
            {1,2,1}
        };
        logText += "Phat hien bien voi Sobel\n";
        memcpy(Hx, sx, sizeof(Hx));
        memcpy(Hy, sy, sizeof(Hy));
    }
    else
    {
        int px[3][3] = {
            {-1,0,1},
            {-1,0,1},
            {-1,0,1}
        };

        int py[3][3] = {
            {-1,-1,-1},
            {0,0,0},
            {1,1,1}
        };
        logText += "Phat hien bien voi Prewitt\n";
        memcpy(Hx, px, sizeof(Hx));
        memcpy(Hy, py, sizeof(Hy));
    }
    logText += "Bat dau...\n";
    AddStep("Init", [this, logText]()
    {
        steps[current].log = logText;
    });
    BuildSteps();
}
void EdgeGradientEngine::BuildSteps()
{
    int r = 1;

    for (int y = r; y < src.rows - r; y++)
    {
        AddStep("Process row " + to_string(y),
            [this, y, r]()
            {
                string logText = "";

                for (int x = r; x < src.cols - r; x++)
                {
                    int gx = 0;
                    int gy = 0;

                    for (int dy = -r; dy <= r; dy++)
                    {
                        for (int dx = -r; dx <= r; dx++)
                        {
                            int pixel = src.at<uchar>(y + dy, x + dx);

                            int kx = Hx[dy + 1][dx + 1];
                            int ky = Hy[dy + 1][dx + 1];

                            gx += pixel * kx;
                            gy += pixel * ky;
                        }
                    }

                    int mag = (int)sqrt(gx * gx + gy * gy);
                    mag = clamp255(mag);

                    result.at<uchar>(y, x) = (uchar)mag;
                    if (x == (src.cols / 2)) {
                        logText = "Pixel (" + to_string(y) + "," + to_string(x) + ")";
                        logText +=
                            " Gx=" + to_string(gx) +
                            " Gy=" + to_string(gy) +
                            " -> G=" + to_string(mag);
                    }
                }

                steps[current].log = logText;
            });
    }
}
