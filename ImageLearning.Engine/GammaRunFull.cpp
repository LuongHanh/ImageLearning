#include "pch.h"
#include "GammaRunFull.h"
#include <cmath>
#include <algorithm>

static int clamp255(int v)
{
    if (v < 0) return 0;
    if (v > 255) return 255;
    return v;
}


cv::Mat GammaRunFull(const cv::Mat& img, int p0, double gamma)
{
    if (img.empty())
        return cv::Mat();

    // ===== TẠO LUT (giống engine step của mày) =====
    uchar lut[256];
    for (int i = 0; i < 256; i++)
    {
        double p = i / 255.0;
        double pp = std::pow(p, gamma);
        lut[i] = clamp255(static_cast<int>(255 * pp));
    }

    bool isGrayMode = (p0 == 1);

    cv::Mat result = img.clone();

    // ================= COLOR MODE =================
    if (!isGrayMode && img.channels() == 3)
    {
        for (int y = 0; y < result.rows; y++)
        {
            for (int x = 0; x < result.cols; x++)
            {
                cv::Vec3b& pixel = result.at<cv::Vec3b>(y, x);

                pixel[0] = lut[pixel[0]];
                pixel[1] = lut[pixel[1]];
                pixel[2] = lut[pixel[2]];
            }
        }
    }
    // ================= GRAY MODE =================
    else
    {
        // Nếu ảnh màu nhưng user chọn gray
        if (img.channels() >  1)
        {
            cv::Mat gray;
            cv::cvtColor(img, gray, cv::COLOR_BGR2GRAY);
            result = gray;
        }

        for (int y = 0; y < result.rows; y++)
        {
            for (int x = 0; x < result.cols; x++)
            {
                uchar& pixel = result.at<uchar>(y, x);
                pixel = lut[pixel];
            }
        }
    }

    return result;
}