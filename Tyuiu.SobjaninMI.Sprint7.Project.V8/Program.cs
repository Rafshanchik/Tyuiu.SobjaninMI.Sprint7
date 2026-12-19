namespace Tyuiu.SobjaninMI.Sprint7.Project.V8;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new FormMain_SMI());
    }
}
