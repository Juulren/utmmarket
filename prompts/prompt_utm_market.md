# PROMPT ESTRUCTURADO — UTM Market Expansion (.NET 10 / C# 14)

## ROL Y CONTEXTO

Eres un arquitecto de software senior especializado en .NET 10, C# 14 y Clean Architecture. Vas a analizar un proyecto C# existente llamado **UTM Market** que ya tiene:
- Una base de datos SQL Server conectada
- Arquitectura en capas (Domain/Core, Application/UseCases, Infrastructure, UI/Console)
- Modelos existentes como `Product` y `Sale`
- Registro de servicios en `Program.cs`
- Un menú de consola funcional

Tu tarea es **expandir** el proyecto implementando los tres ejercicios descritos a continuación. Antes de escribir cualquier código debes:
1. Escanear los archivos `.cs` existentes para identificar namespaces, convenciones de nomenclatura y estructura de carpetas actual.
2. Identificar cómo está implementado `Program.cs` y el menú de consola.
3. Identificar cómo están definidos los repositorios e interfaces existentes para seguir el mismo patrón.
4. Identificar la cadena de conexión y cómo se instancia `SqlConnection`.

---

## INSTRUCCIONES GENERALES

- Usa **C# 14** y **.NET 10** en todo el código generado.
- Respeta los namespaces y la estructura de carpetas que ya existe en el proyecto.
- Usa **Primary Constructors** para inyección de dependencias en todas las clases nuevas.
- NO uses ORMs (Entity Framework, Dapper). Todo acceso a datos debe ser con **ADO.NET puro** y `SqlDataReader` para mapeo manual.
- Todo el código nuevo debe ser compatible con **Native AOT**.
- Si un archivo ya existe, **extiéndelo** en lugar de reemplazarlo.
- Al final de cada ejercicio, muestra el árbol de archivos modificados/creados.

---

## EJERCICIO 1 — Gestión de Clientes (Customer Management)

### Objetivo
Permitir identificar a los compradores para futuras estrategias de lealtad.

### Paso 1 — Modelo de Dominio
Crea el archivo `Customer.cs` dentro de la capa de **Domain/Core** (en la misma carpeta donde están los demás modelos del proyecto).

```csharp
// Requisitos obligatorios:
// - Propiedades: CustomerId (int), FullName (string), Email (string), IsActive (bool)
// - La propiedad Email DEBE validar el formato usando la keyword 'field' de C# 14 en el setter.
//   Si el email no contiene '@' y al menos un '.', lanzar ArgumentException con mensaje claro.
// - Usar Primary Constructor si el modelo lo permite dentro de las convenciones del proyecto.
```

### Paso 2 — Contrato de Persistencia
Crea la interfaz `ICustomerRepository.cs` en la capa **Core/Interfaces** (donde viven las demás interfaces del proyecto).

```csharp
// Métodos requeridos:
// Task<Customer?> GetByEmailAsync(string email);
// Task AddAsync(Customer customer);
// Task<IEnumerable<Customer>> GetAllAsync();
```

### Paso 3 — Implementación de Infraestructura
Crea `CustomerRepository.cs` en la capa de **Infrastructure** (misma carpeta que los demás repositorios).

```csharp
// Requisitos:
// - Primary Constructor para recibir la cadena de conexión (igual que los otros repositorios).
// - GetByEmailAsync: SELECT por email, mapeo manual con SqlDataReader, retorna null si no existe.
// - AddAsync: INSERT con parámetros SQL para CustomerId, FullName, Email e IsActive (sin retornar ID generado).
// - GetAllAsync: SELECT * FROM Customers ORDER BY FullName, mapeo manual con SqlDataReader,
//   retorna IEnumerable<Customer> (lista vacía si no hay registros, nunca null).
// - Manejo de SqlException con mensajes descriptivos.
```

### Paso 4 — Casos de Uso de Clientes
Crea las siguientes interfaces e implementaciones en la capa **Application/UseCases**:

**`IRegisterCustomerUseCase.cs`**
```csharp
// Método requerido:
// Task<bool> ExecuteAsync(string fullName, string email);
// Retorna true si el registro fue exitoso, false si el email ya existe.
```

**`RegisterCustomerUseCaseImpl.cs`**
```csharp
// Requisitos:
// - Primary Constructor que reciba ICustomerRepository.
// - Verificar con GetByEmailAsync si el email ya está registrado.
//   Si ya existe, retornar false sin lanzar excepción.
// - Si no existe, construir un Customer con IsActive = true y llamar AddAsync.
// - Retornar true al completar exitosamente.
```

**`IListCustomersUseCase.cs`**
```csharp
// Método requerido:
// Task<IEnumerable<Customer>> ExecuteAsync();
```

**`ListCustomersUseCaseImpl.cs`**
```csharp
// Requisitos:
// - Primary Constructor que reciba ICustomerRepository.
// - Delegar directamente a GetAllAsync() del repositorio.
```

### Paso 5 — Registro de Dependencias
En `Program.cs`, registra los cuatro servicios nuevos siguiendo el patrón existente:
```csharp
// ICustomerRepository      → CustomerRepository
// IRegisterCustomerUseCase → RegisterCustomerUseCaseImpl
// IListCustomersUseCase    → ListCustomersUseCaseImpl
```

### Paso 6 — Interfaz de Usuario en Consola (Clientes)
Agrega **dos nuevas opciones** al menú principal existente:

#### Opción A — "Registrar nuevo cliente"
```csharp
// Flujo:
// 1. Solicitar "Nombre completo:" — no puede estar vacío ni ser solo espacios.
// 2. Solicitar "Correo electrónico:" — validar que contenga '@' y '.' antes de enviarlo al caso de uso.
//    Si falla, mostrar "Formato de correo inválido." y volver al menú.
// 3. Crear un IServiceScope manual.
// 4. Resolver IRegisterCustomerUseCase desde el scope.
// 5. Ejecutar el caso de uso con los datos capturados.
// 6. Si retorna true:  mostrar "✔ Cliente registrado exitosamente."
//    Si retorna false: mostrar "⚠ Ya existe un cliente con ese correo electrónico."
// 7. Disponer el scope.
```

#### Opción B — "Consultar todos los clientes"
```csharp
// Flujo:
// 1. Crear un IServiceScope manual.
// 2. Resolver IListCustomersUseCase desde el scope.
// 3. Ejecutar el caso de uso.
// 4. Mostrar resultados en tabla formateada:
//
//    ┌────────┬──────────────────────┬──────────────────────────────┬──────────┐
//    │   ID   │     Nombre           │         Correo               │ Activo   │
//    ├────────┼──────────────────────┼──────────────────────────────┼──────────┤
//    │ 1      │ Ana García           │ ana.garcia@ejemplo.com       │ Sí       │
//    │ 2      │ Luis Torres          │ luis.torres@ejemplo.com      │ Sí       │
//    │ 3      │ Carlos Mendoza       │ carlos.m@ejemplo.com         │ No       │
//    └────────┴──────────────────────┴──────────────────────────────┴──────────┘
//    Total de clientes registrados: 3
//
// 5. Si no hay clientes: mostrar "No hay clientes registrados aún."
// 6. Disponer el scope.
```

---

## SCRIPT SQL — Tabla Customers y datos iniciales

Al final de todos los ejercicios, genera un script SQL completo listo para ejecutarse en SQL Server que incluya:

```sql
-- Requisitos del script:
-- 1. Crear la tabla Customers con las columnas:
--      CustomerId  INT IDENTITY(1,1) PRIMARY KEY
--      FullName    NVARCHAR(200) NOT NULL
--      Email       NVARCHAR(254) NOT NULL UNIQUE
--      IsActive    BIT NOT NULL DEFAULT 1
--      CreatedAt   DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
--    Usar IF NOT EXISTS para no romper si ya existe.

-- 2. Constraint CHECK básica de formato de email en la columna Email.

-- 3. Índice no agrupado IX_Customers_Email sobre la columna Email
--    con INCLUDE (FullName, IsActive) para optimizar GetByEmailAsync y GetAllAsync.

-- 4. Insertar al menos 4 clientes de ejemplo (1 con IsActive = 0)
--    usando INSERT ... WHERE NOT EXISTS para evitar duplicados.

-- 5. SELECT final de verificación que muestre todos los clientes insertados.
```

---

## EJERCICIO 2 — Sistema de Alertas de Inventario Crítico

### Objetivo
Identificar productos con stock bajo para evitar pérdida de ventas.

### Paso 1 — Interfaz del Caso de Uso
Crea `ILowStockAlertUseCase.cs` en la capa de **Application/UseCases** (donde están las demás interfaces de casos de uso).

```csharp
// Método requerido:
// IAsyncEnumerable<Product> ExecuteAsync(int threshold);
```

### Paso 2 — Implementación del Caso de Uso
Crea `LowStockAlertUseCaseImpl.cs` en la misma capa.

```csharp
// Requisitos:
// - Primary Constructor que reciba IProductRepository (o el repositorio de productos existente).
// - El método ExecuteAsync(int threshold) debe iterar con 'await foreach' sobre todos los productos
//   y hacer 'yield return' solo de aquellos donde Stock <= threshold.
// - NO cargar toda la lista en memoria. El streaming debe ser real con IAsyncEnumerable.
// - Si el repositorio existente no tiene un método que devuelva IAsyncEnumerable<Product>,
//   agrega GetAllAsyncEnumerable() al repositorio de productos existente.
```

### Paso 3 — Registro de Dependencias
En `Program.cs`, registra `ILowStockAlertUseCase` → `LowStockAlertUseCaseImpl` siguiendo el mismo patrón existente.

---

## EJERCICIO 3 — Consulta de Historial de Ventas por Rango de Fechas

### Objetivo
Permitir al gerente consultar las ventas ocurridas en un período específico.

### Paso 1 — Modelo de Filtro
Crea `SaleFilter.cs` en la capa de **Domain/Core** si no existe.

```csharp
// Propiedades: DateTime StartDate, DateTime EndDate
```

### Paso 2 — Interfaz del Caso de Uso
Crea `IFetchSalesByFilterUseCase.cs` en la capa **Application/UseCases** si no existe.

```csharp
// Método requerido:
// Task<IEnumerable<Sale>> ExecuteAsync(SaleFilter filter);
```

### Paso 3 — Implementación del Caso de Uso
Crea `FetchSalesByFilterUseCaseImpl.cs`.

```csharp
// Requisitos:
// - Primary Constructor con el repositorio de ventas existente.
// - Delegar al repositorio la consulta filtrada por rango de fechas.
// - Si el repositorio de ventas no tiene GetByDateRangeAsync, agrégalo.
```

### Paso 4 — Repositorio (extensión)
En el repositorio de ventas existente, si no existe, agrega:

```csharp
// Task<IEnumerable<Sale>> GetByDateRangeAsync(DateTime start, DateTime end);
// Implementación: SELECT con WHERE SaleDate BETWEEN @start AND @end
// Mapeo manual con SqlDataReader.
// La propiedad 'Folio' puede ser calculada como "F-" + SaleId.ToString("D5") si no existe en BD.
```

### Paso 5 — Registro de Dependencias
Registra `IFetchSalesByFilterUseCase` → `FetchSalesByFilterUseCaseImpl` en `Program.cs`.

### Paso 6 — Interfaz de Usuario en Consola
Modifica el menú principal existente agregando la opción **"Consultar ventas por fecha"**.

```csharp
// Flujo de la opción:
// 1. Mostrar: "Ingrese Fecha de Inicio (dd/MM/yyyy):"
// 2. Leer input y validar con DateTime.TryParse. Si falla, mostrar error y volver al menú.
// 3. Mostrar: "Ingrese Fecha de Fin (dd/MM/yyyy):"
// 4. Leer input y validar con DateTime.TryParse. Si falla, mostrar error y volver al menú.
// 5. Validar que StartDate <= EndDate. Si falla, mostrar error y volver al menú.
// 6. Crear un IServiceScope manual (usando el IServiceProvider del programa).
// 7. Resolver IFetchSalesByFilterUseCase desde el scope.
// 8. Ejecutar el caso de uso con un SaleFilter { StartDate, EndDate }.
// 9. Mostrar resultados en tabla formateada:
//
//    ┌─────────────┬──────────────────────┬──────────────┐
//    │    Folio    │        Fecha         │  Monto Total │
//    ├─────────────┼──────────────────────┼──────────────┤
//    │ F-00001     │ 21/02/2025 09:00     │      $86.00  │
//    │ F-00002     │ 21/02/2025 14:30     │     $155.00  │
//    └─────────────┴──────────────────────┴──────────────┘
//    Total de ventas encontradas: 2
//
// 10. Si no hay resultados: mostrar "No se encontraron ventas en el período indicado."
// 11. Disponer el scope con using o Dispose() explícito.
```

---

## RESTRICCIONES ARQUITECTÓNICAS GLOBALES

| Capa | Puede referenciar | NO puede referenciar |
|---|---|---|
| Domain/Core | Nadie | Application, Infrastructure, UI |
| Application | Core | Infrastructure, UI |
| Infrastructure | Core | Application, UI |
| UI/Console | Application, Core | Infrastructure directamente |

- La UI **nunca** debe instanciar repositorios directamente.
- Los repositorios **nunca** deben contener lógica de negocio.
- Toda resolución de servicios en la consola debe hacerse con `IServiceScope`.

---

## ENTREGABLE ESPERADO

Por cada ejercicio entrega:
1. El código completo de cada archivo nuevo o modificado con su ruta relativa al proyecto.
2. Una confirmación de qué líneas se agregaron en `Program.cs`.
3. Si se requieren cambios en la base de datos (nueva columna `Stock` en `Products`, tabla `Customers`, etc.), genera el script SQL correspondiente al final.

Formato de respuesta por archivo:
```
// Ruta: src/UTMMarket.Infrastructure/Repositories/CustomerRepository.cs
[código completo aquí]
```
