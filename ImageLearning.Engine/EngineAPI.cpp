#include "pch.h"
#include "EngineAPI.h"
#include <opencv2/opencv.hpp>
#include <string>
#include <Windows.h>

#include "IAlgorithm.h"

// ==== include engines ====
#include "GrayscaleEngine.h"
#include "BrightnessEngine.h"
#include "ContrastEngine.h"
#include "GammaEngine.h"
#include "ThresholdEngine.h"
#include "MedianDenoiseEngine.h"
#include "MeanDenoiseEngine.h"
#include "EdgeGradientEngine.h"
#include "LaplaceEngine.h"
#include "HistogramEqualEngine.h"
#include "MorphologyEngine.h"
#include "AlgorithmDispatcher.h"
#include <ranges>

using namespace cv;
using namespace std;

// =======================================================
// helper cast
// =======================================================
static inline IAlgorithm* A(void* h)
{
    return reinterpret_cast<IAlgorithm*>(h);
}

static std::string WideToUtf8(const wchar_t* w)
{
    if (!w) return "";

    int size = WideCharToMultiByte(
        CP_UTF8,
        0,
        w,
        -1,
        nullptr,
        0,
        nullptr,
        nullptr);

    if (size <= 0) return "";

    std::string result(size - 1, 0);  // bỏ null terminator

    WideCharToMultiByte(
        CP_UTF8,
        0,
        w,
        -1,
        &result[0],   // ⭐ dùng cái này
        size - 1,
        nullptr,
        nullptr);

    return result;
}
static cv::Mat ReadImageUnicode(const wchar_t* path)
{
    FILE* f = nullptr;

    if (_wfopen_s(&f, path, L"rb") != 0 || !f)
        return cv::Mat();

    fseek(f, 0, SEEK_END);
    long size = ftell(f);
    rewind(f);

    std::vector<uchar> buffer(size);

    fread(buffer.data(), 1, size, f);
    fclose(f);

    return cv::imdecode(buffer, cv::IMREAD_UNCHANGED);
}
unsigned char* ExportMat(
    const cv::Mat& mat,
    int* width,
    int* height,
    int* channels,
    int* stride)
{
    static cv::Mat temp;

    if (mat.channels() == 1)
    {
        cv::cvtColor(mat, temp, cv::COLOR_GRAY2BGR);
    }
    else
    {
        temp = mat.clone();
    }

    *width = temp.cols;
    *height = temp.rows;
    *channels = temp.channels();
    *stride = static_cast<int>(temp.step);
    printf("WIDTH=%d HEIGHT=%d CH=%d STRIDE=%d\n",
        temp.cols,
        temp.rows,
        temp.channels(),
        (int)temp.step);
    return temp.data;
}

static cv::Mat g_sample;
static cv::Mat g_roi;
static cv::Mat g_result;

extern "C"                                                                                                                                                         
{

    // =======================================================
    // CREATE
    // =======================================================
    ENGINE_API void* CreateAlgorithm(
        int type, //Tên thuật toán
        const wchar_t* path, //path ảnh
        int p0, // color=0/gray=1
        int p1, // param
        int p2, // option 1
        int p3  // option 2
        )
    {
        try
        {
            cv::Mat img = ReadImageUnicode(path);

            if (img.empty())
                return nullptr;

            switch (type)
            {
            case 0:  return new GrayscaleEngine(img);

            case 1: {
                BrightnessMode mode =
                    (p0 == 1) ? BrightnessMode::Gray: BrightnessMode::Color;

                return new BrightnessEngine(img, p1, mode);
            }

            case 2: {
                ContrastMode mode =
                    (p0 == 1) ? ContrastMode::Gray : ContrastMode::Color;

                return new ContrastEngine(img, p1, mode);
            }

            case 3: {
                GammaMode mode =
                    (p0 == 1) ? GammaMode::Gray : GammaMode::Color;

                return new GammaEngine(img, p1, mode);
            }

            case 4:  return new ThresholdEngine(img, p1);

            case 5:
            case 6:
                if(p2==1) return new MedianDenoiseEngine(img, p1);
                else return new MeanDenoiseEngine(img, p1);

            case 7:
            {
                if (p2 == 1 || p2 == 2) {
                    GradientType type =
                        (p2 == 1) ? GradientType::Sobel
                        : GradientType::Prewitt;
                    return new EdgeGradientEngine(img, type);
                }
                else return new LaplaceEngine(img);

            }

            case 8:  return new HistogramEqualEngine(img);

            case 9:
            {
                MorphologyEngine::Mode mode =
                    (p2 == 1) ? MorphologyEngine::Dilate
                    : MorphologyEngine::Erode;

                MorphologyEngine::KernelShape shape =
                    (p3 == 1) ? MorphologyEngine::Square
                    : MorphologyEngine:: Cross;

                return new MorphologyEngine(img, mode, shape);
            }

            default:
                return nullptr;
            }
        }
        catch (const std::exception& e)
        {
            OutputDebugStringA(e.what());
            return nullptr;
        }
    }



    // =======================================================
    // STEP CONTROL
    // =======================================================
    ENGINE_API void StepForward(void* h)
    {
        if (!h) return;
        A(h)->StepForward();
    }

    ENGINE_API void StepBackward(void* h)
    {
        if (!h) return;
        A(h)->StepBackward();
    }

    ENGINE_API void Reset(void* h)
    {
        if (!h) return;
        A(h)->Reset();
    }

    ENGINE_API bool IsFinished(void* h)
    {
        if (!h) return true;
        return A(h)->IsFinished();
    }



    // =======================================================
    // IMAGE
    // =======================================================
    ENGINE_API unsigned char* GetImage(
        void* h,
        int* width,
        int* height,
        int* channels,
        int* stride)
    {
        if (!h) return nullptr;

        const Mat& img = A(h)->GetImage();

        if (img.empty())
            return nullptr;

        *width = img.cols;
        *height = img.rows;
        *channels = img.channels();
        *stride = static_cast<int>(img.step);

        return img.data;
    }

    // =======================================================
    // LOG
    // =======================================================
    ENGINE_API const char* GetLog(void* h)
    {
        if (!h) return "";

        static std::string buffer;

        buffer = A(h)->GetLog();

        return buffer.c_str();
    }

    // =======================================================
    // DESTROY
    // =======================================================
    ENGINE_API void Destroy(void* h)
    {
        if (!h) return;

        delete A(h);
    }
    
    ENGINE_API unsigned char* RunAlgorithmFull(
        int type,
        const wchar_t* path,
        int p0,
        int p1,
        int p2,
        int p3,
        int* width,
        int* height,
        int* channels,
        int* stride)
    {
        try
        {
            cv::Mat img = ReadImageUnicode(path);
            if (img.empty())
                return nullptr;
            g_sample = img.clone();
            g_result = RunAlgorithm(type, img, p0, p1, p2, p3);
            printf("RESULT W=%d H=%d CH=%d\n",
                g_result.cols,
                g_result.rows,
                g_result.channels());
            cv::imwrite("debug_result.png", g_result);

            return ExportMat(g_result, width, height, channels, stride);
        }
        catch (const cv::Exception& e)
        {
            OutputDebugStringA("OpenCV Exception\n");
            OutputDebugStringA(e.what());
            return nullptr;
        }
        catch (const std::exception& e)
        {
            OutputDebugStringA("STD Exception\n");
            OutputDebugStringA(e.what());
            return nullptr;
        }
        catch (...)
        {
            OutputDebugStringA("UNKNOWN EXCEPTION\n");
            return nullptr;
        }
    }
    ENGINE_API unsigned char* GetSampleMatrix(
        int startX,
        int startY,
        int roiWidth,
        int roiHeight,
        int* width,
        int* height,
        int* channels,
        int* stride)
    {
        if (g_sample.empty())
            return nullptr;

        int imgW = g_sample.cols;
        int imgH = g_sample.rows;

        // Clamp
        if (startX < 0) startX = 0;
        if (startY < 0) startY = 0;

        if (startX + roiWidth > imgW)
            startX = imgW - roiWidth;

        if (startY + roiHeight > imgH)
            startY = imgH - roiHeight;

        if (startX < 0) startX = 0;
        if (startY < 0) startY = 0;

        cv::Rect rect(startX, startY, roiWidth, roiHeight);

        g_roi = g_sample(rect).clone();   // clone vào biến khác

        *width = g_roi.cols;
        *height = g_roi.rows;
        *channels = g_roi.channels();
        *stride = g_roi.step;

        return g_roi.data;
    }
}
