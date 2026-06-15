using Lncp.Initiator;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

var builder = Host.CreateApplicationBuilder(args);

builder.Configuration.AddCommandLine(args, new Dictionary<string, string>
{
    ["--name"] = "Nickname",
    ["--to"] = "RecipientNickname",
    ["--deadline"] = "DeadlineSeconds"
});

builder.Logging.ClearProviders();
builder.Logging.AddSimpleConsole(o =>
{
    o.SingleLine = true;
    o.TimestampFormat = "HH:mm:ss ";
});
builder.Logging.AddFilter("Microsoft.Hosting", LogLevel.Warning);

builder.Services.AddOptions<InitiatorOptions>().Bind(builder.Configuration);
builder.Services.AddSingleton<DiscoveryBroadcaster>();
builder.Services.AddHostedService<InitiatorWorker>();

await builder.Build().RunAsync();
