#pragma once
#include "BaseAlgorithm.h"
#include <opencv2/opencv.hpp>

enum class GradientType
{
    Sobel,
    Prewitt
};

class EdgeGradientEngine : public BaseAlgorithm
{
public:
    EdgeGradientEngine(const cv::Mat& input, GradientType type);

    void BuildSteps();

private:
    cv::Mat src;
    GradientType mode;

    int Hx[3][3];
    int Hy[3][3];
};
