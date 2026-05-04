using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Concurrency_Sim.Engine.Models;

public record RetryPolicy
{


    public int MaxAttemmpts { get; set; }
    public int BaseDelayMs { get; set; }
    public int BackoffMultiplier { get; set; }
    public double JitterFraction { get; set; }
}
