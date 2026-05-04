using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Concurrency_Sim.Engine.Engine.Observation;
using Concurrency_Sim.Engine.Models;

namespace Concurrency_Sim.Engine.Engine;

public class RetryRunner
{
    public async static Task<TaskResult> RunWithRetryAsync(int taskId, Scenario scenario , IProgress<RunEvent>? Progress , CancellationToken ct = default)
    {

        if(scenario.RetryPolicy is null)
        {
             return await SimulatedTask.RunAsync(taskId , scenario , Progress , ct);
              
        }

        var policy = scenario.RetryPolicy;
        TaskResult res = default!; 

        for(int i=0; i<policy.MaxAttemmpts; i++)
        {
            res= await SimulatedTask.RunAsync(taskId ,scenario,Progress ,ct);
            if(res.Succeeded) return res;
            if(ct.IsCancellationRequested) return res;


            bool isLastAttempt = i == policy.MaxAttemmpts -1 ;
            if(isLastAttempt) break;


            var backoff = policy.BaseDelayMs * Math.Pow(policy.BackoffMultiplier ,i );
            var jitter = backoff * policy.JitterFraction * Random.Shared.NextDouble();
            var delay = (int) (backoff+jitter);

            Progress?.Report(new TaskRetryScheduledEvent {TaskId =taskId ,TimeStamp =   DateTimeOffset.UtcNow});
            await Task.Delay(delay ,ct );
        }


        return res;
















        // for(int i = 0; i < scenario.RetryPolicy.MaxAttemmpts; i++)
        // {
        //      TaskResult res = await SimulatedTask.RunAsync(taskId , scenario , Progress , ct);
        //     if (res.Succeeded)
        //     {
        //         return res;
        //     }
        //     if (ct.IsCancellationRequested)
        //     {
        //         return res;
        //     }
        //     var random_jitter = 1.0 - Random.Shared.NextDouble();
        //     var multiplier = scenario.RetryPolicy.BackoffMultiplier;
        //     var baseD =  scenario.RetryPolicy.BaseDelayMs;
        //     var backoff = baseD * Math.Pow(multiplier, i) + random_jitter;
        //     Progress?.Report(new TaskRetryScheduledEvent{TaskId = taskId , TimeStamp = DateTime.Now});

        //     await Task.Delay((int)backoff ,ct );
            
        // }
        
    }
}
