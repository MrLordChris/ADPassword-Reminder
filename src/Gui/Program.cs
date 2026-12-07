using ADPasswordReminder.Core;

namespace ADPasswordReminder.Gui;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        GuiStrings.Register();

        var cfg = JsonStore.Load<AppConfig>(Paths.ConfigFile);
        while (true)
        {
            Localizer.SetLanguage(cfg.Language);
            using var form = new MainForm(cfg);
            Application.Run(form);
            // A language change rebuilds the window (unsaved edits are carried over).
            if (!form.RestartRequested) break;
            cfg = form.PendingConfig;
        }
    }
}
