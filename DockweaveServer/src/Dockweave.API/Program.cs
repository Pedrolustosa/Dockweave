using Dockweave.API.Bootstrap;
using Dockweave.API.Extensions;
using Dockweave.IoC;

var builder = WebApplication.CreateBuilder(args);

DevelopmentSecretsBootstrapper.Ensure(builder);

builder.Services.AddDockweaveCore(builder.Configuration);
builder.Services.AddDockweaveApi();

var app = builder.Build();

app.UseDockweavePipeline();

app.Run();

public partial class Program;
