using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FinanceDash.Application.InputModels.Transactions;
using FinanceDash.Application.Interfaces.UseCases.Transactions;
using FinanceDash.Core.Enums;

namespace FinanceDash.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TransactionsController : ControllerBase
{
    private Guid GetUserId() => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] int? month = null,
        [FromQuery] int? year = null,
        [FromQuery] TransactionType? type = null,
        [FromQuery] int? categoryId = null,
        [FromServices] IConsultarListaTransactionsUseCase useCase = null!)
        => Ok(await useCase.Execute(GetUserId(), page, pageSize, month, year, type, categoryId));

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] TransactionInputModel inputModel,
        [FromServices] ICadastrarTransactionUseCase useCase)
        => Created("", await useCase.Execute(GetUserId(), inputModel));

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] TransactionInputModel inputModel,
        [FromServices] IAtualizarTransactionUseCase updateUseCase)
    {
        await updateUseCase.Execute(GetUserId(), id, inputModel);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(
        int id,
        [FromServices] IExcluirTransactionUseCase useCase)
    {
        await useCase.Execute(GetUserId(), id);
        return NoContent();
    }
}
