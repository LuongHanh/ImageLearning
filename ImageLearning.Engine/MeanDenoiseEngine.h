#pragma once
#include "BaseAlgorithm.h"

using namespace cv;

class MeanDenoiseEngine : public BaseAlgorithm
{
public:
    MeanDenoiseEngine(const Mat& input, int theta, int ksize = 3);

    void BuildSteps();

private:
    Mat src;
    int theta;
    int ksize;
};
