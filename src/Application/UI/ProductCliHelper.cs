using utmmarket.Core.Entities;

namespace utmmarket.Application.UI;

/// <summary>
/// Helper para capturar y validar datos desde la consola de forma segura.
/// </summary>
public static class ProductCliHelper
{
    public static Product CaptureNewProduct()
    {
        Console.WriteLine();
        Console.WriteLine("--- Registro de Nuevo Producto ---");

        string name = Prompt("Nombre: ", s => !string.IsNullOrWhiteSpace(s));
        string sku = Prompt("SKU (Código único): ", s => !string.IsNullOrWhiteSpace(s));
        string brand = Prompt("Marca (opcional, presiona Enter para saltar): ", _ => true);
        
        decimal price = PromptDecimal("Precio: ", min: 0);
        int stock = PromptInt("Stock inicial: ", min: 0);

        return new Product(0, name, sku)
        {
            Brand = string.IsNullOrWhiteSpace(brand) ? null : brand,
            Price = price,
            Stock = stock
        };
    }

    public static string Prompt(string message, Func<string, bool> validator)
    {
        while (true)
        {
            Console.Write(message);
            string? input = Console.ReadLine();
            if (input != null && validator(input)) return input;
            Console.WriteLine("Entrada inválida. Intente de nuevo.");
        }
    }

    public static int PromptInt(string message, int min = int.MinValue)
    {
        while (true)
        {
            Console.Write(message);
            if (int.TryParse(Console.ReadLine(), out int result) && result >= min) return result;
            Console.WriteLine($"Entrada inválida. Debe ser un número entero mayor o igual a {min}.");
        }
    }

    public static decimal PromptDecimal(string message, decimal min = decimal.MinValue)
    {
        while (true)
        {
            Console.Write(message);
            if (decimal.TryParse(Console.ReadLine(), out decimal result) && result >= min) return result;
            Console.WriteLine($"Entrada inválida. Debe ser un número decimal mayor o igual a {min}.");
        }
    }
}
