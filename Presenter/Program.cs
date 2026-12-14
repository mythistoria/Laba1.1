using Model;
using View;

namespace Presenter;

/// <summary>Точка входа приложения Windows Forms.</summary>
internal static class Program
{
    /// <summary>Создаёт модель и форму, связывает их через Presenter и запускает форму.</summary>
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        using var view = new StudentView();
        var model = new StudentModel();
        _ = new StudentPresenter(view, model);
        Application.Run(view);
    }
}
