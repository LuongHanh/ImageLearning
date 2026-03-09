#include "pch.h"
#include "MeanDenoiseRunFull.h"
#include <cmath>

cv::Mat MeanDenoiseRunFull(
    const cv::Mat& img,
    int theta)
{
    if (img.empty())
        return cv::Mat();

    cv::Mat gray;

    // Auto convert giống engine
    if (img.channels() > 1)
        cv::cvtColor(img, gray, cv::COLOR_BGR2GRAY);
    else
        gray = img.clone();

    cv::Mat result = gray.clone();

	int ksize = 3; // Kích thước kernel (3x3)
    int r = ksize / 2;

    for (int y = r; y < gray.rows - r; y++)
    {
        for (int x = r; x < gray.cols - r; x++)
        {
            int sum = 0;

            for (int dy = -r; dy <= r; dy++)
            {
                for (int dx = -r; dx <= r; dx++)
                {
                    sum += gray.at<uchar>(y + dy, x + dx);
                }
            }

            int mean = sum / (ksize * ksize);

            uchar origin = gray.at<uchar>(y, x);

            uchar out =
                (std::abs(origin - mean) <= theta)
                ? origin
                : static_cast<uchar>(mean);

            result.at<uchar>(y, x) = out;
        }
    }

    return result;
}