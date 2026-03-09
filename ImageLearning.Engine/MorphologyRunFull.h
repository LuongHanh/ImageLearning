#pragma once
#include <opencv2/opencv.hpp>

cv::Mat MorphologyRunFull(
    const cv::Mat& img,
    int mode,        // 1 = Dilate, 2 = Erode
    int kernelShape  // 1 = Square, 2 = Cross
);