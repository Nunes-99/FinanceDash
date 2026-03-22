using FinanceDash.Application.ViewModels.Shared;
using FinanceDash.Application.ViewModels.Transactions;
using FinanceDash.Core.Enums;

namespace FinanceDash.Application.Interfaces.UseCases.Transactions;

public interface IConsultarListaTransactionsUseCase
{
    Task<PagedResultViewModel<TransactionViewModel>> Execute(
        Guid userId, int page, int pageSize, int? month, int? year,
        TransactionType? type, int? categoryId);
}
