#pragma once
#include <opencv2/opencv.hpp>
#include <functional>
#include <string>

using namespace cv;

struct Step
{
    std::string code;              // dòng code hiển thị
    std::function<void()> action; // việc thực thi

    Mat snapshot;                 // ảnh sau bước
    std::string log;              // biến trung gian
};
