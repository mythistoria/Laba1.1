namespace Model;

/// <summary>Определяет идентификатор доменного объекта.</summary>
public interface IDomainObject
{
    /// <summary>Получает или задаёт идентификатор объекта.</summary>
    int ID { get; set; }
}
