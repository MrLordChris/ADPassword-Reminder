using ADPasswordReminder.Core;
using ADPasswordReminder.Service;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddWindowsService(options => options.ServiceName = Paths.ServiceName);
builder.Services.AddHostedService<Worker>();
builder.Logging.ClearProviders(); // logging is handled by AppLog (file + event log)

var host = builder.Build();
host.Run();
