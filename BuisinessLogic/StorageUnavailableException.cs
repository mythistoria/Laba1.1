namespace BL;

/// <summary>Ошибка хранения, которую могут обработать интерфейсы без зависимости от DAL.</summary>
public sealed class StorageUnavailableException : Exception
{
    public StorageUnavailableException(string message, Exception innerException)
        : base(message, innerException) { }
}
