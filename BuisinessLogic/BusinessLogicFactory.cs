using System.Diagnostics;
using DataAccessLayer;

namespace BL;

public static class BusinessLogicFactory
{
    /// <summary>Интерфейсы выбирают режим через BL, не обращаясь к DAL.</summary>
    public static BusinessLogic Create(StorageMode mode)
    {
        if (!Enum.IsDefined(mode)) throw new ArgumentOutOfRangeException(nameof(mode));
        try
        {
            if (!OperatingSystem.IsWindows())
                throw new DataAccessException("SQL Server LocalDB доступен только на Windows. Запустите приложение на Windows с установленным LocalDB.");
            var options = DbSettings.Load();
            DbInitializer.Init(options);
            IRepository<Model.Student> repository = mode == StorageMode.Dapper
                ? new DapperStudentRepository(options)
                : new EfStudentRepository(options);
            return new BusinessLogic(repository);
        }
        catch (DataAccessException ex)
        {
            Trace.TraceError(ex.ToString());
            throw new StorageUnavailableException("Не удалось подключиться к базе. " + ex.Message, ex);
        }
    }
}
