#include "pch.h"
#include "GrayscaleEngine.h"
#include <iostream>

using namespace cv;
using namespace std;

bool IsGrayImage(const cv::Mat& img)
{
    if (img.channels() == 1)
        return true;

    if (img.channels() == 3)
    {
        for (int y = 0; y < img.rows; y++)
        {
            for (int x = 0; x < img.cols; x++)
            {
                cv::Vec3b bgr = img.at<cv::Vec3b>(y, x);

                if (bgr[0] != bgr[1] || bgr[1] != bgr[2])
                    return false;
            }
        }
        return true;
    }

    return false;
}

GrayscaleEngine::GrayscaleEngine(const Mat& input)
{
    if (input.empty())
        return;

    // ===== Chuẩn hóa input =====
    if (input.channels() == 4)
        cvtColor(input, src, COLOR_BGRA2BGR);
    else
        src = input.clone();

    // Nếu ảnh đã là xám
    if (IsGrayImage(src))
    {
        result = src.clone();

        AddStep("Image already grayscale",
            [this]()
            {
                steps[current].log =
                    "Anh da la anh xam. Khong can chuyen doi.";
            });

        return;
    }

    // result ban đầu = ảnh màu
    result = src.clone();

    BuildSteps();
}

void GrayscaleEngine::BuildSteps()
{
    // STEP 1 — copy ảnh gốc
    AddStep("Copy original image",
        [this]()
        {
            result = src.clone();
            steps[current].log = "San sang chuyen doi sang anh xam\nBat dau...\n";
        });

    // STEP theo ROW
    for (int y = 0; y < src.rows; y++)
    {
        AddStep("Process row " + to_string(y),
            [this, y]()
            {
                for (int x = 0; x < src.cols; x++)
                {
                    Vec3b bgr = src.at<Vec3b>(y, x);

                    uchar gray = static_cast<uchar>(
                        0.299 * bgr[2] +
                        0.587 * bgr[1] +
                        0.114 * bgr[0]);
                    // ⭐ ghi lại 3 kênh
                    Vec3b& pixel = result.at<Vec3b>(y, x);
                    pixel[0] = gray;
                    pixel[1] = gray;
                    pixel[2] = gray;
                    if (x == (src.cols / 2)) {
                        steps[current].log =
                            "Pixel (" + to_string(y) + "," + to_string(x) + ") |Gray = " + to_string(gray);
                    }
                }
            });
    }
}
