namespace DataAccessLayer;

/// <summary>Ожидаемая ошибка хранения с сообщением для пользователя и исходной причиной.</summary>
public sealed class DataAccessException : Exception
{
    public DataAccessException(string message, Exception? innerException = null)
        : base(message, innerException) { }
}
