using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Concurrency_Sim.Engine.Models;

public record TaskResult
{
    public int TaskId { get; set; }
    public bool  Succeeded { get; set; }
    public long DurationMs { get; set; } // long for future no-casting with stopWatch 
    public string? FailureReason { get; set; }

}
