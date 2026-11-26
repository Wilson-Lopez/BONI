using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using Semana14.Data;

var builder = WebApplication.CreateBuilder(args);

// Busca un SQL Server disponible: el de appsettings.json o uno común en la PC
// (SQLEXPRESS, instancia por defecto o LocalDB).
var connectionString = DatabaseSetup.FindConnectionString(
    builder.Configuration.GetConnectionString("FacturacionConnection")!);

// Contexto de base de datos (SQL Server con autenticación de Windows)
builder.Services.AddDbContext<FacturacionContext>(options =>
    options.UseSqlServer(connectionString));

// JSON tolerante: acepta comas sobrantes (por ejemplo, al borrar una línea
// del ejemplo en Swagger) y comentarios.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.AllowTrailingCommas = true;
        options.JsonSerializerOptions.ReadCommentHandling = JsonCommentHandling.Skip;
    });

// Solo para la documentación de Swagger: los números se describen como "integer"
// (con "integer | string" la interfaz de Swagger marca el campo como vacío).
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.NumberHandling = JsonNumberHandling.Strict);

// Documento OpenAPI que usa Swagger para dibujar la interfaz
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, context, cancellationToken) =>
    {
        document.Info = new OpenApiInfo
        {
            Title = "Semana14 API - Code First Facturación",
            Version = "v1",
            Description = "Clientes, productos, facturas y detalles de factura " +
                          "(Entity Framework Core - Code First)."
        };
        return Task.CompletedTask;
    });
});

var app = builder.Build();

// Crea la base de datos y aplica las migraciones pendientes al iniciar.
// Así quien clone el proyecto no necesita ejecutar "dotnet ef database update".
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<FacturacionContext>();
    context.Database.Migrate();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    // Interfaz visual de Swagger en /swagger
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "Semana14 API v1");
        options.DocumentTitle = "Semana14 API - Code First";
        options.EnableTryItOutByDefault();
        options.DisplayRequestDuration();
    });

    // Abrir http://localhost:5214 lleva directo a Swagger
    app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
