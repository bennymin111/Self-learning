using EmployeeDashboard.Repositories;
using EmployeeDashboard.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSingleton<EmployeeRepository>();
builder.Services.AddSingleton<DynamicSearchService>();
builder.Services.AddSingleton<ReflectionService>();

var app = builder.Build();

app.UseDefaultFiles();   // serves wwwroot/index.html on "/"
app.UseStaticFiles();    // serves wwwroot/

app.MapControllers();

app.Run();
