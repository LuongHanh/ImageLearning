#pragma once

#include "BaseAlgorithm.h"
#include <opencv2/opencv.hpp>

using namespace cv;

class GrayscaleEngine : public BaseAlgorithm
{
public:
    // truyền ảnh input vào
    GrayscaleEngine(const Mat& input);

private:
    Mat src;

    // chỉ dùng nội bộ, KHÔNG override
    void BuildSteps();
};
