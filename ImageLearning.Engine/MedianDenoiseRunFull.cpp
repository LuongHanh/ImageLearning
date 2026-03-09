#include "pch.h"
#include "MedianDenoiseRunFull.h"
#include <vector>
#include <algorithm>
#include <cmath>

cv::Mat MedianDenoiseRunFull(
    const cv::Mat& img,
    int theta)
{
    if (img.empty())
        return cv::Mat();

    cv::Mat gray;

    // auto convert to gray giống engine
    if (img.channels() > 1)
        cv::cvtColor(img, gray, cv::COLOR_BGR2GRAY);
    else
        gray = img.clone();

    cv::Mat result = gray.clone();
	int ksize = 3; // kernel size 
    int r = ksize / 2;

    for (int y = r; y < gray.rows - r; y++)
    {
        for (int x = r; x < gray.cols - r; x++)
        {
            std::vector<uchar> window;
            window.reserve(ksize * ksize);

            for (int dy = -r; dy <= r; dy++)
            {
                for (int dx = -r; dx <= r; dx++)
                {
                    window.push_back(
                        gray.at<uchar>(y + dy, x + dx));
                }
            }

            std::sort(window.begin(), window.end());

            uchar median =
                window[window.size() / 2];

            uchar origin =
                gray.at<uchar>(y, x);

            uchar out =
                (std::abs(origin - median) <= theta)
                ? origin
                : median;

            result.at<uchar>(y, x) = out;
        }
    }

    return result;
}