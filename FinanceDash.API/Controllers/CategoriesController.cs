using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FinanceDash.Application.InputModels.Categories;
using FinanceDash.Application.Interfaces.UseCases.Categories;

namespace FinanceDash.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CategoriesController : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromServices] IConsultarListaCategoriesUseCase useCase)
        => Ok(await useCase.Execute());

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CategoryInputModel inputModel,
        [FromServices] ICadastrarCategoryUseCase useCase)
        => Created("", await useCase.Execute(inputModel));

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] CategoryInputModel inputModel,
        [FromServices] IAtualizarCategoryUseCase useCase)
    {
        await useCase.Execute(id, inputModel);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(
        int id,
        [FromServices] IExcluirCategoryUseCase useCase)
    {
        await useCase.Execute(id);
        return NoContent();
    }
}
