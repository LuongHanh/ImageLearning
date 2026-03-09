#pragma once

#include <opencv2/opencv.hpp>

cv::Mat RunAlgorithm(
    int type,
    const cv::Mat& img,
    int p0,
    int p1,
    int p2,
    int p3);
