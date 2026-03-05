using PizzaApi.Models;

namespace PizzaApi.Services;

public static class PizzaService
{
    private static readonly List<Pizza> Pizzas =
    [
        new Pizza { Id = 1, Name = "Classic Cheese", Description = "Mozzarella, tomato sauce, basil", Price = 9.99m },
        new Pizza { Id = 2, Name = "Pepperoni", Description = "Pepperoni, mozzarella, tomato sauce", Price = 11.49m },
        new Pizza { Id = 3, Name = "BBQ Chicken", Description = "BBQ sauce, chicken, red onion", Price = 12.75m },
        // Additional record required by the assignment
        new Pizza { Id = 4, Name = "Mediterranean Veggie", Description = "Feta, olives, bell peppers, spinach", Price = 12.25m }
    ];

    public static List<Pizza> GetAll() => Pizzas;

    public static Pizza? Get(int id) => Pizzas.FirstOrDefault(pizza => pizza.Id == id);

    public static void Add(Pizza pizza)
    {
        int nextId = Pizzas.Count == 0 ? 1 : Pizzas.Max(p => p.Id) + 1;
        pizza.Id = nextId;
        Pizzas.Add(pizza);
    }

    public static void Update(Pizza pizza)
    {
        int index = Pizzas.FindIndex(p => p.Id == pizza.Id);
        if (index == -1)
        {
            return;
        }

        Pizzas[index] = pizza;
    }

    public static void Delete(int id)
    {
        Pizza? pizza = Get(id);
        if (pizza is null)
        {
            return;
        }

        Pizzas.Remove(pizza);
    }
}