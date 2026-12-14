using System.ComponentModel.DataAnnotations;

namespace Model;

/// <summary>Хранит студентов в памяти и проверяет данные при добавлении.</summary>
public sealed class StudentModel : IModel<Student>
{
    private readonly List<Student> _students = [];
    private int _nextId = 1;

    /// <inheritdoc />
    public event DataChangedDelegate? DataChanged;

    /// <summary>Проверяет поля и сохраняет нормализованную копию студента с новым ID.</summary>
    /// <param name="item">Данные нового студента с ID, равным нулю.</param>
    /// <exception cref="ArgumentNullException"><paramref name="item"/> равен <see langword="null"/>.</exception>
    /// <exception cref="ValidationException">Данные студента нарушают правила добавления.</exception>
    public void Insert(Student item)
    {
        ArgumentNullException.ThrowIfNull(item);
        if (item.ID != 0)
            throw new ValidationException("Новый студент должен иметь ID = 0. ID присваивает модель.");

        _students.Add(new Student
        {
            ID = _nextId,
            Name = NormalizeField(item.Name, "ФИО", 200),
            Speciality = NormalizeField(item.Speciality, "Специальность", 200),
            Group = NormalizeField(item.Group, "Группа", 50)
        });
        _nextId++;
        InvokeDataChanged();
    }

    /// <summary>Удаляет студента по позиции. Индекс вне диапазона оставляет список без изменений.</summary>
    /// <param name="index">Позиция студента в текущем списке, начиная с нуля.</param>
    public void Delete(int index)
    {
        if (index < 0 || index >= _students.Count)
            return;

        _students.RemoveAt(index);
        InvokeDataChanged();
    }

    /// <summary>Удаляет пробелы по краям и проверяет заполненность и длину поля.</summary>
    private static string NormalizeField(string? value, string label, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ValidationException($"Заполните поле «{label}».");

        string normalized = value.Trim();
        if (normalized.Length > maxLength)
            throw new ValidationException($"Поле «{label}» допускает не более {maxLength} символов.");

        return normalized;
    }

    /// <summary>Публикует снимок списка в порядке колонок ID, ФИО, специальность, группа.</summary>
    private void InvokeDataChanged()
    {
        var data = new List<List<object>>();
        foreach (Student student in _students)
        {
            data.Add(new List<object> { student.ID, student.Name, student.Speciality, student.Group });
        }

        DataChanged?.Invoke(data);
    }
}
