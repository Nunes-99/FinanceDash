using FinanceDash.Application.Interfaces.UseCases.Transactions;
using FinanceDash.Application.ViewModels.Shared;
using FinanceDash.Application.ViewModels.Transactions;
using FinanceDash.Core.Enums;
using FinanceDash.Core.Interfaces.Database.Operations.Transactions;

namespace FinanceDash.Application.UseCases.Transactions;

public class ConsultarListaTransactionsUseCase : IConsultarListaTransactionsUseCase
{
    private readonly ITransactionOperation _operation;

    public ConsultarListaTransactionsUseCase(ITransactionOperation operation)
    {
        _operation = operation;
    }

    public async Task<PagedResultViewModel<TransactionViewModel>> Execute(
        Guid userId, int page, int pageSize, int? month, int? year,
        TransactionType? type, int? categoryId)
    {
        var result = await _operation.GetAll(userId, page, pageSize, month, year, type, categoryId);

        return new PagedResultViewModel<TransactionViewModel>
        {
            Items = result.Items.Select(t => new TransactionViewModel
            {
                Id = t.Id,
                Date = t.Date,
                Description = t.Description,
                Amount = t.Amount,
                Type = t.Type,
                CategoryName = t.CategoryName,
                CategoryColor = t.CategoryColor,
                CategoryIcon = t.CategoryIcon
            }).ToList(),
            TotalCount = result.TotalCount,
            CurrentPage = result.CurrentPage,
            TotalPages = result.TotalPages
        };
    }
}
