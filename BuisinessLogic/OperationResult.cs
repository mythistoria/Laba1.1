namespace BL;

/// <summary>Результат проверки ввода; сбой хранения передаётся исключением BL.</summary>
public sealed record OperationResult(bool Success, string? Field = null, string? Error = null);
