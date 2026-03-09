#pragma once
#include <opencv2/opencv.hpp>

cv::Mat EdgeGradientRunFull(
    const cv::Mat& img,
    int gradientType);