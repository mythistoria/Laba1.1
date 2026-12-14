namespace Model;

/// <summary>Передаёт подписчику актуальный снимок списка.</summary>
/// <param name="newData">Строки списка со значениями колонок в каждой строке.</param>
public delegate void DataChangedDelegate(IEnumerable<IEnumerable<object>> newData);

/// <summary>Управляет списком доменных объектов и уведомляет об изменениях.</summary>
/// <typeparam name="T">Ссылочный тип объектов в списке.</typeparam>
public interface IModel<T> where T : class
{
    /// <summary>Возникает после успешного изменения списка.</summary>
    event DataChangedDelegate? DataChanged;

    /// <summary>Удаляет объект на указанной позиции.</summary>
    /// <param name="index">Позиция объекта в текущем списке, начиная с нуля.</param>
    void Delete(int index);

    /// <summary>Добавляет объект в список.</summary>
    /// <param name="item">Добавляемый объект.</param>
    void Insert(T item);
}
