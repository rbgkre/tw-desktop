using System.Windows;
using System.Threading;
using System.Security.Principal;
namespace FreefallReview;
public partial class App : Application
{
    Mutex? singleton;
    protected override void OnStartup(StartupEventArgs e)
    {
        try { Ui.English = Preferences.Load(System.IO.Path.Combine(System.Environment.GetFolderPath(System.Environment.SpecialFolder.LocalApplicationData), "TW", "FreefallReview")).English; }
        catch { Ui.English=false; }
        foreach (int id in Ui.Ids) Resources["TW"+id]=Ui.T(id);
        singleton = new Mutex(false, @"Local\TW.FreefallReview.Desktop", out bool first);
        using var identity = WindowsIdentity.GetCurrent();
        if (!first || new WindowsPrincipal(identity).IsInRole(WindowsBuiltInRole.Administrator))
        {
            MessageBox.Show(first ? Ui.T(0) :
                Ui.T(1), "TW",
                MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK,
                Ui.English ? MessageBoxOptions.None : MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
            Shutdown();
            return;
        }
        base.OnStartup(e);
    }
    protected override void OnExit(ExitEventArgs e)
    {
        singleton?.Dispose();
        base.OnExit(e);
    }
}
