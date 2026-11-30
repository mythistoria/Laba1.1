namespace Model;

/// <summary>
/// Доменный объект: студент. Хранится в списке модели.
/// </summary>
public class Student : IDomainObject
{
    /// <summary>
    /// Стабильный идентификатор, который назначает модель при добавлении.
    /// </summary>
    public int ID { get; set; }
    /// <summary>
    /// ФИО студента.
    /// </summary>
    public string Name { get; set; } = "";
    /// <summary>
    /// Специальность.
    /// </summary>
    public string Speciality { get; set; } = "";
    /// <summary>
    /// Учебная группа студента.
    /// </summary>
    public string Group { get; set; } = "";
}
