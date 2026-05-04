using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Concurrency_Sim.Engine.Engine.Chaos;
using Concurrency_Sim.Engine.Engine.Observation;
using Concurrency_Sim.Engine.Models;

namespace Concurrency_Sim.Engine.Engine;

public static class SimulatedTask
{

    public static async Task<TaskResult> RunAsync(int taskId , Scenario scenario,IProgress<RunEvent>? EventProgress ,CancellationToken ct = default)
    {
       var stopwatch =  Stopwatch.StartNew();
       EventProgress?.Report(new TaskStartedEvent{TaskId = taskId ,TimeStamp = DateTimeOffset.UtcNow});
       var latency = LatencySampler.GetLatencySample(scenario.LatencyMean,scenario.Latency_Standard_Deviation_Ms );


        using var Linkedcts =   CancellationTokenSource.CreateLinkedTokenSource(ct);

        if(scenario.TimeOutMs is not null)
            {
                Linkedcts.CancelAfter(scenario.TimeOutMs.Value);
                
            }

            var effectiveToken = Linkedcts.Token;

        try
        {
           
           
            // simulation of work is done here  //
             await Task.Delay((int)latency, effectiveToken);
            
            //////////////////////////////////////

            var rnd = Random.Shared.NextDouble();
            if(rnd < scenario.FailureProbability)
            {
               
                 throw new InvalidOperationException("simulated_failure");
            }
            
                        
            stopwatch.Stop();
            EventProgress?.Report(new TaskCompletedEvent{TaskId = taskId ,TimeStamp = DateTimeOffset.UtcNow , DurationMs = stopwatch.ElapsedMilliseconds });
            return new TaskResult
            {
                TaskId = taskId,
                Succeeded =true,
                DurationMs = stopwatch.ElapsedMilliseconds
            };
        }
        catch(OperationCanceledException)
        {
            stopwatch.Stop();
            bool wasTimeOut = !ct.IsCancellationRequested;
            if(!wasTimeOut)
            EventProgress?.Report(new TaskFailedEvent{TaskId = taskId ,TimeStamp = DateTimeOffset.UtcNow , Reason="Cancelled" });
            else EventProgress?.Report(new TaskFailedEvent{TaskId = taskId ,TimeStamp = DateTimeOffset.UtcNow , Reason="TimedOut" });

            return new TaskResult
            {
                TaskId = taskId,
                Succeeded =false,
                DurationMs = stopwatch.ElapsedMilliseconds,
                FailureReason = wasTimeOut ? "timeout" : "cancelled"
            };
            
        }

        catch(Exception ex)
        {
            stopwatch.Stop();
            EventProgress?.Report(new TaskFailedEvent{TaskId = taskId ,TimeStamp = DateTimeOffset.UtcNow , Reason="simulated_failure" });
            return new TaskResult
            {
                TaskId = taskId,
                Succeeded =false,
                DurationMs = stopwatch.ElapsedMilliseconds,
                FailureReason = $"simulated_failure: {ex.Message}"
            };
        }
      
    }




}
