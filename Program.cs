using TetrisApp.Data;
using TetrisApp.UI;

namespace TetrisApp;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Database.Initialize();
        Application.Run(new LoginForm());
    }
}