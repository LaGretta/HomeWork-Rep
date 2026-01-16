using HomeWorkInfrastraction.Models;
using HomeWorkInfrastraction.BaseDb;
using HomeWorkInfrastraction.ContractRepository;
using HomeWorkInfrastraction.Filters;
using HomeWorkInfrastraction.Repositories;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddDbContext<AppDbContext>(opt => opt.UseInMemoryDatabase("ProductList"));

builder.Services.AddControllers(options =>
{
    options.Filters.Add<KeyFilter>();
    options.Filters.Add<GlobalExceptionFilter>();
});
builder.Services.AddScoped<IProductRepository, ProductRepository>();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();

var app = builder.Build();


app.Use(async (context, next) =>
{
    var timer = System.Diagnostics.Stopwatch.StartNew();
    await next();
    
    timer.Stop();
    Console.WriteLine($"[LOG] {context.Request.Method} {context.Request.Path} | Час виконання: {timer.ElapsedMilliseconds}мс");
});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();