using Lncp.Recipient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

var builder = Host.CreateApplicationBuilder(args);

builder.Configuration.AddCommandLine(args, new Dictionary<string, string>
{
    ["--name"] = "Nickname",
    ["--yes"] = "AutoAccept"
});

builder.Logging.ClearProviders();
builder.Logging.AddSimpleConsole(o =>
{
    o.SingleLine = true;
    o.TimestampFormat = "HH:mm:ss ";
});
builder.Logging.AddFilter("Microsoft.Hosting", LogLevel.Warning);

builder.Services.AddOptions<RecipientOptions>().Bind(builder.Configuration);
builder.Services.AddSingleton<DiscoveryListener>();
builder.Services.AddHostedService<RecipientWorker>();

await builder.Build().RunAsync();
