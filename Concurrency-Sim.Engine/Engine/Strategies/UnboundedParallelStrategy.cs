using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Concurrency_Sim.Engine.Engine.Observation;
using Concurrency_Sim.Engine.Models;

namespace Concurrency_Sim.Engine.Engine.Strategies;

public class UnboundedParallelStrategy : IExecutionStrategy
{
    public async Task<RunResult> RunAsync(Scenario scenario,IProgress<RunEvent>? EventProgress ,CancellationToken ct = default)
    {
        var stopWatch = Stopwatch.StartNew();
        

        var tasks = Enumerable.Range(1,scenario.TaskCount)
        .Select(id=>RetryRunner.RunWithRetryAsync(id,scenario,EventProgress,ct)).ToList();
        
        var results = await Task.WhenAll(tasks);

        stopWatch.Stop();

        return RunResultAggregator.Aggregate(results, stopWatch.ElapsedMilliseconds);
    }
}
