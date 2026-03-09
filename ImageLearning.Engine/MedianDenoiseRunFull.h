#pragma once
#include <opencv2/opencv.hpp>

cv::Mat MedianDenoiseRunFull(
    const cv::Mat& img,
    int theta);