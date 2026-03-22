namespace FinanceDash.Core.Entities.Categories;

public class Category
{
    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Color { get; private set; } = string.Empty;
    public string Icon { get; private set; } = string.Empty;

    public Category() { }

    public Category(string name, string color, string icon)
    {
        Name = name;
        Color = color;
        Icon = icon;
    }

    public void SetProperties(string name, string color, string icon)
    {
        Name = name;
        Color = color;
        Icon = icon;
    }
}
