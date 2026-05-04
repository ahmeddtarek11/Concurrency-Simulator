using Concurrency_Sim.Engine.Models;

namespace Concurrency_Sim.Engine.Engine;

public static class RunResultAggregator
{
    public static RunResult Aggregate(IReadOnlyList<TaskResult> tasks, long totalDurationMs)
    {
        var successCount = tasks.Count(t => t.Succeeded);
        var failedCount = tasks.Count - successCount;
        var avgLatency = tasks.Count == 0 ? 0 : tasks.Average(t => t.DurationMs);

        var sortedSuccessDurations = tasks
            .Where(t => t.Succeeded)
            .Select(t => (double)t.DurationMs)
            .OrderBy(d => d)
            .ToList();

        double p50 = 0, p95 = 0, p99 = 0;
        if (sortedSuccessDurations.Count > 0)
        {
            int n = sortedSuccessDurations.Count;
            p50 = sortedSuccessDurations[(int)(n * 0.50)];
            p95 = sortedSuccessDurations[Math.Min((int)(n * 0.95), n - 1)];
            p99 = sortedSuccessDurations[Math.Min((int)(n * 0.99), n - 1)];
        }

        return new RunResult
        {
            TotalDurationMs = totalDurationMs,
            SuccessCount = successCount,
            FailedCount = failedCount,
            AvgLatencyMs = avgLatency,
            LatencyP50Ms = p50,
            LatencyP95Ms = p95,
            LatencyP99Ms = p99,
            Tasks = tasks
        };
    }
}
