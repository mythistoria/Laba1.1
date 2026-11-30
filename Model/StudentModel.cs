namespace Model;

/// <summary>Управляет списком студентов в памяти и применяет правила ввода.</summary>
public sealed class StudentModel : IStudentModel
{
    private readonly List<Student> students = [];
    private int nextId = 1;

    /// <inheritdoc />
    public event EventHandler? StudentsChanged;

    /// <inheritdoc />
    public IReadOnlyList<Student> GetStudents() => students.Select(student => new Student
    {
        ID = student.ID,
        Name = student.Name,
        Speciality = student.Speciality,
        Group = student.Group
    }).ToArray();

    /// <inheritdoc />
    public OperationResult AddStudent(string? name, string? speciality, string? group)
    {
        name = name?.Trim() ?? string.Empty;
        speciality = speciality?.Trim() ?? string.Empty;
        group = group?.Trim() ?? string.Empty;

        var error = StudentRules.Validate(name, speciality, group);
        if (error is not null)
            return error;

        students.Add(new Student { ID = nextId++, Name = name, Speciality = speciality, Group = group });
        StudentsChanged?.Invoke(this, EventArgs.Empty);
        return new OperationResult(true);
    }

    /// <inheritdoc />
    public bool DeleteStudent(int id)
    {
        if (students.RemoveAll(student => student.ID == id) == 0)
            return false;

        StudentsChanged?.Invoke(this, EventArgs.Empty);
        return true;
    }
}
