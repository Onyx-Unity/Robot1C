using Robot.Core;
using Robot.Core.Interfaces;
using Robot.Core.Scenarios;
using Robot.Infrastructure;
using Robot.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<DataBase>();
builder.Services.AddSingleton<AutomationService>();

builder.Services.AddTransient<IScenario, CreateScenario>();
builder.Services.AddScoped<Manager>();

builder.Services.AddControllers();
var app = builder.Build();

app.MapControllers();
app.Run();


