#include "pch.h"
#include <iostream>
#include "GrayscaleRunFull.h"

cv::Mat GrayscaleRunFull(const cv::Mat& img)
{
    if (img.empty())
        return cv::Mat();

    if (img.channels() == 1)
        return img.clone();

    cv::Mat src;
    cv::cvtColor(img, src, cv::COLOR_BGRA2BGR);

    cv::Mat result(src.rows, src.cols, CV_8UC1);

    for (int y = 0; y < src.rows; y++)
    {
        for (int x = 0; x < src.cols; x++)
        {
            cv::Vec3b bgr = src.at<cv::Vec3b>(y, x);  // 🔧 dùng src

            uchar gray = static_cast<uchar>(
                0.299 * bgr[2] +
                0.587 * bgr[1] +
                0.114 * bgr[0]);

            result.at<uchar>(y, x) = gray;
        }
    }

    return result;
}