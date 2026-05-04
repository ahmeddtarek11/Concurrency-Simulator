namespace Concurrency_Sim.Engine.Models;

public record ValidationResult
{
    public bool IsValid { get; init; }
    public IReadOnlyList<string> Errors { get; init; } = Array.Empty<string>();

    public static ValidationResult Valid() => new() { IsValid = true };
    public static ValidationResult Invalid(IReadOnlyList<string> errors) => new() { IsValid = false, Errors = errors };
}
