using DataAccessLayer;
using Model;
using Ninject.Modules;

namespace BL;

/// <summary>Настраивает создание бизнес-логики и реализацию репозитория студентов.</summary>
public sealed class SimpleConfigModule : NinjectModule
{
    private readonly StorageMode storageMode;

    /// <summary>Создаёт модуль с выбранной реализацией доступа к данным.</summary>
    /// <param name="storageMode">Реализация EF Core или Dapper.</param>
    public SimpleConfigModule(StorageMode storageMode = StorageMode.EfCore)
    {
        this.storageMode = storageMode;
    }

    /// <summary>Регистрирует репозиторий студентов как singleton в текущем контейнере.</summary>
    public override void Load()
    {
        switch (storageMode)
        {
            case StorageMode.EfCore:
                Bind<IRepository<Student>>().To<EntityRepository>().InSingletonScope();
                break;
            case StorageMode.Dapper:
                Bind<IRepository<Student>>().To<DapperRepository>().InSingletonScope();
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(storageMode), storageMode, "Неизвестный режим хранения.");
        }

        DbInitializer.Init();
    }
}
