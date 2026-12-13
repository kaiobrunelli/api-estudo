using System.Text.Json.Serialization;
using ApiEstudo.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddOpenApi();
builder.Services.AddSingleton<PedidoRepositorio>();

var app = builder.Build();

// O .NET 10 gera o documento OpenAPI em /openapi/v1.json (AddOpenApi/MapOpenApi).
// O Swagger UI é só a tela que lê esse documento, em /swagger.
// Ficam ligados também no Azure porque é um projeto de estudo.
app.MapOpenApi();
app.UseSwaggerUI(o =>
{
    o.SwaggerEndpoint("/openapi/v1.json", "ApiEstudo v1");
    o.DocumentTitle = "ApiEstudo";
});

// Abrir o endereço raiz leva direto para o Swagger.
app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
