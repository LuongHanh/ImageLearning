using ImageLearning.UI.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImageLearning.UI.SampleSolvers
{
    public static class SampleSolverFactory
    {
        public static ISampleSolver Create(AlgorithmTypeDisplay? type)
        {
            switch (type)
            {
                case AlgorithmTypeDisplay.Brightness:
                    return new BrightnessSolver();

                case AlgorithmTypeDisplay.Contrast:
                    return new ContrastSolver();

                case AlgorithmTypeDisplay.Gamma:
                    return new GammaSolver();

                case AlgorithmTypeDisplay.Threshold:
                    return new ThresholdSolver();

                case AlgorithmTypeDisplay.Grayscale:
                    return new GrayscaleSolver();

                case AlgorithmTypeDisplay.HistogramEqualization:
                    return new HistogramEqualizationSolver();

                case AlgorithmTypeDisplay.Denoise:
                case AlgorithmTypeDisplay.ImageSmoothing:
                    return new DenoiseSmoothingSolver();

                case AlgorithmTypeDisplay.EdgeDetection:
                    return new EdgeDetectionSolver();

                case AlgorithmTypeDisplay.Morphology:
                    return new MorphologySolver();

                default:
                    throw new NotSupportedException(
                        $"Thuật toán này chưa hỗ trợ.");
            }
        }
    }
}
