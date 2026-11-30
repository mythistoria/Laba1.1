using System.Diagnostics;
using BL;
using Contracts;
using DataAccessLayer;
using Ninject;

namespace AppStartup;

/// <summary>Подготавливает базу данных и собирает зависимости приложения.</summary>
public static class ApplicationStartup
{
    private static readonly object DatabaseLock = new();
    private static DatabaseOptions? preparedDatabase;

    /// <summary>
    /// Подготавливает базу при первом успешном запуске в процессе и создаёт контейнер Ninject.
    /// Вызывающий код освобождает контейнер после работы.
    /// </summary>
    /// <param name="mode">Реализация доступа к данным.</param>
    /// <returns>Контейнер с зарегистрированным репозиторием студентов.</returns>
    /// <exception cref="StorageUnavailableException">Базу данных не удалось подготовить.</exception>
    public static IKernel CreateKernel(StorageMode mode)
    {
        if (!Enum.IsDefined(mode))
            throw new ArgumentOutOfRangeException(nameof(mode), mode, "Неизвестный режим хранения.");

        try
        {
            return new StandardKernel(new SimpleConfigModule(mode, PrepareDatabase()));
        }
        catch (DataAccessException ex)
        {
            Trace.TraceError(ex.ToString());
            throw new StorageUnavailableException("Не удалось подключиться к базе. " + ex.Message, ex);
        }
    }

    private static DatabaseOptions PrepareDatabase()
    {
        lock (DatabaseLock)
        {
            if (preparedDatabase is not null)
                return preparedDatabase;

            if (!OperatingSystem.IsWindows())
                throw new DataAccessException("SQL Server LocalDB доступен только на Windows. Запустите приложение на Windows с установленным LocalDB.");

            var options = DbSettings.Load();
            DbInitializer.Init(options);
            preparedDatabase = options;
            return options;
        }
    }
}
