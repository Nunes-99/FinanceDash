using FinanceDash.API.Extensions;
using FinanceDash.API.Middlewares;
using FinanceDash.Infrastructure.Database.Context;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(
        new System.Text.Json.Serialization.JsonStringEnumConverter()));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddProjectServices(builder.Configuration);

var app = builder.Build();

app.UseMiddleware<ErrorHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();
app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
    await SeedData.Initialize(db);
}

app.Run();

public static class SeedData
{
    public static async Task Initialize(AppDbContext context)
    {
        if (context.Categories.Any()) return;

        var categories = new[]
        {
            new FinanceDash.Core.Entities.Categories.Category("Alimentação", "#FF6384", "restaurant"),
            new FinanceDash.Core.Entities.Categories.Category("Transporte", "#36A2EB", "directions_car"),
            new FinanceDash.Core.Entities.Categories.Category("Moradia", "#FFCE56", "home"),
            new FinanceDash.Core.Entities.Categories.Category("Saúde", "#4BC0C0", "local_hospital"),
            new FinanceDash.Core.Entities.Categories.Category("Educação", "#9966FF", "school"),
            new FinanceDash.Core.Entities.Categories.Category("Lazer", "#FF9F40", "sports_esports"),
            new FinanceDash.Core.Entities.Categories.Category("Salário", "#10B981", "payments"),
            new FinanceDash.Core.Entities.Categories.Category("Investimentos", "#6366F1", "trending_up"),
        };

        context.Categories.AddRange(categories);
        await context.SaveChangesAsync();

        var random = new Random(42);
        var now = DateTime.UtcNow;
        var descriptions = new[]
        {
            "Supermercado", "Uber", "Aluguel", "Farmácia", "Curso online",
            "Cinema", "Salário mensal", "Dividendos", "Restaurante", "Combustível",
            "Conta de luz", "Plano de saúde", "Livro", "Streaming", "Freelance"
        };

        for (int monthOffset = -6; monthOffset <= 2; monthOffset++)
        {
            var date = now.AddMonths(monthOffset);
            var count = random.Next(12, 18);

            for (int i = 0; i < count; i++)
            {
                var isIncome = random.NextDouble() < 0.3;
                var catIndex = isIncome ? random.Next(6, 8) : random.Next(0, 6);
                var type = isIncome
                    ? FinanceDash.Core.Enums.TransactionType.Income
                    : FinanceDash.Core.Enums.TransactionType.Expense;
                var amount = isIncome
                    ? random.Next(2000, 8000) + random.Next(0, 100) * 0.01m
                    : random.Next(50, 2000) + random.Next(0, 100) * 0.01m;
                var day = random.Next(1, DateTime.DaysInMonth(date.Year, date.Month) + 1);
                var transDate = new DateTime(date.Year, date.Month, day, 0, 0, 0, DateTimeKind.Utc);
                var desc = descriptions[random.Next(descriptions.Length)];

                var transaction = new FinanceDash.Core.Entities.Transactions.Transaction(
                    transDate, desc, amount, type, categories[catIndex].Id);
                context.Transactions.Add(transaction);
            }
        }

        await context.SaveChangesAsync();
    }
}
