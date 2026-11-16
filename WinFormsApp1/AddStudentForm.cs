using BL;

namespace WinFormsApp1;

/// <summary>Сохраняет введённый текст при ошибке проверки или хранения.</summary>
internal sealed class AddStudentForm : Form
{
    private readonly TextBox txtName = new() { Left = 170, Top = 20, Width = 360 };
    private readonly TextBox txtSpeciality = new() { Left = 170, Top = 65, Width = 360 };
    private readonly TextBox txtGroup = new() { Left = 170, Top = 110, Width = 360 };
    private readonly Button btnOk = new() { Text = "OK", Left = 150, Top = 160, Width = 120, Height = 35 };
    private readonly Button btnCancel = new() { Text = "Отмена", Left = 290, Top = 160, Width = 120, Height = 35 };
    public bool RequiresRefresh { get; private set; }

    public AddStudentForm(BusinessLogic logic)
    {
        Text = "Добавить студента";
        ClientSize = new Size(540, 220);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = false;
        MinimizeBox = false;
        Controls.Add(new Label { Text = "ФИО", Left = 20, Top = 23, Width = 120 });
        Controls.Add(new Label { Text = "Специальность", Left = 20, Top = 68, Width = 150 });
        Controls.Add(new Label { Text = "Группа", Left = 20, Top = 113, Width = 120 });
        Controls.AddRange([txtName, txtSpeciality, txtGroup, btnOk, btnCancel]);
        AcceptButton = btnOk;
        CancelButton = btnCancel;
        btnCancel.DialogResult = DialogResult.Cancel;
        btnOk.Click += (s, e) =>
        {
            try
            {
                var result = logic.AddStudent(txtName.Text, txtSpeciality.Text, txtGroup.Text);
                if (result.Success)
                {
                    DialogResult = DialogResult.OK;
                    return;
                }
                MessageBox.Show(this, result.Error, "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Information);
                var field = result.Field switch
                {
                    "Speciality" => txtSpeciality,
                    "Group" => txtGroup,
                    _ => txtName
                };
                field.Focus();
            }
            catch (StorageUnavailableException ex)
            {
                RequiresRefresh = true;
                btnOk.Enabled = false; // неизвестный исход записи: не допускаем повторной вставки
                MessageBox.Show(this, ex.Message + "\nЗакройте окно и обновите список перед повтором.",
                    "Ошибка базы данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        };
    }
}
