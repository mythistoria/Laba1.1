namespace Model;

/// <summary>Результат попытки добавления студента.</summary>
/// <param name="Success">Признак успешного добавления.</param>
/// <param name="Field">Имя поля, содержащего ошибку.</param>
/// <param name="Error">Сообщение для пользователя.</param>
public sealed record OperationResult(bool Success, string? Field = null, string? Error = null);
