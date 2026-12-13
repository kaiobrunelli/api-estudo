using System.Text.Json.Serialization;
using ApiEstudo.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddOpenApi();
builder.Services.AddSingleton<PedidoRepositorio>();

var app = builder.Build();

// Deixa o documento OpenAPI visível também no Azure (é só estudo).
app.MapOpenApi();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
