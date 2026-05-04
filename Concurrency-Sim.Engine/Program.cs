
using Concurrency_Sim.Engine.Engine.Chaos;
using Concurrency_Sim.Engine.Models;
using Concurrency_Sim.Engine.Engine.Strategies;
using Concurrency_Sim.Engine.Engine;
using Concurrency_Sim.Engine.Engine.Observation;


var retryP = new RetryPolicy
{
    MaxAttemmpts = 5,
    BaseDelayMs = 100,
    BackoffMultiplier = 2,
    JitterFraction = 0.5
};

var Scenario = new Scenario
{
    TaskCount =100,
    LatencyMean =200,
    Latency_Standard_Deviation_Ms =50,
    FailureProbability =0.5,
    MaxConcurrency =2,
    TimeOutMs =800,
    RetryPolicy = retryP,
    
    
    
    
};
var prog = new Progress<RunEvent>(evt => Console.WriteLine(evt));

using var cts = new CancellationTokenSource();
// cts.CancelAfter(3000);

var validation = Scenario.Validate();
if (!validation.IsValid)
{
    Console.WriteLine("Scenario is invalid:");
    foreach (var err in validation.Errors)
        Console.WriteLine($"  - {err}");
    return;
}

var res = await  StrategyFactory.Create(ExecutionStrategies.Sequential).RunAsync(Scenario,prog, cts.Token);
var res_unb = await  StrategyFactory.Create(ExecutionStrategies.UnboundedParallel).RunAsync(Scenario,prog);
var bounded = await  StrategyFactory.Create(ExecutionStrategies.Bounded).RunAsync(Scenario,prog );




Console.WriteLine($"Sequential = {res} ");
Console.WriteLine($"unbounded = {res_unb} ");
Console.WriteLine($"Bounded = {bounded} ");



