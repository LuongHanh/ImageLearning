#pragma once
#include "BaseAlgorithm.h"

using namespace cv;

enum class GammaMode
{
    Color,
    Gray
};

class GammaEngine : public BaseAlgorithm
{
public:
    GammaEngine(const Mat& input, double gamma, GammaMode mode);

    void BuildSteps();

private:
    Mat src;
    double gamma;
    GammaMode mode;

    uchar lut[256]; // bảng tra cứu
};
