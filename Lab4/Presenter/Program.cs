using Model;
using View;

namespace Presenter;

internal static class Program
{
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
