using System.ComponentModel.DataAnnotations;
using Model;
using View;

namespace Presenter;

/// <summary>Связывает события формы и модели и преобразует ввод в данные студента.</summary>
internal sealed class StudentPresenter
{
    private readonly IModel<Student> _model;
    private readonly IView _view;

    /// <summary>Настраивает подписки на события добавления, удаления и обновления списка.</summary>
    /// <param name="view">Представление, которое принимает ввод и отображает данные.</param>
    /// <param name="model">Модель, которая хранит студентов и проверяет данные.</param>
    public StudentPresenter(IView view, IModel<Student> model)
    {
        _model = model;
        _view = view;
        model.DataChanged += view.RedrawForm;
        view.AddDataEvent += OnAddData;
        view.DeleteDataEvent += model.Delete;
    }

    /// <summary>Проверяет формат входных данных и передаёт нового студента модели.</summary>
    /// <param name="data">Три строки в порядке ФИО, специальность, группа.</param>
    private void OnAddData(IEnumerable<object> data)
    {
        var fields = new List<object>(data);
        if (fields.Count != 3 ||
            fields[0] is not string name ||
            fields[1] is not string speciality ||
            fields[2] is not string group)
        {
            _view.ShowError("Ожидаются три текстовых поля: ФИО, специальность и группа.");
            return;
        }

        var student = new Student { Name = name, Speciality = speciality, Group = group };
        try
        {
            _model.Insert(student);
        }
        catch (ValidationException error)
        {
            _view.ShowError(error.Message);
        }
    }
}
