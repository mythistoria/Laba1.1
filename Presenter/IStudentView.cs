namespace Presenter;

/// <summary>Описывает события ввода и операции отображения списка студентов.</summary>
public interface IStudentView : IDisposable
{
    /// <summary>Возникает, когда пользователь запрашивает добавление студента.</summary>
    event EventHandler? AddRequested;

    /// <summary>Возникает, когда пользователь запрашивает удаление выбранного студента.</summary>
    event EventHandler? DeleteRequested;

    /// <summary>Возвращает текст поля ФИО.</summary>
    string StudentName { get; }

    /// <summary>Возвращает текст поля специальности.</summary>
    string Speciality { get; }

    /// <summary>Возвращает текст поля группы.</summary>
    string Group { get; }

    /// <summary>Возвращает ID выбранного студента или null, если строки не выбраны.</summary>
    int? SelectedStudentId { get; }

    /// <summary>Отображает переданный список студентов.</summary>
    void ShowStudents(IReadOnlyList<StudentRow> students);

    /// <summary>Отображает сообщение об ошибке.</summary>
    void ShowError(string message);

    /// <summary>Очищает текущее сообщение об ошибке.</summary>
    void ClearError();

    /// <summary>Очищает поля после успешного добавления.</summary>
    void ClearInput();

    /// <summary>Запускает окно и возвращает управление после его закрытия.</summary>
    void Run();
}
