using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration.AzureAppConfiguration;
using Microsoft.FeatureManagement;
using TodoApp.Application.UseCases.CreateTodo;
using TodoApp.Application.UseCases.DeleteTodo;
using TodoApp.Application.UseCases.GetAllTodos;
using TodoApp.Application.UseCases.GetTodo;
using TodoApp.Application.UseCases.UpdateTodo;
using TodoApp.Domain.Repositories;
using TodoApp.Infrastructure.Persistence;
using TodoApp.Infrastructure.Repositories;
using TodoApp.WebAPI.Models;

var builder = WebApplication.CreateBuilder(args);
//IConfigurationRefresher refresher = null;

var environment = builder.Environment;

//builder.Configuration
//    .SetBasePath(environment.ContentRootPath)
//    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
//    .AddJsonFile($"appsettings.{environment.EnvironmentName}.json", optional: true, reloadOnChange: true)
//    .AddEnvironmentVariables();

// Add services to the container.
builder.AddServiceDefaults();

//builder.AddAzureAppConfiguration("appconfig", configureOptions: options =>
//{
//    options.UseFeatureFlags()
//        .ConfigureRefresh(refresh =>
//        {
//            refresh.Register(".appconfig.featureflag/AccessEndpoint", refreshAll: true)
//                .SetRefreshInterval(TimeSpan.FromSeconds(5));
//        });
//    refresher = options.GetRefresher();
//});



builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<TodoDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        b => b.MigrationsAssembly("TodoApp.Infrastructure")));

builder.Services.AddScoped<ITodoRepository, TodoRepository>();

builder.Services.AddScoped<CreateTodoCommandHandler>();
builder.Services.AddScoped<UpdateTodoCommandHandler>();
builder.Services.AddScoped<DeleteTodoCommandHandler>();
builder.Services.AddScoped<GetTodoQueryHandler>();
builder.Services.AddScoped<GetAllTodosQueryHandler>();

builder.Services.AddValidatorsFromAssemblyContaining<CreateTodoCommandValidator>();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});


//builder.Services.Configure<Feature>(builder.Configuration.GetSection("Feature"));
//builder.Services.AddFeatureManagement();

var app = builder.Build();

//app.Use(async(context, next) =>
//{
//    if (refresher is not null)
//    {
//        await refresher.TryRefreshAsync();
//    }
//    await next();
//});

app.MapDefaultEndpoints();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "TodoApp API v1");
    });
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");

app.UseAuthorization();

app.MapControllers();

app.Run();
