namespace Model;

/// <summary>Описывает операции над списком студентов и уведомляет о его изменениях.</summary>
public interface IStudentModel
{
    /// <summary>Возникает после успешного добавления или удаления студента.</summary>
    event EventHandler? StudentsChanged;

    /// <summary>Возвращает снимок текущего списка студентов.</summary>
    IReadOnlyList<Student> GetStudents();

    /// <summary>Проверяет данные и добавляет студента при успешной проверке.</summary>
    OperationResult AddStudent(string? name, string? speciality, string? group);

    /// <summary>Удаляет студента по ID и сообщает результат операции.</summary>
    bool DeleteStudent(int id);
}
