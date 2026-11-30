using Presenter;

namespace WinFormsApp1;

/// <summary>Показывает поля ввода и список студентов в одном окне.</summary>
public partial class Form1 : Form, IStudentView
{
    /// <summary>Создаёт элементы окна и направляет пользовательские действия в события View.</summary>
    public Form1()
    {
        InitializeComponent();
        addButton.Click += (_, _) => AddRequested?.Invoke(this, EventArgs.Empty);
        deleteButton.Click += (_, _) => DeleteRequested?.Invoke(this, EventArgs.Empty);
        studentsGrid.SelectionChanged += (_, _) => deleteButton.Enabled = SelectedStudentId.HasValue;
    }

    /// <inheritdoc />
    public event EventHandler? AddRequested;

    /// <inheritdoc />
    public event EventHandler? DeleteRequested;

    /// <inheritdoc />
    public string StudentName => nameInput.Text;

    /// <inheritdoc />
    public string Speciality => specialityInput.Text;

    /// <inheritdoc />
    public string Group => groupInput.Text;

    /// <inheritdoc />
    public int? SelectedStudentId => studentsGrid.SelectedRows.Count == 1 &&
                                     studentsGrid.SelectedRows[0].Tag is int id ? id : null;

    /// <inheritdoc />
    public void ShowStudents(IReadOnlyList<StudentRow> students)
    {
        studentsGrid.Rows.Clear();
        foreach (var student in students)
        {
            int rowIndex = studentsGrid.Rows.Add(student.ID, student.Name, student.Speciality, student.Group);
            studentsGrid.Rows[rowIndex].Tag = student.ID;
        }

        studentsGrid.ClearSelection();
        deleteButton.Enabled = false;
    }

    /// <inheritdoc />
    public void ShowError(string message) => statusLabel.Text = message;

    /// <inheritdoc />
    public void ClearError() => statusLabel.Text = string.Empty;

    /// <inheritdoc />
    public void ClearInput()
    {
        nameInput.Clear();
        specialityInput.Clear();
        groupInput.Clear();
        nameInput.Focus();
    }

    /// <inheritdoc />
    public void Run() => Application.Run(this);
}
