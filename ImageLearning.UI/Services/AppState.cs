using ImageLearning.UI.Models;
using ImageLearning.UI.SampleSolvers;

namespace ImageLearning.UI.Services
{
    public class AppState
    {
        // ===============================
        // INPUT IMAGE
        // ===============================
        public string ImagePath { get; set; }

        // ===============================
        // ALGORITHM SELECTION
        // ===============================
        public AlgorithmTypeDisplay? SelectedAlgorithmDisplay { get; set; }
        public AlgorithmParameters CurrentParameters { get; set; }

        // ===============================
        // PARAMETERS (p0, p1, p2, p3)
        // ===============================
        public int P0 { get; set; }
        public int P1 { get; set; }
        public int P2 { get; set; }
        public int P3 { get; set; }

        // ===============================
        // ENGINE (native wrapper)
        // ===============================
        public EngineService Engine { get; } = new EngineService();

        // ===============================
        // RESET STATE
        // ===============================
        public void Clear()
        {
            Engine.Destroy();

            ImagePath = null;
            P1 = P2 = P3 = 0;
        }
    }
}