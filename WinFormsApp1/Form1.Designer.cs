namespace WinFormsApp1;

partial class Form1
{
    private TextBox nameInput = null!;
    private TextBox specialityInput = null!;
    private TextBox groupInput = null!;
    private Button addButton = null!;
    private Button deleteButton = null!;
    private Label statusLabel = null!;
    private DataGridView studentsGrid = null!;

    private void InitializeComponent()
    {
        var layout = new TableLayoutPanel();
        var fields = new TableLayoutPanel();
        var actions = new FlowLayoutPanel();
        nameInput = new TextBox { Dock = DockStyle.Fill };
        specialityInput = new TextBox { Dock = DockStyle.Fill };
        groupInput = new TextBox { Dock = DockStyle.Fill };
        addButton = new Button { Text = "Добавить студента", AutoSize = true };
        deleteButton = new Button { Text = "Удалить выбранного", AutoSize = true, Enabled = false };
        statusLabel = new Label { AutoSize = true, ForeColor = SystemColors.HotTrack };
        studentsGrid = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            MultiSelect = false,
            RowHeadersVisible = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        };

        SuspendLayout();
        fields.Dock = DockStyle.Top;
        fields.AutoSize = true;
        fields.ColumnCount = 2;
        fields.RowCount = 3;
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        fields.Controls.Add(new Label { Text = "ФИО", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 0);
        fields.Controls.Add(nameInput, 1, 0);
        fields.Controls.Add(new Label { Text = "Специальность", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 1);
        fields.Controls.Add(specialityInput, 1, 1);
        fields.Controls.Add(new Label { Text = "Группа", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 2);
        fields.Controls.Add(groupInput, 1, 2);

        actions.AutoSize = true;
        actions.Dock = DockStyle.Top;
        actions.Controls.AddRange([addButton, deleteButton]);

        studentsGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "StudentId", HeaderText = "ID", FillWeight = 18, ValueType = typeof(int),
            SortMode = DataGridViewColumnSortMode.Automatic
        });
        studentsGrid.Columns.Add("StudentName", "ФИО");
        studentsGrid.Columns.Add("Speciality", "Специальность");
        studentsGrid.Columns.Add("Group", "Группа");

        layout.Dock = DockStyle.Fill;
        layout.Padding = new Padding(12);
        layout.ColumnCount = 1;
        layout.RowCount = 4;
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.Controls.Add(fields, 0, 0);
        layout.Controls.Add(actions, 0, 1);
        layout.Controls.Add(statusLabel, 0, 2);
        layout.Controls.Add(studentsGrid, 0, 3);

        AcceptButton = addButton;
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(750, 450);
        MinimumSize = new Size(520, 340);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Деканат — лабораторная №4";
        Controls.Add(layout);
        ResumeLayout(false);
    }
}
