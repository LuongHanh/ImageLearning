#include "pch.h"
#include "EdgeGradientRunFull.h"
#include <cmath>
#include <cstring>
#include <algorithm>

static int clamp255(int v)
{
    if (v < 0) return 0;
    if (v > 255) return 255;
    return v;
}

cv::Mat EdgeGradientRunFull(
    const cv::Mat& img,
    int gradientType)
{
    if (img.empty())
        return cv::Mat();

    // ===== Convert to Gray =====
    cv::Mat gray;
    if (img.channels() > 1)
        cv::cvtColor(img, gray, cv::COLOR_BGR2GRAY);
    else
        gray = img.clone();

    cv::Mat result = gray.clone();

    // ===== Init kernel =====
    int Hx[3][3];
    int Hy[3][3];

    if (gradientType == 1) // Sobel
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

        std::memcpy(Hx, sx, sizeof(Hx));
        std::memcpy(Hy, sy, sizeof(Hy));
    }
    else // Prewitt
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

        std::memcpy(Hx, px, sizeof(Hx));
        std::memcpy(Hy, py, sizeof(Hy));
    }

    int r = 1;

    for (int y = r; y < gray.rows - r; y++)
    {
        for (int x = r; x < gray.cols - r; x++)
        {
            int gx = 0;
            int gy = 0;

            for (int dy = -r; dy <= r; dy++)
            {
                for (int dx = -r; dx <= r; dx++)
                {
                    int pixel = gray.at<uchar>(y + dy, x + dx);

                    int kx = Hx[dy + 1][dx + 1];
                    int ky = Hy[dy + 1][dx + 1];

                    gx += pixel * kx;
                    gy += pixel * ky;
                }
            }

            int mag = static_cast<int>(std::sqrt(gx * gx + gy * gy));
            result.at<uchar>(y, x) = clamp255(mag);
        }
    }

    return result;
}