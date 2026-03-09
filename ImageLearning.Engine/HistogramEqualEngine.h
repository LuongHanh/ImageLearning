#pragma once
#include "BaseAlgorithm.h"
#include <opencv2/opencv.hpp>
#include <vector>

class HistogramEqualEngine : public BaseAlgorithm
{
public:
    HistogramEqualEngine(const cv::Mat& input);

    void BuildSteps();

private:
    cv::Mat src;

    static const int L = 256;

    std::vector<int> hg;   // histogram
    std::vector<int> tg;   // cumulative
    std::vector<int> fg;   // mapping
};
