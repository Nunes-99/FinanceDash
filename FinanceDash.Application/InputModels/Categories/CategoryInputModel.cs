using FinanceDash.Core.Exceptions;

namespace FinanceDash.Application.InputModels.Categories;

public class CategoryInputModel
{
    public string Name { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;

    public void Validar()
    {
        if (string.IsNullOrWhiteSpace(Name))
            throw new DomainException("Nome da categoria é obrigatório.");
        if (string.IsNullOrWhiteSpace(Color))
            throw new DomainException("Cor da categoria é obrigatória.");
        if (string.IsNullOrWhiteSpace(Icon))
            throw new DomainException("Ícone da categoria é obrigatório.");
    }
}
