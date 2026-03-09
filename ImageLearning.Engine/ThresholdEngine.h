#pragma once
#include "BaseAlgorithm.h"

using namespace cv;

class ThresholdEngine : public BaseAlgorithm
{
public:
    ThresholdEngine(const Mat& input, int T);

    void BuildSteps();

private:
    Mat src;
    int T;
};
