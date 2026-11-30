using Contracts;
using DataAccessLayer;
using Model;
using Ninject.Modules;

namespace AppStartup;

/// <summary>Регистрирует выбранный репозиторий студентов в Ninject.</summary>
internal sealed class SimpleConfigModule(StorageMode mode, DatabaseOptions options) : NinjectModule
{
    /// <summary>Связывает контракт репозитория с реализацией для текущего контейнера.</summary>
    public override void Load()
    {
        Bind<DatabaseOptions>().ToConstant(options);

        switch (mode)
        {
            case StorageMode.EfCore:
                Bind<IRepository<Student>>().To<EfStudentRepository>().InSingletonScope();
                break;
            case StorageMode.Dapper:
                Bind<IRepository<Student>>().To<DapperStudentRepository>().InSingletonScope();
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(mode), mode, "Неизвестный режим хранения.");
        }
    }
}
