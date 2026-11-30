namespace Contracts;

/// <summary>Ожидаемая ошибка хранения с сообщением для пользователя и исходной причиной.</summary>
public sealed class DataAccessException : Exception
{
    /// <summary>Создаёт ошибку хранения с сообщением и исходной причиной.</summary>
    /// <param name="message">Описание ошибки хранения.</param>
    /// <param name="innerException">Исходное исключение, если оно известно.</param>
    public DataAccessException(string message, Exception? innerException = null)
        : base(message, innerException) { }
}
