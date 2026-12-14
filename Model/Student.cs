namespace Model;

/// <summary>Запись о студенте с ФИО, специальностью и учебной группой.</summary>
public class Student
{
    /// <summary>Идентификатор записи. До добавления в модель равен нулю.</summary>
    public int ID { get; set; }

    /// <summary>Полное имя студента.</summary>
    public string Name { get; set; } = "";

    /// <summary>Название специальности.</summary>
    public string Speciality { get; set; } = "";

    /// <summary>Название учебной группы.</summary>
    public string Group { get; set; } = "";
}
