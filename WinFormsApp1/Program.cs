using Presenter;

namespace WinFormsApp1;

/// <summary>Точка входа приложения Windows Forms.</summary>
internal static class Program
{
    /// <summary>Настраивает WinForms и передаёт Presenter фабрику главного окна.</summary>
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        StudentPresenter.Run(() => new Form1());
    }
}
