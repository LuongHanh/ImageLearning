using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ImageLearning.UI.Models;

namespace ImageLearning.UI.SampleSolvers
{
    public interface ISampleSolver
    {
        SampleSolveResult Solve(int[,,] matrix, AlgorithmParameters parameters);
    }
}
