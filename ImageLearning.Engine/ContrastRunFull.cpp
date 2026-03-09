#include "pch.h"
#include "ContrastRunFull.h"
#include <iostream>

static int clamp255(int v)
{
    if (v < 0) return 0;
    if (v > 255) return 255;
    return v;
}

cv::Mat ContrastRunFull(const cv::Mat& img, int p0, double C)
{
    if (img.empty())
        return cv::Mat();

    cv::Mat result = img.clone();

    bool isGrayMode = (p0 == 1);

    // ================= COLOR MODE =================
    if (!isGrayMode && img.channels() == 3)
    {
        for (int y = 0; y < result.rows; y++)
        {
            for (int x = 0; x < result.cols; x++)
            {
                cv::Vec3b& pixel = result.at<cv::Vec3b>(y, x);

                for (int k = 0; k < 3; k++)
                {
                    int val = static_cast<int>(pixel[k] * C);
                    pixel[k] = clamp255(val);
                }
            }
        }
    }
    // ================= GRAY MODE =================
    else
    {
        // Nếu ảnh màu mà chọn gray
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
                int val = static_cast<int>(pixel * C);
                pixel = clamp255(val);
            }
        }
    }

    return result;
}