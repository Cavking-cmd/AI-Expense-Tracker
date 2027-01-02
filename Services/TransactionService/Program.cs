using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using TransactionService.DataContext;
using TransactionService.Repositories.Implementations;
using TransactionService.Repositories.Interfaces;
using TransactionService.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Lets requests and responses say "Expense" instead of 2.
builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// The connection string in appsettings.json has no password. The full one is kept in user secrets.
builder.Services.AddDbContext<TransactionDbContext>(options =>
    options.UseMySQL(builder.Configuration.GetConnectionString("DefaultConnection")!));

// Services. The full name is needed because the project and the class are both called TransactionService.
builder.Services.AddScoped<ITransactionService, TransactionService.Services.Implementations.TransactionService>();

// Repositories
builder.Services.AddScoped<ITransactionRepository, TransactionRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
