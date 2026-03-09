#pragma once
#include "BaseAlgorithm.h"

using namespace cv;

enum class ContrastMode
{
    Color,
    Gray
};

class ContrastEngine : public BaseAlgorithm
{
public:
    ContrastEngine(const Mat& input, double C, ContrastMode mode);

    void BuildSteps();

private:
    Mat src;
    double C;
    ContrastMode mode;
};
