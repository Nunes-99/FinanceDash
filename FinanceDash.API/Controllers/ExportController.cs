using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FinanceDash.Application.Interfaces.UseCases.Transactions;
using FinanceDash.Core.Enums;

namespace FinanceDash.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ExportController : ControllerBase
{
    private Guid GetUserId() => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet("csv")]
    public async Task<IActionResult> ExportCsv(
        [FromQuery] int? month, [FromQuery] int? year,
        [FromQuery] TransactionType? type,
        [FromServices] IConsultarListaTransactionsUseCase useCase)
    {
        var result = await useCase.Execute(GetUserId(), 1, 10000, month, year, type, null);
        var sb = new StringBuilder();
        sb.AppendLine("Data;Descricao;Categoria;Tipo;Valor");

        foreach (var t in result.Items)
        {
            var tipo = t.Type == "Income" ? "Receita" : "Despesa";
            sb.AppendLine($"{t.Date:dd/MM/yyyy};{t.Description};{t.CategoryName};{tipo};{t.Amount:F2}");
        }

        var bytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
        return File(bytes, "text/csv", $"transacoes_{month}_{year}.csv");
    }
}
