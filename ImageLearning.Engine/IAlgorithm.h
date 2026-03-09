#pragma once
#include <opencv2/opencv.hpp>
#include <string>

class IAlgorithm
{
public:
    virtual ~IAlgorithm() = default;

    virtual void StepForward() = 0;
    virtual void StepBackward() = 0;
    virtual void Reset() = 0;
    virtual bool IsFinished() const = 0;

    virtual const cv::Mat& GetImage() const = 0;
    virtual std::string GetLog() const = 0;
};
