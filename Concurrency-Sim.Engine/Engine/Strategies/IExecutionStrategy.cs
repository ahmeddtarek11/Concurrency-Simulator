using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Concurrency_Sim.Engine.Engine.Observation;
using Concurrency_Sim.Engine.Models;

namespace Concurrency_Sim.Engine.Engine.Strategies;

public interface IExecutionStrategy
{

      Task<RunResult> RunAsync(Scenario scenario ,IProgress<RunEvent>? EventProgress , CancellationToken ct =default );
    
}
