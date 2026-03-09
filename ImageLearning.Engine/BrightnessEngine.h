#pragma once
#include "BaseAlgorithm.h"

using namespace cv;

enum class BrightnessMode
{
    Color,
    Gray
};

class BrightnessEngine : public BaseAlgorithm
{
public:
    BrightnessEngine(const Mat& input, int C, BrightnessMode mode);

    void BuildSteps();

private:
    Mat src;
    int C;
    BrightnessMode mode;
};
