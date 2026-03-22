using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FinanceDash.Application.InputModels.Budgets;
using FinanceDash.Application.Interfaces.UseCases.Budgets;

namespace FinanceDash.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BudgetsController : ControllerBase
{
    private Guid GetUserId() => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] int month, [FromQuery] int year,
        [FromServices] IConsultarBudgetsUseCase useCase)
        => Ok(await useCase.Execute(GetUserId(), month, year));

    [HttpPost]
    public async Task<IActionResult> Save(
        [FromBody] BudgetInputModel inputModel,
        [FromServices] ISalvarBudgetUseCase useCase)
    {
        await useCase.Execute(GetUserId(), inputModel);
        return Ok();
    }
}
