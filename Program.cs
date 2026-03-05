using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using utmmarket.Infrastructure.DependencyInjection;
using utmmarket.Application.DependencyInjection;
using utmmarket.Core.UseCases;
using utmmarket.Application.UI;
using utmmarket.Core.Entities;

// --- Configuración del Host ---
var builder = Host.CreateApplicationBuilder(args);

// Carga explícita de secretos en Desarrollo
if (builder.Environment.IsDevelopment())
{
    builder.Configuration.AddUserSecrets<Program>();
}

// Registro de Capas (DI)
builder.Services.AddInfrastructure();
builder.Services.AddApplication();

using var host = builder.Build();

// --- Orquestador de UX de Consola ---
Console.Clear();
Console.WriteLine("""
    *****************************************
    *       UTM MARKET - CLI ENGINE         *
    *      .NET 10 | Clean Architecture     *
    *****************************************
    """);

bool exit = false;
while (!exit)
{
    Console.WriteLine("""

    MENÚ PRINCIPAL
    1. Listar todos los productos
    2. Buscar producto por ID
    3. Registrar nuevo producto
    4. Registrar nuevo cliente
    5. Consultar todos los clientes
    6. Alertas de stock bajo
    7. Consultar ventas por fecha
    8. Registrar Venta (Transaccional)
    9. Salir
    """);
    
    Console.Write("\nSeleccione una opción: ");
    string? option = Console.ReadLine();

    // Crear un scope para resolver los Casos de Uso (Scoped Services)
    using var scope = host.Services.CreateScope();
    
    try
    {
        switch (option)
        {
            case "1":
                await HandleListProducts(scope.ServiceProvider.GetRequiredService<IGetAllProductsUseCase>());
                break;
            case "2":
                await HandleSearchProduct(scope.ServiceProvider.GetRequiredService<IGetProductByIdUseCase>());
                break;
            case "3":
                await HandleCreateProduct(scope.ServiceProvider.GetRequiredService<ICreateProductUseCase>());
                break;
            case "4":
                await HandleRegisterCustomer(scope.ServiceProvider.GetRequiredService<IRegisterCustomerUseCase>());
                break;
            case "5":
                await HandleListCustomers(scope.ServiceProvider.GetRequiredService<IListCustomersUseCase>());
                break;
            case "6":
                await HandleLowStockAlert(scope.ServiceProvider.GetRequiredService<ILowStockAlertUseCase>());
                break;
            case "7":
                await HandleFetchSalesByDate(scope.ServiceProvider.GetRequiredService<IFetchSalesByFilterUseCase>());
                break;
            case "8":
                await HandleCreateSale(
                    scope.ServiceProvider.GetRequiredService<ICreateSaleUseCase>(),
                    scope.ServiceProvider.GetRequiredService<IGetProductByIdUseCase>()
                );
                break;
            case "9":
                exit = true;
                break;
            default:
                Console.WriteLine("Opción no válida.");
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"\n[ERROR] {ex.Message}");
    }
}

Console.WriteLine("\nGracias por usar UTM Market. ¡Hasta pronto!");

// --- Controladores de Interfaz (Local Functions) ---

async Task HandleListProducts(IGetAllProductsUseCase useCase)
{
    Console.WriteLine("\n--- Catálogo de Productos ---");
    bool empty = true;
    await foreach (var p in useCase.ExecuteAsync())
    {
        empty = false;
        Console.WriteLine($"ID: {p.ProductID,-4} | SKU: {p.SKU,-12} | {p.Name,-20} | {p.Price,10:C} | Stock: {p.Stock}");
    }
    if (empty) Console.WriteLine("No hay productos registrados.");
}

async Task HandleSearchProduct(IGetProductByIdUseCase useCase)
{
    int id = ProductCliHelper.PromptInt("Ingrese el ID del producto: ");
    var p = await useCase.ExecuteAsync(id);
    
    if (p is null)
    {
        Console.WriteLine($"Producto con ID {id} no encontrado.");
        return;
    }

    Console.WriteLine($"""

    Detalle del Producto:
    ---------------------
    ID:     {p.ProductID}
    Nombre: {p.Name}
    SKU:    {p.SKU}
    Marca:  {p.Brand ?? "N/A"}
    Precio: {p.Price:C}
    Stock:  {p.Stock}
    """);
}

async Task HandleCreateProduct(ICreateProductUseCase useCase)
{
    var newProduct = ProductCliHelper.CaptureNewProduct();
    int newId = await useCase.ExecuteAsync(newProduct);
    Console.WriteLine($"\n[ÉXITO] Producto registrado con ID: {newId}");
}

async Task HandleRegisterCustomer(IRegisterCustomerUseCase useCase)
{
    Console.WriteLine("\n--- Registro de Nuevo Cliente ---");
    string fullName = ProductCliHelper.Prompt("Nombre completo: ", s => !string.IsNullOrWhiteSpace(s));
    string email = ProductCliHelper.Prompt("Correo electrónico: ", s => s.Contains('@') && s.Contains('.'));

    bool success = await useCase.ExecuteAsync(fullName, email);
    if (success)
    {
        Console.WriteLine("\n✔ Cliente registrado exitosamente.");
    }
    else
    {
        Console.WriteLine("\n⚠ Ya existe un cliente con ese correo electrónico.");
    }
}

async Task HandleListCustomers(IListCustomersUseCase useCase)
{
    var customers = await useCase.ExecuteAsync();
    var list = customers.ToList();

    if (!list.Any())
    {
        Console.WriteLine("\nNo hay clientes registrados aún.");
        return;
    }

    Console.WriteLine("""

    ┌────────┬──────────────────────┬──────────────────────────────┬──────────┐
    │   ID   │     Nombre           │         Correo               │ Activo   │
    ├────────┼──────────────────────┼──────────────────────────────┼──────────┤
    """);

    foreach (var c in list)
    {
        Console.WriteLine($"│ {c.CustomerId,-6} │ {c.FullName,-20} │ {c.Email,-28} │ {(c.IsActive ? "Sí" : "No"),-8} │");
    }

    Console.WriteLine("└────────┴──────────────────────┴──────────────────────────────┴──────────┘");
    Console.WriteLine($"Total de clientes registrados: {list.Count}");
}

async Task HandleLowStockAlert(ILowStockAlertUseCase useCase)
{
    int threshold = ProductCliHelper.PromptInt("Ingrese el umbral de stock bajo (ej. 5): ", min: 0);
    Console.WriteLine($"\n--- Alertas de Stock Bajo (Umbral: {threshold}) ---");
    
    bool found = false;
    await foreach (var p in useCase.ExecuteAsync(threshold))
    {
        found = true;
        Console.WriteLine($"ID: {p.ProductID,-4} | SKU: {p.SKU,-12} | {p.Name,-20} | Stock: {p.Stock}");
    }

    if (!found)
    {
        Console.WriteLine("No se encontraron productos con stock crítico.");
    }
}

async Task HandleFetchSalesByDate(IFetchSalesByFilterUseCase useCase)
{
    Console.Write("Ingrese Fecha de Inicio (dd/MM/yyyy): ");
    if (!DateTime.TryParseExact(Console.ReadLine(), "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime startDate))
    {
        Console.WriteLine("Formato de fecha inválido.");
        return;
    }

    Console.Write("Ingrese Fecha de Fin (dd/MM/yyyy): ");
    if (!DateTime.TryParseExact(Console.ReadLine(), "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime endDate))
    {
        Console.WriteLine("Formato de fecha inválido.");
        return;
    }

    if (startDate > endDate)
    {
        Console.WriteLine("La fecha de inicio no puede ser posterior a la de fin.");
        return;
    }

    var filter = new utmmarket.Core.Repositories.SaleFilter { StartDate = startDate, EndDate = endDate };
    var sales = await useCase.ExecuteAsync(filter);
    var list = sales.ToList();

    if (!list.Any())
    {
        Console.WriteLine("\nNo se encontraron ventas en el período indicado.");
        return;
    }

    Console.WriteLine("""

    ┌─────────────┬──────────────────────┬──────────────┐
    │    Folio    │        Fecha         │  Monto Total │
    ├─────────────┼──────────────────────┼──────────────┤
    """);

    foreach (var s in list)
    {
        Console.WriteLine($"│ {s.Folio,-11} │ {s.SaleDate,-20:g} │ {s.TotalSale,12:C} │");
    }

    Console.WriteLine("└─────────────┴──────────────────────┴──────────────┘");
    Console.WriteLine($"Total de ventas encontradas: {list.Count}");
}

async Task HandleCreateSale(ICreateSaleUseCase saleUseCase, IGetProductByIdUseCase productUseCase)
{
    Console.WriteLine("\n--- Nueva Venta (Transaccional) ---");
    string folio = "V-" + DateTime.Now.ToString("yyyyMMdd-HHmmss");
    Console.WriteLine($"Folio generado: {folio}");

    var sale = new Sale(0, folio);
    bool addingProducts = true;

    while (addingProducts)
    {
        int productId = ProductCliHelper.PromptInt("\nIngrese el ID del producto a añadir (0 para finalizar): ");
        if (productId == 0) break;

        var product = await productUseCase.ExecuteAsync(productId);
        if (product == null)
        {
            Console.WriteLine("⚠ Producto no encontrado.");
            continue;
        }

        Console.WriteLine($"Seleccionado: {product.Name} | Precio: {product.Price:C} | Stock Actual: {product.Stock}");
        
        if (product.Stock <= 0)
        {
            Console.WriteLine("⚠ Este producto no tiene existencias.");
            continue;
        }

        int quantity = ProductCliHelper.PromptInt($"Cantidad para {product.Name}: ", min: 1);
        
        if (quantity > product.Stock)
        {
            Console.WriteLine($"⚠ No puedes vender {quantity}, solo hay {product.Stock} disponibles.");
            continue;
        }

        sale.AddDetail(new SaleDetail(product, quantity));
        Console.WriteLine("✔ Producto añadido al carrito.");

        Console.Write("¿Desea añadir otro producto? (S/N): ");
        addingProducts = Console.ReadLine()?.Trim().ToUpper() == "S";
    }

    if (sale.Details.Count == 0)
    {
        Console.WriteLine("\nVenta cancelada: No se añadieron productos.");
        return;
    }

    Console.WriteLine($"""

    RESUMEN DE VENTA
    ----------------
    Folio:    {sale.Folio}
    Artículos: {sale.TotalItems}
    Total:     {sale.TotalSale:C}
    ----------------
    """);

    Console.Write("¿Confirmar registro de venta? (S/N): ");
    if (Console.ReadLine()?.Trim().ToUpper() == "S")
    {
        try 
        {
            sale.Status = SaleStatus.Completed;
            var savedSale = await saleUseCase.ExecuteAsync(sale);
            Console.WriteLine($"\n[ÉXITO] Venta {savedSale.Folio} registrada con ID: {savedSale.SaleID}");
            Console.WriteLine("Inventario actualizado correctamente en SQL Server.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n[ERROR] Falló el registro: {ex.Message}");
        }
    }
    else
    {
        Console.WriteLine("\nVenta cancelada por el usuario.");
    }
}
