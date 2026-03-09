#include "pch.h"
#include "AlgorithmDispatcher.h"
#include "GrayscaleRunFull.h"
#include "BrightnessRunFull.h"
#include "ContrastRunFull.h"
#include "EdgeGradientRunFull.h"
#include "GammaRunFull.h"
#include "HistogramEqualRunFull.h"
#include "LaplaceRunFull.h"
#include "MeanDenoiseRunFull.h"
#include "MedianDenoiseRunFull.h"
#include "MorphologyRunFull.h"
#include "ThresholdRunFull.h"

cv::Mat RunAlgorithm(
    int type,
    const cv::Mat& img,
    int p0,
    int p1,
    int p2,
    int p3)
{
    switch (type)
    {
        case 0: return GrayscaleRunFull(img);
        case 1: return BrightnessRunFull(img, p0, p1);
        case 2: return ContrastRunFull(img, p0, p1);
        case 3: return GammaRunFull(img, p0, p1);
        case 4: return ThresholdRunFull(img, p0, p1);
        case 5:
        case 6:
            if (p2 == 1) return MedianDenoiseRunFull(img, p1);
            else return MeanDenoiseRunFull(img, p1);
        case 7: 
            if (p2 == 1 || p2 == 2) {
                return EdgeGradientRunFull(img, p2);
            }
            else return LaplaceRunFull(img);
        case 8: return HistogramEqualRunFull(img);
        case 9: return MorphologyRunFull(img, p2, p3);
        default: return img.clone();
    }
}