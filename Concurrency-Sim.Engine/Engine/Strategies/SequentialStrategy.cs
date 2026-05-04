using System.Diagnostics;
using Concurrency_Sim.Engine.Engine;
using Concurrency_Sim.Engine.Engine.Observation;
using Concurrency_Sim.Engine.Engine.Strategies;
using Concurrency_Sim.Engine.Models;

namespace Concurrency_Sim.Engine.Stratgies;

public class SequentialStrategy : IExecutionStrategy
{

    public  async Task<RunResult> RunAsync(Scenario scenario ,IProgress<RunEvent>? EventProgress ,CancellationToken ct = default)
    {
        var stopWatch = Stopwatch.StartNew();
        var taskResultsList =  new List<TaskResult>();

       for (int i = 1; i <= scenario.TaskCount; i++)
        {
            if (ct.IsCancellationRequested) break;
            var res = await RetryRunner.RunWithRetryAsync(i , scenario ,EventProgress ,ct);
            taskResultsList.Add(res);

        }
        stopWatch.Stop();

        return RunResultAggregator.Aggregate(taskResultsList, stopWatch.ElapsedMilliseconds);
    }
    


}
