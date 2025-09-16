using API;
using API.Filters;
using API.DTO;
using Microsoft.AspNetCore.Mvc;
using FluentValidation;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors();
builder.Services.AddSqlServer<APIContext>(builder.Configuration.GetConnectionString("db_sqlServer"));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddValidatorsFromAssemblyContaining<PlazoCreateDTOValidator>();
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    options.SerializerOptions.WriteIndented = true;
});

var app = builder.Build();

app.UseCors(corsBuilder =>
{
    corsBuilder.AllowAnyOrigin() // Permite cualquier origen
               .AllowAnyHeader() // Permite cualquier encabezado
               .AllowAnyMethod(); // Permite cualquier método HTTP
});

app.MapGet("/Test", () => {
  var response = new { version = "1.0.0", aplicacion = "ServicioDeCatalogosEstatus" };
  return response;
}).AddEndpointFilter<StandardResponseFilter>();

app.MapGet("/productos",([FromServices] APIContext dbContext )=>{
  var productos = dbContext.Datos.ToList();
  return productos;
}).AddEndpointFilter<StandardResponseFilter>();




app.MapPost("/plazos", async (
  [FromServices] APIContext dbContext,
  [FromBody] PlazoCreateDTO dto,
  IValidator<PlazoCreateDTO> validator
) =>
{
  var validationResult = await validator.ValidateAsync(dto);
  if (!validationResult.IsValid)
  { 
    var errors = validationResult.Errors.ToDictionary(
            e => e.PropertyName, 
            e => new string[] { e.ErrorMessage }
        );
    return (object)new { Errors = errors };
  }
    var result = await dbContext.Datos.Where(
      dato => 
      dato.Canal == dto.idCanal
      && dato.Pais == dto.idPais
      && dato.Periodo == dto.idPeriodo
      && dato.Cliente == dto.codigoTipoCliente
      && dato.Promocion == dto.codigoTipoPromocion
      ).FirstOrDefaultAsync();
    if (result == null )
    {
    return Results.BadRequest(new { error = "El plazo no existe" });
  }
  var plazos = result.Plazos.Select(v => new { plazo = v.ToString() }).ToList();
  return plazos;
})
.AddEndpointFilter<StandardResponseFilter>();


app.Run();
