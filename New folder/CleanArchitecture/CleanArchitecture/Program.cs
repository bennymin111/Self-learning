using CleanArchitecture.Application.UseCases;
using CleanArchitecture.Domain.Interfaces;
using CleanArchitecture.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// ── Infrastructure ────────────────────────────────────────────────────────────
// Register the in-memory repository as the IProductRepository implementation.
// To switch to MongoDB, replace this one line — nothing else changes.
builder.Services.AddSingleton<IProductRepository, InMemoryProductRepository>();

// ── Application (Use Cases) ───────────────────────────────────────────────────
// Each use case is a focused, independently testable class.
builder.Services.AddScoped<GetAllProductsUseCase>();
builder.Services.AddScoped<GetProductUseCase>();
builder.Services.AddScoped<CreateProductUseCase>();
builder.Services.AddScoped<UpdatePriceUseCase>();
builder.Services.AddScoped<AdjustStockUseCase>();
builder.Services.AddScoped<DeleteProductUseCase>();

// ── API ───────────────────────────────────────────────────────────────────────
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();
