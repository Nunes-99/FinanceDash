using Microsoft.AspNetCore.Mvc;
using FinanceDash.Application.InputModels.Transactions;
using FinanceDash.Application.Interfaces.UseCases.Transactions;
using FinanceDash.Core.Enums;

namespace FinanceDash.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TransactionsController : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] int? month = null,
        [FromQuery] int? year = null,
        [FromQuery] TransactionType? type = null,
        [FromQuery] int? categoryId = null,
        [FromServices] IConsultarListaTransactionsUseCase useCase = null!)
        => Ok(await useCase.Execute(page, pageSize, month, year, type, categoryId));

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] TransactionInputModel inputModel,
        [FromServices] ICadastrarTransactionUseCase useCase)
        => Created("", await useCase.Execute(inputModel));

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(
        int id,
        [FromServices] IExcluirTransactionUseCase useCase)
    {
        await useCase.Execute(id);
        return NoContent();
    }
}
