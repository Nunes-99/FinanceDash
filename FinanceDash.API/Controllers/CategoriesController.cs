using Microsoft.AspNetCore.Mvc;
using FinanceDash.Application.Interfaces.UseCases.Categories;

namespace FinanceDash.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromServices] IConsultarListaCategoriesUseCase useCase)
        => Ok(await useCase.Execute());
}
