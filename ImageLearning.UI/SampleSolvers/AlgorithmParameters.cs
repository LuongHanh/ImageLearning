using System.ComponentModel;

namespace ImageLearning.UI.SampleSolvers
{
    public class AlgorithmParameters
    {
        // ===== BASIC =====
        public int BrightnessValue { get; set; }
        public double ContrastValue { get; set; }
        public double GammaValue { get; set; }
        public int ThresholdValue { get; set; }
        public CategoryImageType CategoryImageType { get; set; }

        // ===== SMOOTHING =====
        public int Theta { get; set; }
        public DenoiseSmoothingType DenoiseSmoothingType { get; set; }

        // ===== EDGE =====
        public EdgeType EdgeType { get; set; }

        // ===== MORPHOLOGY =====
        public MorphologyType MorphologyType { get; set; }
        public StructElementShape StructShape { get; set; }
    }
    public enum CategoryImageType
    {
        Color = 0,
        Gray = 1
    }
    public enum DenoiseSmoothingType
    {
        Median = 1,
        Mean = 2
    }

    public enum EdgeType
    {
        Sobel = 1,
        Prewitt = 2,
        Laplace = 3
    }

    public enum MorphologyType
    {
        Dilate = 1,
        Erode = 2
    }

    public enum StructElementShape
    {
        Square = 1,
        Cross = 2
    }
}