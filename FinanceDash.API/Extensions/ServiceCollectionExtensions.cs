using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using FinanceDash.Application.Interfaces.Services;
using FinanceDash.Application.Interfaces.UseCases.Auth;
using FinanceDash.Application.Interfaces.UseCases.Budgets;
using FinanceDash.Application.Interfaces.UseCases.Categories;
using FinanceDash.Application.Interfaces.UseCases.Dashboard;
using FinanceDash.Application.Interfaces.UseCases.Transactions;
using FinanceDash.Application.Services.Auth;
using FinanceDash.Application.UseCases.Auth;
using FinanceDash.Application.UseCases.Budgets;
using FinanceDash.Application.UseCases.Categories;
using FinanceDash.Application.UseCases.Dashboard;
using FinanceDash.Application.UseCases.Transactions;
using FinanceDash.Core.Interfaces.Database;
using FinanceDash.Core.Interfaces.Database.Operations.Categories;
using FinanceDash.Core.Interfaces.Database.Operations.Dashboard;
using FinanceDash.Core.Interfaces.Database.Operations.Transactions;
using FinanceDash.Core.Interfaces.Database.Repositories.Categories;
using FinanceDash.Core.Interfaces.Database.Operations.Budgets;
using FinanceDash.Core.Interfaces.Database.Repositories.Budgets;
using FinanceDash.Core.Interfaces.Database.Repositories.Transactions;
using FinanceDash.Core.Interfaces.Database.Repositories.Users;
using FinanceDash.Infrastructure.Database.Context;
using FinanceDash.Infrastructure.Database.Operations.Categories;
using FinanceDash.Infrastructure.Database.Operations.Dashboard;
using FinanceDash.Infrastructure.Database.Operations.Transactions;
using FinanceDash.Infrastructure.Database.Repositories.Categories;
using FinanceDash.Infrastructure.Database.Operations.Budgets;
using FinanceDash.Infrastructure.Database.Repositories.Budgets;
using FinanceDash.Infrastructure.Database.Repositories.Transactions;
using FinanceDash.Infrastructure.Database.Repositories.Users;
using FinanceDash.Infrastructure.Database.UnitOfWork;

namespace FinanceDash.API.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddProjectServices(this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlite(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<DbSession>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Repositories
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<ITransactionRepository, TransactionRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddScoped<IBudgetRepository, BudgetRepository>();
        services.AddScoped<IRecurringTransactionRepository, RecurringTransactionRepository>();

        // Operations
        services.AddScoped<ITransactionOperation, TransactionOperation>();
        services.AddScoped<IDashboardOperation, DashboardOperation>();
        services.AddScoped<ICategoryOperation, CategoryOperation>();
        services.AddScoped<IBudgetOperation, BudgetOperation>();

        // Services
        services.AddScoped<ITokenService, TokenService>();

        // Use Cases - Auth
        services.AddScoped<ILoginUseCase, LoginUseCase>();
        services.AddScoped<IRegisterUseCase, RegisterUseCase>();
        services.AddScoped<IRefreshTokenUseCase, RefreshTokenUseCase>();
        services.AddScoped<ILogoutUseCase, LogoutUseCase>();
        services.AddScoped<IGetMeUseCase, GetMeUseCase>();

        // Use Cases - Dashboard
        services.AddScoped<IConsultarDashboardSummaryUseCase, ConsultarDashboardSummaryUseCase>();
        services.AddScoped<IConsultarMonthlyChartUseCase, ConsultarMonthlyChartUseCase>();

        // Use Cases - Transactions
        services.AddScoped<ICadastrarTransactionUseCase, CadastrarTransactionUseCase>();
        services.AddScoped<IAtualizarTransactionUseCase, AtualizarTransactionUseCase>();
        services.AddScoped<IConsultarListaTransactionsUseCase, ConsultarListaTransactionsUseCase>();
        services.AddScoped<IExcluirTransactionUseCase, ExcluirTransactionUseCase>();

        // Use Cases - Categories
        services.AddScoped<IConsultarListaCategoriesUseCase, ConsultarListaCategoriesUseCase>();
        services.AddScoped<ICadastrarCategoryUseCase, CadastrarCategoryUseCase>();
        services.AddScoped<IAtualizarCategoryUseCase, AtualizarCategoryUseCase>();
        services.AddScoped<IExcluirCategoryUseCase, ExcluirCategoryUseCase>();

        // Use Cases - Budgets
        services.AddScoped<ISalvarBudgetUseCase, SalvarBudgetUseCase>();
        services.AddScoped<IConsultarBudgetsUseCase, ConsultarBudgetsUseCase>();

        // Use Cases - Recurring
        services.AddScoped<ICadastrarRecurringUseCase, CadastrarRecurringUseCase>();
        services.AddScoped<IConsultarRecurringUseCase, ConsultarRecurringUseCase>();

        // JWT Authentication
        var jwtKey = configuration["Jwt:SecretKey"]!;
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = configuration["Jwt:Issuer"],
                ValidAudience = configuration["Jwt:Audience"],
                IssuerSigningKey = key
            };
        });

        return services;
    }
}
