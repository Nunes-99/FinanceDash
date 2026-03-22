using FinanceDash.Core.DTOs.Shared;
using FinanceDash.Core.DTOs.Transactions;
using FinanceDash.Core.Enums;

namespace FinanceDash.Core.Interfaces.Database.Operations.Transactions;

public interface ITransactionOperation
{
    Task<PagedResultDTO<ConsultarListaTransactionDTO>> GetAll(
        Guid userId, int page, int pageSize, int? month, int? year,
        TransactionType? type, int? categoryId);
}
