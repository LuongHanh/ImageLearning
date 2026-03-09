#pragma once
#include "BaseAlgorithm.h"

class LaplaceEngine : public BaseAlgorithm
{
public:
    LaplaceEngine(const cv::Mat& input);

    void BuildSteps();

private:
    cv::Mat src;
    int H[3][3];
};
