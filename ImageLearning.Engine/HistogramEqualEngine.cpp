#include "pch.h"
#include "HistogramEqualEngine.h"
#include <sstream>
#include <algorithm>

using namespace cv;
using namespace std;

HistogramEqualEngine::HistogramEqualEngine(const Mat& input)
{
    // luôn convert sang gray cho chắc
    if (input.channels() > 1)
        cvtColor(input, src, COLOR_BGR2GRAY);
    else
        src = input.clone();

    result = src.clone();
    initial = result.clone();
    hg.assign(L, 0);
    tg.assign(L, 0);
    fg.assign(L, 0);

    BuildSteps();
}

void HistogramEqualEngine::BuildSteps()
{
    int M = src.rows;
    int N = src.cols;
    stringstream ss;
    ss << "Anh xam da san sang\n";
    ss << "Can bang luoc do xam\n";
    ss << "Bat dau...\n";
    // =====================================================
    // STEP 1 — INIT
    // =====================================================
    AddStep("Init hg, tg, fg arrays",
        [this]()
        {
            fill(hg.begin(), hg.end(), 0);
            fill(tg.begin(), tg.end(), 0);
            fill(fg.begin(), fg.end(), 0);
        });

    // =====================================================
    // STEP 2 — HISTOGRAM
    // =====================================================
    AddStep("Compute histogram h(g)",
        [this]()
        {
            for (int y = 0; y < src.rows; y++)
                for (int x = 0; x < src.cols; x++)
                    hg[src.at<uchar>(y, x)]++;
        });

    // =====================================================
    // STEP 3 — CUMULATIVE
    // =====================================================
    AddStep("Compute cumulative t(g)",
        [this]()
        {
            tg[0] = hg[0];

            for (int g = 1; g < L; g++)
                tg[g] = tg[g - 1] + hg[g];
        });

    // =====================================================
    // STEP 4 — TB
    // =====================================================
    AddStep("Compute TB = (M*N)/L",
        [this, M, N]()
        {
            int TB = (M * N) / L;
        });

    // =====================================================
    // STEP 5 — BUILD TABLE hg | tg | TB | fg
    // =====================================================
    AddStep("Build mapping table hg | tg | TB | fg",
        [this, M, N]()
        {
            int TB = (M * N) / L;

            for (int g = 0; g < L; g++)
            {
                int value = (int)round((double)tg[g] / TB) - 1;

                if (value < 0) value = 0;
                if (value > 255) value = 255;

                fg[g] = value;
            }
        });

    // =====================================================
    // STEP 6 — APPLY (ROW BY ROW)
    // =====================================================
    for (int y = 0; y < src.rows; y++)
    {
        AddStep("Apply row " + to_string(y),
            [this, y]()
            {
                stringstream ss;

                for (int x = 0; x < src.cols; x++)
                {
                    int oldVal = src.at<uchar>(y, x);
                    int newVal = fg[oldVal];

                    result.at<uchar>(y, x) = (uchar)newVal;
                    if (x == (src.cols / 2)) {
                        ss << "Last pixel(" << y << "," << x << ") | "
                            << "Old: " << oldVal
                            << "  New: " << newVal;
                    }
                }

                steps[current].log = ss.str();
            });
    }
}
