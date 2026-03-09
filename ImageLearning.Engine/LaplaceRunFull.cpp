#include "pch.h"
#include "LaplaceRunFull.h"
#include <cstring>
#include <cmath>
#include <algorithm>

static int clamp255(int v)
{
    if (v < 0) return 0;
    if (v > 255) return 255;
    return v;
}

cv::Mat LaplaceRunFull(const cv::Mat& img)
{
    if (img.empty())
        return cv::Mat();

    // ===== Convert to gray =====
    cv::Mat gray;
    if (img.channels() > 1)
        cv::cvtColor(img, gray, cv::COLOR_BGR2GRAY);
    else
        gray = img.clone();

    cv::Mat result = gray.clone();

    // ===== Kernel =====
    int H[3][3] = {
        {0, 1, 0},
        {1,-4, 1},
        {0, 1, 0}
    };

    int r = 1;

    for (int y = r; y < gray.rows - r; y++)
    {
        for (int x = r; x < gray.cols - r; x++)
        {
            int sum = 0;

            for (int dy = -r; dy <= r; dy++)
            {
                for (int dx = -r; dx <= r; dx++)
                {
                    sum += gray.at<uchar>(y + dy, x + dx)
                        * H[dy + 1][dx + 1];
                }
            }

            sum = std::abs(sum);
            result.at<uchar>(y, x) = clamp255(sum);
        }
    }

    return result;
}