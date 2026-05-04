using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Concurrency_Sim.Engine.Engine.Observation;

public record RunEvent
{
    public int TaskId { get; set; }
    public DateTimeOffset TimeStamp { get; set; }
    
}

public record TaskStartedEvent : RunEvent
{
    
}

public record TaskCompletedEvent : RunEvent
{
    public long DurationMs { get; set; }
}
public record TaskFailedEvent : RunEvent
{
    public string Reason  { get; set; } = string.Empty;
}

public record TaskRetryScheduledEvent : RunEvent
{
    public int DurationMs { get; set; }
}

public record TaskTimedOutEvent : RunEvent
{
    public int DurationMs { get; set; }
}