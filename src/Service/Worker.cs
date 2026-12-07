using ADPasswordReminder.Core;

namespace ADPasswordReminder.Service;

public class Worker : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stop)
    {
        Paths.EnsureDirs();
        AppLog.EnsureEventSource();
        AppLog.Info($"Service started (version {AppInfo.Version})", true);

        var nextRetry = DateTime.MinValue;
        var lastCleanup = DateTime.MinValue;

        while (!stop.IsCancellationRequested)
        {
            try
            {
                var cfg = JsonStore.Load<AppConfig>(Paths.ConfigFile);
                Localizer.SetLanguage(cfg.Language);
                AppLog.RetentionDays = cfg.LogRetentionDays;

                var manual = File.Exists(Paths.TriggerFile);
                var scheduled = false;
                var now = DateTime.Now;
                var today = now.ToString("yyyy-MM-dd");

                var status = JsonStore.Load<ServiceStatus>(Paths.StatusFile);
                if (!manual && TimeSpan.TryParse(cfg.Schedule.RunTime, out var runTime))
                {
                    scheduled = now.TimeOfDay >= runTime && status.LastScheduledDate != today && now >= nextRetry;
                }

                if (scheduled && !ConfigComplete(cfg))
                {
                    AppLog.Warn("Scheduled run skipped: SMTP server or sender address is not configured.");
                    nextRetry = now.AddMinutes(30);
                    scheduled = false;
                }

                if (manual || scheduled)
                {
                    if (manual) TryDelete(Paths.TriggerFile);
                    AppLog.Info(manual ? "Manual run started" : "Scheduled run started");

                    var result = await ReminderRunner.RunAsync(cfg, RunMode.Live, stop);
                    status.LastRun = result;
                    if (scheduled)
                    {
                        if (result.Error == null) status.LastScheduledDate = today;
                        else nextRetry = DateTime.Now.AddMinutes(15); // e.g. AD/SMTP temporarily unreachable
                    }
                    JsonStore.Save(Paths.StatusFile, status);
                }

                if (now - lastCleanup > TimeSpan.FromHours(12))
                {
                    AppLog.Cleanup();
                    lastCleanup = now;
                }
            }
            catch (OperationCanceledException) when (stop.IsCancellationRequested) { break; }
            catch (Exception ex)
            {
                AppLog.Error("Unexpected error in service: " + ex);
            }

            try { await Task.Delay(TimeSpan.FromSeconds(10), stop); }
            catch (OperationCanceledException) { break; }
        }

        AppLog.Info("Service stopped", true);
    }

    static bool ConfigComplete(AppConfig c) =>
        !string.IsNullOrWhiteSpace(c.Smtp.Server) && !string.IsNullOrWhiteSpace(c.Smtp.From);

    static void TryDelete(string path)
    {
        try { File.Delete(path); } catch { }
    }
}
