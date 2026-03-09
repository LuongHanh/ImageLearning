#include "pch.h"
#include "BaseAlgorithm.h"

using namespace cv;

void BaseAlgorithm::AddStep(const std::string& code, std::function<void()> action)
{
    Step s;
    s.code = code;
    s.action = action;
    steps.push_back(s);
}

void BaseAlgorithm::StepForward()
{
    if (!valid) return;

    if (current + 1 >= (int)steps.size())
        return;

    current++;

    steps[current].action();

    steps[current].snapshot = result.clone();
}

void BaseAlgorithm::StepBackward()
{
    if (current <= 0)
    {
        current = -1;
        result = initial.clone();
        return;
    }

    current--;
    result = steps[current].snapshot.clone();
}


void BaseAlgorithm::Reset()
{
    current = -1;

    if (!initial.empty())
        result = initial.clone();
}

bool BaseAlgorithm::IsFinished() const
{
    return current + 1 >= (int)steps.size();
}

const Mat& BaseAlgorithm::GetImage() const
{
    return result;
}

std::string BaseAlgorithm::GetLog() const
{
    if (current < 0) return "";
    return steps[current].log;
}
