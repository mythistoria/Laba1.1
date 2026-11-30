using Model;

namespace Contracts;

/// <summary>Задаёт операции хранения для доменных объектов независимо от способа доступа к данным.</summary>
/// <typeparam name="T">Доменный тип, реализующий <see cref="IDomainObject"/>.</typeparam>
public interface IRepository<T> where T : class, IDomainObject
{
    /// <summary>
    /// Добавляет запись в хранилище.
    /// </summary>
    /// <param name="item">Добавляемый объект.</param>
    /// <returns>Идентификатор (Id), выданный базой данных.</returns>
    int Add(T item);
    /// <summary>
    /// Читает все записи, отсортированные по Id.
    /// </summary>
    /// <returns>Список всех объектов.</returns>
    List<T> GetAll();
    /// <summary>
    /// Ищет запись по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    /// <returns>Найденный объект или null, если записи нет.</returns>
    T? GetById(int id);
    /// <summary>
    /// Удаляет запись по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор удаляемой записи.</param>
    /// <returns>Признак удаления записи.</returns>
    bool Delete(int id);

    /// <summary>Сохраняет изменения существующего объекта.</summary>
    /// <param name="item">Объект с идентификатором существующей записи.</param>
    /// <exception cref="KeyNotFoundException">Запись с таким идентификатором отсутствует.</exception>
    void Save(T item);
}
