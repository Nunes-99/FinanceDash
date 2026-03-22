using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FinanceDash.Application.InputModels.Transactions;
using FinanceDash.Application.Interfaces.UseCases.Transactions;

namespace FinanceDash.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RecurringController : ControllerBase
{
    private Guid GetUserId() => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromServices] IConsultarRecurringUseCase useCase)
        => Ok(await useCase.Execute(GetUserId()));

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] RecurringTransactionInputModel inputModel,
        [FromServices] ICadastrarRecurringUseCase useCase)
        => Created("", await useCase.Execute(GetUserId(), inputModel));
}
