using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FinanceDash.Application.Interfaces.UseCases.Dashboard;

namespace FinanceDash.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DashboardController : ControllerBase
{
    private Guid GetUserId() => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary(
        [FromQuery] int month, [FromQuery] int year,
        [FromServices] IConsultarDashboardSummaryUseCase useCase)
        => Ok(await useCase.Execute(GetUserId(), month, year));

    [HttpGet("monthly-chart")]
    public async Task<IActionResult> GetMonthlyChart(
        [FromQuery] int year,
        [FromServices] IConsultarMonthlyChartUseCase useCase)
        => Ok(await useCase.Execute(GetUserId(), year));
}
