#include "pch.h"
#include "BrightnessRunFull.h"
#include <iostream>
static int clamp255(int v)
{
    if (v < 0) return 0;
    if (v > 255) return 255;
    return v;
}
cv::Mat BrightnessRunFull(const cv::Mat& img, int p0, int C)
{
    if (img.empty())
        return cv::Mat();

    cv::Mat result = img.clone();

    bool isGrayMode = (p0 == 1);

    // ================= COLOR MODE =================
    if (!isGrayMode && img.channels() == 3)
    {
        for (int y = 0; y < img.rows; y++)
        {
            for (int x = 0; x < img.cols; x++)
            {
                cv::Vec3b& pixel = result.at<cv::Vec3b>(y, x);

                for (int k = 0; k < 3; k++)
                {
                    int val = pixel[k] + C;
                    val = clamp255(val);
                    pixel[k] = static_cast<uchar>(val);
                }
            }
        }
    }
    // ================= GRAY MODE =================
    else
    {
        // Nếu ảnh đang là ảnh màu mà user chọn gray
        if (img.channels() > 1)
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
                int val = pixel + C;
                val = clamp255(val);
                pixel = static_cast<uchar>(val);
            }
        }
    }

    return result;
}