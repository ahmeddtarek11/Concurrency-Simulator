using System;

namespace Concurrency_Sim.Engine.Engine.Chaos;

public class LatencySampler
{
    // Box-Muller: convert two uniform randoms into one normal sample.
    public static double GetLatencySample(double mean , double standardDeviation )
    {
        if (standardDeviation == 0)
        {
            return Math.Max(0, mean);
        }

        // Avoid log(0) by shifting into (0, 1].
        double u1 = 1.0 - Random.Shared.NextDouble();
        double u2 = 1.0 - Random.Shared.NextDouble();

        double standardNormal = Math.Sqrt(-2.0 * Math.Log(u1)) * Math.Cos(2.0 * Math.PI * u2);
        double sample = mean + (standardDeviation * standardNormal);

        return Math.Max(0, sample);
    }
}
