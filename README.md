# Cálculo de factorial

Solución .NET 8 para cálculo de factorial con arquitectura limpia.
En matemáticas, el factorial de un número entero no negativo 'n', es el producto de la multiplicación de todos los números enteros positivos menores o iguales que 'n'.ejemplo:

5 = 5 * 4 * 3 * 2 * 1 = 120

## Descripción

Esta solución implementa una calculadora de factorial que expone la funcionalidad a través de:

1. FactorialCore: Es una biblioteca de clases (`.dll`) que contiene la lógica de negocio (servicios, estrategias de cálculo, validadores y modelos).
2. FactorialWeb, Interfaz Web (Razor Pages): Es una aplicación Razor Pages que referencia directamente a FactorialCore. No consume la API REST interna; en su lugar, utiliza el motor de cálculo directamente.
3. FactorialService, API REST (Web API): Es una Web API que también referencia a FactorialCore para exponer la misma lógica de cálculo mediante un endpoint HTTP REST.

## Estructura

Folder PATH listing
Volume serial number is 8078-5372
C:.
|   FactorialSolution.sln
|   README.md
|   
+---src
|   +---FactorialCore
|   |   |   FactorialCore.csproj
|   |   |                   
|   |   +---Services
|   |   |       FactorialService.cs
|   |   |       IFactorialService.cs
|   |   |       
|   |   +---Strategies
|   |   |       IFactorialStrategy.cs
|   |   |       IterativeFactorialStrategy.cs
|   |   |       
|   |   \---Validators
|   |           FactorialInputValidator.cs
|   |           
|   +---FactorialService
|   |   |   appsettings.json
|   |   |   FactorialService.csproj
|   |   |   FactorialService.http
|   |   |   Program.cs
|   |   |   
|   |   +---Controllers
|   |   |       FactorialController.cs
|   |   |       
|   |   +---Logs
|   |   |       
|   |   +---Middleware
|   |   |       GlobalExceptionHandlerMiddleware.cs
|   |   |       
|   |   +---Models
|   |         ApiErrorResponse.cs
|   |         FactorialResponse.cs
|   |          
|   |           
|   \---FactorialWeb
|       |   appsettings.json
|       |   Program.cs
|       |   
|       |                               
|       +---Logs
|       |       
|       +---Pages
|       |   |   Index.cshtml
|       |   |   Index.cshtml.cs
|       |   |   _ViewImports.cshtml
|       |   |   _ViewStart.cshtml
|       |   |   
|       |   \---Shared
|       |           _Layout.cshtml
|       |           _Layout.cshtml.css
|       |           _ValidationScriptsPartial.cshtml
|                       
\---tests
    +---FactorialCore.Tests
    |      FactorialCore.Tests.csproj
    |      FactorialServiceTests.cs
    |      FactorialStrategyTests.cs
    |      
    |                       
    \---FactorialService.Tests
        |   FactorialControllerIntegrationTests.cs
        |   FactorialService.Tests.csproj

## Cómo Ejecutar

### Prerrequisitos

- .NET 8 SDK

### Restaurar Dependencias

dotnet restore

### Ejecutar la API

cd src/FactorialService
dotnet run

La API estará disponible en: `https://localhost:5001`

### Ejecutar la Web

cd src/FactorialWeb
dotnet run

La Web estará disponible en: `https://localhost:5002`

### Ejecutar Tests
 
dotnet test
 

## Endpoints de la API

### Calcular Factorial
GET /api/factorial/{n}

Parámetros:

- n (int): Número entre 0 y 25

Respuesta Exitosa (200):

```json
{
  "success": true,
  "inputNumber": 5,
  "result": "120",
  "digitCount": 3
}
```

Respuesta de Error (400):

```json
{
  "statusCode": 400,
  "message": "Error de validación",
  "details": "El número no puede ser mayor a 25...",
  "traceId": "...",
  "timestamp": "2026-02-04T..."
}
```

### Información del Servicio

```
GET /api/factorial/info
```

##  Tests

La solución incluye:

- Tests Unitarios: Estrategias, validadores y servicios
- Tests de Integración: Endpoints de la API


## Configuración

### Límites

- **Mínimo**: 0 (0! = 1)
- **Máximo**: 25 (25! = 15,511,210,043,330,985,984,000,000 - 26 dígitos)

## Tecnologías

- .NET 8
- ASP.NET Core Web API
- ASP.NET Core Razor Pages
- xUnit (Testing)
- Swagger/OpenAPI