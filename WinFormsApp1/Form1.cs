using System.Globalization;
using AppStartup;
using BL;
using Ninject;

namespace WinFormsApp1;

public partial class Form1 : Form
{
    private BusinessLogic? logic;
    private IKernel? kernel;
    private bool requiresRefresh;
    private readonly ComboBox cmbMode = new() { Left = 40, Top = 128, Width = 220 };
    private readonly Label lblMode = new() { Left = 270, Top = 134, Width = 420, Text = "Реализация доступа к данным" };
    private readonly Button btnReconnect = new() { Left = 710, Top = 126, Width = 250, Height = 34, Text = "Подключить / обновить" };

    /// <summary>Настраивает форму и освобождает контейнер при уничтожении формы.</summary>
    public Form1()
    {
        InitializeComponent();
        cmbMode.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbMode.Items.AddRange(["EF Core", "Dapper"]);
        Controls.AddRange([cmbMode, lblMode, btnReconnect]);
        cmbMode.SelectedIndex = 0;
        cmbMode.SelectedIndexChanged += (s, e) => Connect();
        btnReconnect.Click += (s, e) =>
        {
            if (logic == null) Connect();
            else TryRefreshTable();
        };
        UpdateActions();
        Shown += (s, e) => Connect();
        Disposed += (s, e) => kernel?.Dispose();
    }

    /// <summary>Подключает выбранное хранилище и заменяет контейнер при успешном обновлении таблицы.</summary>
    private void Connect()
    {
        IKernel? pendingKernel = null;
        try
        {
            var mode = cmbMode.SelectedIndex == 1 ? StorageMode.Dapper : StorageMode.EfCore;
            pendingKernel = ApplicationStartup.CreateKernel(mode);
            logic = pendingKernel.Get<BusinessLogic>();
            RefreshTable();

            kernel?.Dispose();
            kernel = pendingKernel;
            pendingKernel = null;
        }
        catch (StorageUnavailableException ex)
        {
            kernel?.Dispose();
            kernel = null;
            logic = null;
            dgvStudents.Rows.Clear();
            ShowStorageError(ex.Message);
        }
        finally
        {
            pendingKernel?.Dispose();
        }
        UpdateActions();
    }

    private void RefreshTable()
    {
        if (logic == null) return;
        var students = logic.GetStudents(); // сначала чтение: сбой не должен стирать показанные данные
        if (dgvStudents.Columns.Count == 0)
        {
            dgvStudents.ColumnCount = 4;
            dgvStudents.Columns[0].Name = "ФИО";
            dgvStudents.Columns[1].Name = "Специальность";
            dgvStudents.Columns[2].Name = "Группа";
            dgvStudents.Columns[3].Name = "Id";
            dgvStudents.Columns[3].Visible = false;
        }
        dgvStudents.Rows.Clear();
        foreach (var row in students) dgvStudents.Rows.Add(row);
        dgvStudents.ClearSelection();
        requiresRefresh = false;
    }

    private void TryRefreshTable(string? confirmedChange = null)
    {
        try { RefreshTable(); }
        catch (StorageUnavailableException ex)
        {
            requiresRefresh = true;
            ShowStorageError((confirmedChange == null ? "" : confirmedChange + "\n") +
                "Таблицу не удалось обновить. Нажмите «Подключить / обновить».\n" + ex.Message);
        }
        UpdateActions();
    }

    private void buttonAdd_Click(object sender, EventArgs e)
    {
        if (logic == null || requiresRefresh) return;
        using var form = new AddStudentForm(logic);
        var result = form.ShowDialog(this);
        if (result == DialogResult.OK) TryRefreshTable("Студент добавлен.");
        else if (form.RequiresRefresh)
        {
            requiresRefresh = true;
            TryRefreshTable();
        }
    }

    private void buttonDelete_Click(object sender, EventArgs e)
    {
        if (logic == null || requiresRefresh) return;
        if (dgvStudents.SelectedRows.Count != 1 ||
            !int.TryParse(dgvStudents.SelectedRows[0].Cells["Id"].Value?.ToString(),
                NumberStyles.None, CultureInfo.InvariantCulture, out int id))
        {
            MessageBox.Show(this, "Выберите студента в таблице.");
            return;
        }
        try
        {
            bool deleted = logic.DeleteStudent(id);
            if (!deleted) MessageBox.Show(this, "Запись уже удалена другим экземпляром приложения.");
            TryRefreshTable(deleted ? "Студент удалён." : null);
        }
        catch (StorageUnavailableException ex)
        {
            requiresRefresh = true;
            UpdateActions();
            ShowStorageError(ex.Message);
        }
    }

    private void buttonHistogram_Click(object sender, EventArgs e)
    {
        if (logic == null) return;
        try
        {
            using var form = new HistogramForm(logic.GetHistogram());
            form.ShowDialog(this);
        }
        catch (StorageUnavailableException ex) { ShowStorageError(ex.Message); }
    }

    private void UpdateActions()
    {
        buttonAdd.Enabled = buttonDelete.Enabled = logic != null && !requiresRefresh;
        buttonHistogram.Enabled = logic != null;
    }

    private void ShowStorageError(string message) =>
        MessageBox.Show(this, message, "Ошибка базы данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
}
