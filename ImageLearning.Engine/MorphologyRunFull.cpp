#include "pch.h"
#include "MorphologyRunFull.h"

cv::Mat MorphologyRunFull(
    const cv::Mat& img,
    int mode,
    int kernelShape)
{
    if (img.empty())
        return cv::Mat();

    // ===== Convert to gray =====
    cv::Mat gray;
    if (img.channels() > 1)
        cv::cvtColor(img, gray, cv::COLOR_BGR2GRAY);
    else
        gray = img.clone();

    // ===== Threshold binary =====
    cv::threshold(gray, gray, 128, 255, cv::THRESH_BINARY);

    cv::Mat result = gray.clone();

    // ==============================
    // Build kernel
    // ==============================
    cv::Mat kernel;

    if (kernelShape == 1) // Square
    {
        kernel = cv::Mat::ones(3, 3, CV_8U);
    }
    else // Cross
    {
        kernel = (cv::Mat_<uchar>(3, 3) <<
            0, 1, 0,
            1, 1, 1,
            0, 1, 0);
    }

    int rows = gray.rows;
    int cols = gray.cols;

    // ==============================
    // Process (bỏ biên 1 pixel)
    // ==============================
    for (int y = 1; y < rows - 1; y++)
    {
        for (int x = 1; x < cols - 1; x++)
        {
            bool hit = false;
            bool miss = false;

            for (int ky = -1; ky <= 1; ky++)
            {
                for (int kx = -1; kx <= 1; kx++)
                {
                    if (kernel.at<uchar>(ky + 1, kx + 1) == 0)
                        continue;

                    int val =
                        gray.at<uchar>(y + ky, x + kx) > 0 ? 1 : 0;

                    if (val == 1) hit = true;
                    if (val == 0) miss = true;
                }
            }

            int out;

            if (mode == 2) // Erode
                out = miss ? 0 : 255;
            else          // Dilate
                out = hit ? 255 : 0;

            result.at<uchar>(y, x) = static_cast<uchar>(out);
        }
    }

    return result;
}