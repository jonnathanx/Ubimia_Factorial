using FactorialCore.Extensions;
using FactorialService.Middleware;
using System.Reflection;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Configurar Serilog
builder.Host.UseSerilog((context, configuration) => 
    configuration.ReadFrom.Configuration(context.Configuration));

// Agregar servicios de FactorialCore
builder.Services.AddFactorialServices();

// Agregar controladores
builder.Services.AddControllers();

// Configurar CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFactorialWeb", policy =>
    {
        policy.WithOrigins(
                "https://localhost:5002",
                "http://localhost:5003",
                "https://localhost:7002",
                "http://localhost:5000")
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });

    // Política permisiva para desarrollo
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Configurar Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Factorial API",
        Version = "v1",
        Description = "API REST para cálculo de factorial de números enteros (0-25)",
    });

    // Incluir comentarios XML en la documentación
    var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFilename);
    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }
});

var app = builder.Build();

// Middleware de manejo global de excepciones
app.UseGlobalExceptionHandler();

app.UseSerilogRequestLogging();

// Configurar pipeline HTTP
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Factorial API v1");        
    });
}

app.UseHttpsRedirection();

// Habilitar CORS (usar "AllowAll" para desarrollo, "AllowFactorialWeb" para producción)
app.UseCors("AllowAll");

app.UseAuthorization();

app.MapControllers();

app.Run();

// Exponer la clase Program para tests de integración
public partial class Program { }
