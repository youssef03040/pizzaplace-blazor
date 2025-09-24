using BlazingPizzaSite.Models;

namespace BlazingPizzaSite.Services;

public interface IPizzaService
{
    Task<List<Pizza>> GetPizzasAsync();
    Task<Pizza?> GetPizzaByIdAsync(int id);
    List<string> GetAvailableToppings();
}

public class PizzaService : IPizzaService
{
    private readonly List<Pizza> _pizzas;
    
    public PizzaService()
    {
        _pizzas = new List<Pizza>
        {
            new Pizza 
            { 
                Id = 1, 
                Name = "Margherita", 
                Description = "Klassieke pizza met tomatensaus, mozzarella en verse basilicum",
                Price = 12.50m,
                ImageUrl = "https://images.unsplash.com/photo-1604068549290-dea0e4a305ca?w=400",
                Toppings = new List<string> { "Tomatensaus", "Mozzarella", "Basilicum" },
                IsVegetarian = true,
                IsSpicy = false
            },
            new Pizza 
            { 
                Id = 2, 
                Name = "Pepperoni", 
                Description = "Heerlijke pizza met pepperoni worst en extra kaas",
                Price = 15.50m,
                ImageUrl = "https://images.unsplash.com/photo-1628840042765-356cda07504e?w=400",
                Toppings = new List<string> { "Tomatensaus", "Mozzarella", "Pepperoni" },
                IsVegetarian = false,
                IsSpicy = true
            },
            new Pizza 
            { 
                Id = 3, 
                Name = "Quattro Stagioni", 
                Description = "Pizza verdeeld in vier delen met champignons, ham, artisjokken en olijven",
                Price = 18.00m,
                ImageUrl = "https://images.unsplash.com/photo-1565299624946-b28f40a0ca4b?w=400",
                Toppings = new List<string> { "Tomatensaus", "Mozzarella", "Champignons", "Ham", "Artisjokken", "Olijven" },
                IsVegetarian = false,
                IsSpicy = false
            },
            new Pizza 
            { 
                Id = 4, 
                Name = "Vegetariana", 
                Description = "Vegetarische pizza met paprika, champignons, ui en olijven",
                Price = 16.00m,
                ImageUrl = "https://images.unsplash.com/photo-1571407970349-bc81e7e96d47?w=400",
                Toppings = new List<string> { "Tomatensaus", "Mozzarella", "Paprika", "Champignons", "Ui", "Olijven" },
                IsVegetarian = true,
                IsSpicy = false
            },
            new Pizza 
            { 
                Id = 5, 
                Name = "Hawaiian", 
                Description = "Controversiële maar heerlijke pizza met ham en ananas",
                Price = 14.50m,
                ImageUrl = "https://images.unsplash.com/photo-1565299507177-b0ac66763828?w=400",
                Toppings = new List<string> { "Tomatensaus", "Mozzarella", "Ham", "Ananas" },
                IsVegetarian = false,
                IsSpicy = false
            },
            new Pizza 
            { 
                Id = 6, 
                Name = "Diavola", 
                Description = "Pittige pizza met spicy salami en chilipepers",
                Price = 16.50m,
                ImageUrl = "https://images.unsplash.com/photo-1593560708920-61dd98c46a4e?w=400",
                Toppings = new List<string> { "Tomatensaus", "Mozzarella", "Spicy Salami", "Chilipepers" },
                IsVegetarian = false,
                IsSpicy = true
            },
            new Pizza 
            { 
                Id = 7, 
                Name = "Quattro Formaggi", 
                Description = "Voor kaasliefhebbers: pizza met vier verschillende kaassoorten",
                Price = 17.50m,
                ImageUrl = "https://images.unsplash.com/photo-1513104890138-7c749659a591?w=400",
                Toppings = new List<string> { "Tomatensaus", "Mozzarella", "Gorgonzola", "Parmesan", "Fontina" },
                IsVegetarian = true,
                IsSpicy = false
            },
            new Pizza 
            { 
                Id = 8, 
                Name = "Prosciutto", 
                Description = "Elegante pizza met rucola, parmaham en parmesan",
                Price = 19.00m,
                ImageUrl = "https://images.unsplash.com/photo-1574071318508-1cdbab80d002?w=400",
                Toppings = new List<string> { "Tomatensaus", "Mozzarella", "Parmaham", "Rucola", "Parmesan" },
                IsVegetarian = false,
                IsSpicy = false
            }
        };
    }
    
    public Task<List<Pizza>> GetPizzasAsync()
    {
        return Task.FromResult(_pizzas.ToList());
    }
    
    public Task<Pizza?> GetPizzaByIdAsync(int id)
    {
        var pizza = _pizzas.FirstOrDefault(p => p.Id == id);
        return Task.FromResult(pizza);
    }
    
    public List<string> GetAvailableToppings()
    {
        return _pizzas
            .SelectMany(p => p.Toppings)
            .Distinct()
            .OrderBy(t => t)
            .ToList();
    }
}