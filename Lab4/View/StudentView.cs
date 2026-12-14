namespace View;

public partial class StudentView : Form, IView
{
    public StudentView()
    {
        InitializeComponent();
    }

    public event AddDataDelegate? AddDataEvent;
    public event DeleteDataDelegate? DeleteDataEvent;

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

    public void ShowError(string message)
    {
        errorLabel.Text = message;
    }

    private void AddStudent_Click(object? sender, EventArgs e)
    {
        errorLabel.Text = "";
        var data = new List<object> { nameTextBox.Text, specialityTextBox.Text, groupTextBox.Text };
        AddDataEvent?.Invoke(data);
    }

    private void DeleteStudent_Click(object? sender, EventArgs e)
    {
        if (studentsListView.SelectedIndices.Count == 0)
            return;

        DeleteDataEvent?.Invoke(studentsListView.SelectedIndices[0]);
    }

    private void StudentsListView_SelectedIndexChanged(object? sender, EventArgs e)
    {
        deleteButton.Enabled = studentsListView.SelectedIndices.Count > 0;
    }
}
