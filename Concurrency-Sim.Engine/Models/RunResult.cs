using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Concurrency_Sim.Engine.Models;

public record  RunResult
{
    public long TotalDurationMs { get; set; }
    public int  SuccessCount  { get; set; }
    public int FailedCount { get; set; }
    public double AvgLatencyMs { get; set; }
    public double LatencyP50Ms { get; set; }
    public double LatencyP95Ms { get; set; }
    public double LatencyP99Ms { get; set; }
    public IReadOnlyList<TaskResult> Tasks { get; set; } = new List<TaskResult>();





}
