# Concurrency Simulator

A small .NET project for learning the concurrency primitives in depth: `async`/`await`, `Task.WhenAll`, `SemaphoreSlim`, `CancellationToken`, linked CTSes, `IProgress<T>`, and (later) channels.

It's not a library. It's a learning playground — every file is small enough to read end to end, and every behavior is something you can observe by changing one value and running it again.

---

## What it does

The engine runs a **Scenario** — a description of a workload — under different **execution strategies** and reports what happened.

```csharp
var scenario = new Scenario {
    TaskCount          = 100,
    LatencyMean        = 200,    // ms per task
    FailureProbability = 0.10,
    TimeOutMs          = 500,    // per-task deadline
    MaxConcurrency     = 10,     // for bounded strategy
    RetryPolicy        = new RetryPolicy { MaxAttempts = 3, BaseDelayMs = 100, BackoffMultiplier = 2, JitterFraction = 0.5 }
};

var result = await StrategyFactory
    .Create(ExecutionStrategies.Bounded)
    .RunAsync(scenario, progress, cancellationToken);
```

 on the scenario:

- **Workload:** TaskCount, LatencyMean, LatencyStdDev (normally distributed via Box-Muller)
- **Chaos:** FailureProbability, TimeOutMs
- **Resilience:** RetryPolicy with exponential backoff + jitter
- **Strategy:** Sequential / UnboundedParallel / Bounded(N)

You get back a `RunResult` with total time, success/fail counts, p50/p95/p99 latencies, and the per-task event stream.


## Layout

```
Models/                 pure data — Scenario, TaskResult, RunResult, RetryPolicy
Engine/Chaos/           randomness primitives (Box-Muller for normal latency)
Engine/Observation/     RunEvent hierarchy, dispatched via IProgress<T>
Engine/Strategies/      strategies behind a single IExecutionStrategy interface
Engine/                 glue — SimulatedTask, RetryRunner, aggregation, factory
```

The engine has no idea who's calling it. It builds events and returns results; the host (currently a console app, later an ASP.NET Core + SignalR layer) decides what to do with them.

---

## Run it

```bash
dotnet run --project Concurrency-Sim.Engine
```

Then change a value in `Program.cs` and run again. That's the whole loop.

---

## Status

Engine is semi-complete: three execution strategies, cancellation, per-task timeouts, retries with backoff, percentile reporting, scenario validation. A web layer (ASP.NET Core + SignalR) and a Channels-based strategy are next.
