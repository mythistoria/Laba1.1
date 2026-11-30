using Model;

namespace Presenter;

/// <summary>Связывает модель и представление через события.</summary>
public sealed class StudentPresenter : IDisposable
{
    private readonly IStudentModel model;
    private readonly IStudentView view;

    /// <summary>Создаёт модель и представление, связывает их и запускает окно.</summary>
    /// <param name="createView">Фабрика окна, предоставленная точкой входа приложения.</param>
    public static void Run(Func<IStudentView> createView)
    {
        ArgumentNullException.ThrowIfNull(createView);
        var model = new StudentModel();
        using var view = createView();
        using var presenter = new StudentPresenter(model, view);
        view.Run();
    }

    /// <summary>Подписывается на события модели и представления и показывает начальный список.</summary>
    /// <param name="model">Модель списка студентов.</param>
    /// <param name="view">Представление списка.</param>
    public StudentPresenter(IStudentModel model, IStudentView view)
    {
        this.model = model ?? throw new ArgumentNullException(nameof(model));
        this.view = view ?? throw new ArgumentNullException(nameof(view));

        RefreshStudents();
        view.AddRequested += OnAddRequested;
        view.DeleteRequested += OnDeleteRequested;
        model.StudentsChanged += OnStudentsChanged;
    }

    /// <summary>Удаляет подписки на события модели и представления.</summary>
    public void Dispose()
    {
        view.AddRequested -= OnAddRequested;
        view.DeleteRequested -= OnDeleteRequested;
        model.StudentsChanged -= OnStudentsChanged;
    }

    private void OnAddRequested(object? sender, EventArgs args)
    {
        var result = model.AddStudent(view.StudentName, view.Speciality, view.Group);
        if (!result.Success)
        {
            view.ShowError(result.Error ?? "Не удалось добавить студента.");
            return;
        }

        view.ClearError();
        view.ClearInput();
    }

    private void OnDeleteRequested(object? sender, EventArgs args)
    {
        if (view.SelectedStudentId is not int id)
        {
            view.ShowError("Выберите студента в таблице.");
            return;
        }

        if (model.DeleteStudent(id))
            view.ClearError();
        else
            view.ShowError("Студент уже отсутствует в списке.");
    }

    private void OnStudentsChanged(object? sender, EventArgs args) => RefreshStudents();

    private void RefreshStudents() => view.ShowStudents(model.GetStudents()
        .Select(student => new StudentRow(student.ID, student.Name, student.Speciality, student.Group))
        .ToArray());
}
