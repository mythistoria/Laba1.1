namespace View;

/// <summary>Форма ввода данных и отображения списка студентов.</summary>
public partial class StudentView : Form, IView
{
    /// <summary>Создаёт форму и настраивает её элементы управления.</summary>
    public StudentView()
    {
        InitializeComponent();
    }

    /// <inheritdoc />
    public event AddDataDelegate? AddDataEvent;

    /// <inheritdoc />
    public event DeleteDataDelegate? DeleteDataEvent;

    /// <inheritdoc />
    public void RedrawForm(IEnumerable<IEnumerable<object>> data)
    {
        studentsListView.BeginUpdate();
        try
        {
            studentsListView.Items.Clear();
            foreach (IEnumerable<object> item in data)
            {
                var row = new List<object>(item);
                var listItem = new ListViewItem(((int)row[0]).ToString());
                for (int i = 1; i < row.Count; i++)
                {
                    listItem.SubItems.Add((string)row[i]);
                }

                studentsListView.Items.Add(listItem);
            }
        }
        finally
        {
            studentsListView.EndUpdate();
        }
    }

    /// <inheritdoc />
    public void ShowError(string message)
    {
        errorLabel.Text = message;
    }

    /// <summary>Собирает значения полей и передаёт их подписчикам.</summary>
    private void AddStudent_Click(object? sender, EventArgs e)
    {
        errorLabel.Text = "";
        var data = new List<object> { nameTextBox.Text, specialityTextBox.Text, groupTextBox.Text };
        AddDataEvent?.Invoke(data);
    }

    /// <summary>Передаёт индекс строки, если пользователь выбрал студента.</summary>
    private void DeleteStudent_Click(object? sender, EventArgs e)
    {
        if (studentsListView.SelectedIndices.Count == 0)
            return;

        DeleteDataEvent?.Invoke(studentsListView.SelectedIndices[0]);
    }

    /// <summary>Включает кнопку удаления только при наличии выделенной строки.</summary>
    private void StudentsListView_SelectedIndexChanged(object? sender, EventArgs e)
    {
        deleteButton.Enabled = studentsListView.SelectedIndices.Count > 0;
    }
}
