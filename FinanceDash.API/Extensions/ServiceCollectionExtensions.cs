using Microsoft.EntityFrameworkCore;
using FinanceDash.Application.Interfaces.UseCases.Categories;
using FinanceDash.Application.Interfaces.UseCases.Dashboard;
using FinanceDash.Application.Interfaces.UseCases.Transactions;
using FinanceDash.Application.UseCases.Categories;
using FinanceDash.Application.UseCases.Dashboard;
using FinanceDash.Application.UseCases.Transactions;
using FinanceDash.Core.Interfaces.Database;
using FinanceDash.Core.Interfaces.Database.Operations.Categories;
using FinanceDash.Core.Interfaces.Database.Operations.Dashboard;
using FinanceDash.Core.Interfaces.Database.Operations.Transactions;
using FinanceDash.Core.Interfaces.Database.Repositories.Transactions;
using FinanceDash.Infrastructure.Database.Context;
using FinanceDash.Infrastructure.Database.Operations.Categories;
using FinanceDash.Infrastructure.Database.Operations.Dashboard;
using FinanceDash.Infrastructure.Database.Operations.Transactions;
using FinanceDash.Infrastructure.Database.Repositories.Transactions;
using FinanceDash.Infrastructure.Database.UnitOfWork;

namespace FinanceDash.API.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddProjectServices(this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<DbSession>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddScoped<ITransactionRepository, TransactionRepository>();

        services.AddScoped<ITransactionOperation, TransactionOperation>();
        services.AddScoped<IDashboardOperation, DashboardOperation>();
        services.AddScoped<ICategoryOperation, CategoryOperation>();

        services.AddScoped<IConsultarDashboardSummaryUseCase, ConsultarDashboardSummaryUseCase>();
        services.AddScoped<IConsultarMonthlyChartUseCase, ConsultarMonthlyChartUseCase>();
        services.AddScoped<ICadastrarTransactionUseCase, CadastrarTransactionUseCase>();
        services.AddScoped<IConsultarListaTransactionsUseCase, ConsultarListaTransactionsUseCase>();
        services.AddScoped<IExcluirTransactionUseCase, ExcluirTransactionUseCase>();
        services.AddScoped<IConsultarListaCategoriesUseCase, ConsultarListaCategoriesUseCase>();

        return services;
    }
}
