#pragma once
#include "IAlgorithm.h"
#include "Step.h"
#include <vector>

using namespace cv;

class BaseAlgorithm : public IAlgorithm
{
protected:
    std::vector<Step> steps;
    int current = -1;
    bool valid = true;
    Mat initial;
    Mat result;

public:
    void StepForward() override;
    void StepBackward() override;
    void Reset() override;
    bool IsFinished() const override;

    const Mat& GetImage() const override;
    std::string GetLog() const override;

protected:
    void AddStep(const std::string& code, std::function<void()> action);
};
