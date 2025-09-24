namespace BlazingPizzaSite.Models;

public class Pizza
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public List<string> Toppings { get; set; } = new();
    public PizzaSize Size { get; set; } = PizzaSize.Medium;
    public bool IsVegetarian { get; set; }
    public bool IsSpicy { get; set; }
}

public enum PizzaSize
{
    Small,
    Medium,
    Large,
    ExtraLarge
}