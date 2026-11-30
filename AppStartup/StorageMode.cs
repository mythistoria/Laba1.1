namespace AppStartup;

/// <summary>Определяет реализацию хранилища студентов.</summary>
public enum StorageMode
{
    /// <summary>Хранение через Entity Framework Core.</summary>
    EfCore,

    /// <summary>Хранение через Dapper.</summary>
    Dapper
}
