#include "pch.h"
#include "HistogramEqualRunFull.h"
#include <vector>
#include <cmath>
#include <algorithm>

static int clamp255(int v)
{
    if (v < 0) return 0;
    if (v > 255) return 255;
    return v;
}

cv::Mat HistogramEqualRunFull(const cv::Mat& img)
{
    if (img.empty())
        return cv::Mat();

    const int L = 256;

    // ===== Convert to gray =====
    cv::Mat gray;
    if (img.channels() > 1)
        cv::cvtColor(img, gray, cv::COLOR_BGR2GRAY);
    else
        gray = img.clone();

    cv::Mat result = gray.clone();

    int M = gray.rows;
    int N = gray.cols;

    // ===== hg, tg, fg =====
    std::vector<int> hg(L, 0);
    std::vector<int> tg(L, 0);
    std::vector<int> fg(L, 0);

    // =====================================================
    // STEP 1 — HISTOGRAM
    // =====================================================
    for (int y = 0; y < M; y++)
        for (int x = 0; x < N; x++)
            hg[gray.at<uchar>(y, x)]++;

    // =====================================================
    // STEP 2 — CUMULATIVE
    // =====================================================
    tg[0] = hg[0];
    for (int g = 1; g < L; g++)
        tg[g] = tg[g - 1] + hg[g];

    // =====================================================
    // STEP 3 — TB
    // =====================================================
    int TB = (M * N) / L;
    if (TB == 0)
        return gray.clone();

    // =====================================================
    // STEP 4 — BUILD fg
    // =====================================================
    for (int g = 0; g < L; g++)
    {
        int value = (int)std::round((double)tg[g] / TB) - 1;

        value = clamp255(value);
        fg[g] = value;
    }

    // =====================================================
    // STEP 5 — APPLY
    // =====================================================
    for (int y = 0; y < M; y++)
    {
        for (int x = 0; x < N; x++)
        {
            int oldVal = gray.at<uchar>(y, x);
            result.at<uchar>(y, x) = (uchar)fg[oldVal];
        }
    }

    return result;
}