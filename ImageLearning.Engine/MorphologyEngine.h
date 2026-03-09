#pragma once
#include "BaseAlgorithm.h"
#include <opencv2/opencv.hpp>

using namespace cv;

class MorphologyEngine : public BaseAlgorithm
{
public:
    enum Mode
    {
        Erode,
        Dilate
    };

    enum KernelShape
    {
        Square,
        Cross
    };

    MorphologyEngine(const Mat& input,
        Mode mode,
        KernelShape shape);

    void BuildSteps();

private:
    Mat src;
    Mat kernel;

    Mode mode;
};
