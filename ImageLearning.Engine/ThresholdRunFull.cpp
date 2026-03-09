#include "pch.h"
#include "ThresholdRunFull.h"

cv::Mat ThresholdRunFull(const cv::Mat& img, int /*p0*/, int T)
{
    if (img.empty())
        return cv::Mat();

    cv::Mat gray;

    // Nếu ảnh màu → chuyển sang grayscale
    if (img.channels() >  1)
        cv::cvtColor(img, gray, cv::COLOR_BGR2GRAY);
    else
        gray = img.clone();

    cv::Mat result = gray.clone();

    for (int y = 0; y < result.rows; y++)
    {
        for (int x = 0; x < result.cols; x++)
        {
            uchar& p = result.at<uchar>(y, x);

            if (p < T)
                p = 255;
            else
                p = 0;
        }
    }

    return result;
}