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
        policy.WithOrigins("http://localhost:4200", "http://localhost:4201")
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
app.UseAuthentication();
app.UseAuthorization();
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

        // Create demo user
        var passwordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123");
        var demoUser = new FinanceDash.Core.Entities.Users.User("Admin", "admin@demo.com", passwordHash);
        context.Users.Add(demoUser);
        await context.SaveChangesAsync();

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

        var now = DateTime.UtcNow;
        var Income = FinanceDash.Core.Enums.TransactionType.Income;
        var Expense = FinanceDash.Core.Enums.TransactionType.Expense;

        // Transações fixas realistas por mês (últimos 6 meses)
        var fixedMonthly = new (string desc, decimal amount, FinanceDash.Core.Enums.TransactionType type, int catIdx)[]
        {
            ("Salário CLT", 8500.00m, Income, 6),
            ("Freelance desenvolvimento web", 3200.00m, Income, 6),
            ("Aluguel apartamento", 1800.00m, Expense, 2),
            ("Condomínio", 450.00m, Expense, 2),
            ("Plano de saúde Unimed", 680.00m, Expense, 3),
            ("Internet fibra 300mb", 119.90m, Expense, 2),
            ("Conta de luz CPFL", 185.00m, Expense, 2),
            ("Conta de água Sabesp", 95.00m, Expense, 2),
            ("Spotify + Netflix + Disney+", 85.70m, Expense, 5),
            ("Academia Smart Fit", 109.90m, Expense, 3),
        };

        // Transações variáveis realistas
        var variableExpenses = new (string desc, decimal min, decimal max, int catIdx)[]
        {
            ("Supermercado Extra", 280m, 520m, 0),
            ("iFood / Rappi", 90m, 250m, 0),
            ("Padaria e café", 45m, 120m, 0),
            ("Restaurante almoço", 60m, 180m, 0),
            ("Gasolina posto Shell", 180m, 350m, 1),
            ("Uber / 99", 50m, 150m, 1),
            ("Estacionamento", 20m, 60m, 1),
            ("Farmácia Drogasil", 40m, 200m, 3),
            ("Consulta médica", 150m, 350m, 3),
            ("Curso Udemy", 27.90m, 94.90m, 4),
            ("Livro técnico Amazon", 45m, 120m, 4),
            ("Cinema Cinemark", 35m, 80m, 5),
            ("Cerveja com amigos", 60m, 150m, 5),
            ("Shopping roupas", 100m, 400m, 5),
            ("Manutenção carro", 200m, 800m, 1),
            ("Presente aniversário", 50m, 200m, 5),
            ("Dividendos FIIs", 150m, 450m, 7),
            ("Rendimento CDB", 80m, 200m, 7),
        };

        var random = new Random(42);

        for (int monthOffset = -5; monthOffset <= 0; monthOffset++)
        {
            var monthDate = now.AddMonths(monthOffset);
            var year = monthDate.Year;
            var month = monthDate.Month;
            var daysInMonth = DateTime.DaysInMonth(year, month);

            // Transações fixas (todo mês)
            foreach (var (desc, amount, type, catIdx) in fixedMonthly)
            {
                var day = type == Income ? 5 : random.Next(1, 10);
                var variation = type == Expense ? amount * (0.95m + (decimal)random.NextDouble() * 0.15m) : amount;
                var transDate = new DateTime(year, month, Math.Min(day, daysInMonth), 0, 0, 0, DateTimeKind.Utc);
                context.Transactions.Add(new FinanceDash.Core.Entities.Transactions.Transaction(
                    transDate, desc, Math.Round(variation, 2), type, categories[catIdx].Id, demoUser.Id));
            }

            // Transações variáveis (8-14 por mês, aleatórias)
            var varCount = random.Next(8, 15);
            for (int i = 0; i < varCount; i++)
            {
                var expense = variableExpenses[random.Next(variableExpenses.Length)];
                var amount = expense.min + (decimal)random.NextDouble() * (expense.max - expense.min);
                var type = expense.catIdx >= 7 ? Income : Expense;
                var day = random.Next(1, daysInMonth + 1);
                var transDate = new DateTime(year, month, day, 0, 0, 0, DateTimeKind.Utc);
                context.Transactions.Add(new FinanceDash.Core.Entities.Transactions.Transaction(
                    transDate, expense.desc, Math.Round(amount, 2), type, categories[expense.catIdx].Id, demoUser.Id));
            }
        }

        await context.SaveChangesAsync();
    }
}
