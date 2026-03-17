using Microsoft.AspNetCore.Mvc;
using FinanceDash.Application.Interfaces.UseCases.Dashboard;

namespace FinanceDash.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DashboardController : ControllerBase
{
    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary(
        [FromQuery] int month, [FromQuery] int year,
        [FromServices] IConsultarDashboardSummaryUseCase useCase)
        => Ok(await useCase.Execute(month, year));

    [HttpGet("monthly-chart")]
    public async Task<IActionResult> GetMonthlyChart(
        [FromQuery] int year,
        [FromServices] IConsultarMonthlyChartUseCase useCase)
        => Ok(await useCase.Execute(year));
}
