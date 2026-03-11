using System.Text.Json;
using PizzaApi.Services;

var pizzas = PizzaService.GetAll();

var options = new JsonSerializerOptions
{
    WriteIndented = true
};

string json = JsonSerializer.Serialize(pizzas, options);
Console.WriteLine(json);