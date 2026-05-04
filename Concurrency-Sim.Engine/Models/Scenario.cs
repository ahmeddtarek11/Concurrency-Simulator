using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Concurrency_Sim.Engine.Engine.Strategies;

namespace Concurrency_Sim.Engine.Models;

public record Scenario
{
    public int TaskCount { get; set; }
    public double LatencyMean { get; set; }
    public double Latency_Standard_Deviation_Ms { get; set; }
    public double FailureProbability { get; set; }
    public ExecutionStrategies Strategy { get; set; }
    public int? MaxConcurrency { get; set; }
    public int? TimeOutMs { get; set; }
    public RetryPolicy? RetryPolicy { get; set; }

    public ValidationResult Validate()
    {
        var errors = new List<string>();

        if (TaskCount <= 0)
            errors.Add($"TaskCount must be greater than 0 (was {TaskCount}).");

        if (LatencyMean < 0)
            errors.Add($"LatencyMean must be non-negative (was {LatencyMean}).");

        if (Latency_Standard_Deviation_Ms < 0)
            errors.Add($"Latency_Standard_Deviation_Ms must be non-negative (was {Latency_Standard_Deviation_Ms}).");

        if (FailureProbability < 0 || FailureProbability > 1)
            errors.Add($"FailureProbability must be between 0 and 1 (was {FailureProbability}).");

        if (Strategy == ExecutionStrategies.Bounded && MaxConcurrency is null)
            errors.Add("MaxConcurrency is required when Strategy is Bounded.");

        if (MaxConcurrency is not null && MaxConcurrency <= 0)
            errors.Add($"MaxConcurrency must be greater than 0 when set (was {MaxConcurrency}).");

        if (TimeOutMs is not null && TimeOutMs <= 0)
            errors.Add($"TimeOutMs must be greater than 0 when set (was {TimeOutMs}).");

        if (RetryPolicy is not null)
        {
            if (RetryPolicy.MaxAttemmpts < 1)
                errors.Add($"RetryPolicy.MaxAttemmpts must be at least 1 (was {RetryPolicy.MaxAttemmpts}).");
            if (RetryPolicy.BaseDelayMs < 0)
                errors.Add($"RetryPolicy.BaseDelayMs must be non-negative (was {RetryPolicy.BaseDelayMs}).");
            if (RetryPolicy.JitterFraction < 0 || RetryPolicy.JitterFraction > 1)
                errors.Add($"RetryPolicy.JitterFraction must be between 0 and 1 (was {RetryPolicy.JitterFraction}).");
        }

        return errors.Count == 0
            ? ValidationResult.Valid()
            : ValidationResult.Invalid(errors);
    }
}

