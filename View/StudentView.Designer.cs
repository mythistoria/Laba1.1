namespace View;

partial class StudentView
{
    private Label nameLabel = null!;
    private Label specialityLabel = null!;
    private Label groupLabel = null!;
    private TextBox nameTextBox = null!;
    private TextBox specialityTextBox = null!;
    private TextBox groupTextBox = null!;
    private Button addButton = null!;
    private Button deleteButton = null!;
    private Label errorLabel = null!;
    private ListView studentsListView = null!;
    private ColumnHeader idColumn = null!;
    private ColumnHeader nameColumn = null!;
    private ColumnHeader specialityColumn = null!;
    private ColumnHeader groupColumn = null!;

    /// <summary>Создаёт элементы формы, задаёт их расположение и подключает обработчики событий.</summary>
    private void InitializeComponent()
    {
        nameLabel = new Label();
        specialityLabel = new Label();
        groupLabel = new Label();
        nameTextBox = new TextBox();
        specialityTextBox = new TextBox();
        groupTextBox = new TextBox();
        addButton = new Button();
        deleteButton = new Button();
        errorLabel = new Label();
        studentsListView = new ListView();
        idColumn = new ColumnHeader();
        nameColumn = new ColumnHeader();
        specialityColumn = new ColumnHeader();
        groupColumn = new ColumnHeader();
        SuspendLayout();

        nameLabel.AutoSize = true;
        nameLabel.Location = new Point(16, 20);
        nameLabel.Name = "nameLabel";
        nameLabel.TabIndex = 0;
        nameLabel.Text = "ФИО";

        nameTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        nameTextBox.Location = new Point(136, 16);
        nameTextBox.Name = "nameTextBox";
        nameTextBox.Size = new Size(552, 23);
        nameTextBox.TabIndex = 1;

        specialityLabel.AutoSize = true;
        specialityLabel.Location = new Point(16, 53);
        specialityLabel.Name = "specialityLabel";
        specialityLabel.TabIndex = 2;
        specialityLabel.Text = "Специальность";

        specialityTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        specialityTextBox.Location = new Point(136, 49);
        specialityTextBox.Name = "specialityTextBox";
        specialityTextBox.Size = new Size(552, 23);
        specialityTextBox.TabIndex = 3;

        groupLabel.AutoSize = true;
        groupLabel.Location = new Point(16, 86);
        groupLabel.Name = "groupLabel";
        groupLabel.TabIndex = 4;
        groupLabel.Text = "Группа";

        groupTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        groupTextBox.Location = new Point(136, 82);
        groupTextBox.Name = "groupTextBox";
        groupTextBox.Size = new Size(552, 23);
        groupTextBox.TabIndex = 5;

        addButton.Location = new Point(136, 116);
        addButton.Name = "addButton";
        addButton.Size = new Size(112, 30);
        addButton.TabIndex = 6;
        addButton.Text = "Добавить";
        addButton.UseVisualStyleBackColor = true;
        addButton.Click += AddStudent_Click;

        deleteButton.Enabled = false;
        deleteButton.Location = new Point(256, 116);
        deleteButton.Name = "deleteButton";
        deleteButton.Size = new Size(112, 30);
        deleteButton.TabIndex = 7;
        deleteButton.Text = "Удалить";
        deleteButton.UseVisualStyleBackColor = true;
        deleteButton.Click += DeleteStudent_Click;

        errorLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        errorLabel.ForeColor = Color.Firebrick;
        errorLabel.Location = new Point(16, 154);
        errorLabel.Name = "errorLabel";
        errorLabel.Size = new Size(672, 34);
        errorLabel.TabIndex = 8;

        idColumn.Text = "ID";
        idColumn.Width = 60;
        nameColumn.Text = "ФИО";
        nameColumn.Width = 240;
        specialityColumn.Text = "Специальность";
        specialityColumn.Width = 230;
        groupColumn.Text = "Группа";
        groupColumn.Width = 116;

        studentsListView.AccessibleName = "Список студентов";
        studentsListView.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        studentsListView.Columns.AddRange(new[] { idColumn, nameColumn, specialityColumn, groupColumn });
        studentsListView.FullRowSelect = true;
        studentsListView.HeaderStyle = ColumnHeaderStyle.Nonclickable;
        studentsListView.HideSelection = false;
        studentsListView.Location = new Point(16, 192);
        studentsListView.MultiSelect = false;
        studentsListView.Name = "studentsListView";
        studentsListView.Size = new Size(672, 306);
        studentsListView.Sorting = SortOrder.None;
        studentsListView.TabIndex = 9;
        studentsListView.UseCompatibleStateImageBehavior = false;
        studentsListView.View = System.Windows.Forms.View.Details;
        studentsListView.SelectedIndexChanged += StudentsListView_SelectedIndexChanged;

        AcceptButton = addButton;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(704, 514);
        Controls.AddRange(new Control[]
        {
            nameLabel, nameTextBox, specialityLabel, specialityTextBox, groupLabel, groupTextBox,
            addButton, deleteButton, errorLabel, studentsListView
        });
        MinimumSize = new Size(560, 390);
        Name = "StudentView";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Список студентов";
        ResumeLayout(false);
        PerformLayout();
    }
}
