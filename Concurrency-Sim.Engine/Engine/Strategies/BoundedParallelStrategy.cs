using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Concurrency_Sim.Engine.Engine.Observation;
using Concurrency_Sim.Engine.Models;
using Concurrency_Sim.Engine.Engine;


namespace Concurrency_Sim.Engine.Engine.Strategies;

public class BoundedParallelStrategy : IExecutionStrategy
{
    public async Task<RunResult> RunAsync(Scenario scenario,IProgress<RunEvent>? EventProgress ,CancellationToken ct = default)
    {
        
        if(scenario.MaxConcurrency is null)
        {
            throw new  NullReferenceException("Max Concurrney in Bounded Parallel strategy is Required");
        }
        int maxCon = (int)scenario.MaxConcurrency!;
       var stopWatch = Stopwatch.StartNew();
       
       using var semaphore = new SemaphoreSlim(maxCon);
       var tasks = Enumerable.Range(1, scenario.TaskCount)
                    .Select(async id=>
                    {
                        await semaphore.WaitAsync(ct);
                        try
                        {
                            return await RetryRunner.RunWithRetryAsync(id,scenario,EventProgress,ct);
                        }

                        finally
                        {
                            semaphore.Release();
                        }

                    }) .ToList();

      
        var results = await Task.WhenAll(tasks);
        stopWatch.Stop();

        return RunResultAggregator.Aggregate(results, stopWatch.ElapsedMilliseconds);
    }
}
