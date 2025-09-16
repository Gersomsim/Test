namespace API.Filters;

public class APIResponse<T>
{
  public string Codigo { get; set; } = string.Empty;
  public string Mensaje { get; set; } = string.Empty;
  public string Folio { get; set; } = string.Empty;
  public T? Respuesta { get; set; }

  public APIResponse()
  {
    var partialFolio = Random.Shared.Next(1000, 9999);
    Codigo = string.Empty;
    Mensaje = string.Empty;
    Folio = $"{partialFolio}-{DateTime.Now.ToString("yyyyMMddhhmmssffff")}";
    Respuesta = default;
  }
}

public class StandardResponseFilter : IEndpointFilter
{
  public async ValueTask<object> InvokeAsync(
         EndpointFilterInvocationContext context,
         EndpointFilterDelegate next)
  {
    try
    {
      // Ejecutar el endpoint
      var result = await next(context);

      // Si ya es APIResponse o un IResult, no hacer nada
      if (result is APIResponse<object> || result is IResult)
      {
        return result;
      }

      // Generar folio único
      var partialFolio = Random.Shared.Next(1000, 9999);
      var folio = $"{partialFolio}-{DateTime.Now:yyyyMMddhhmmssffff}";

      // Determinar el tipo de respuesta basado en el resultado
      return result switch
      {
        null => Results.Ok(new APIResponse<object>
        {
          Codigo = "200.CobranzaCredito-Credito-Tasas-Mercadeo-Notificaciones",
          Mensaje = "No content",
          Folio = folio,
          Respuesta = null
        }),
        var obj when HasErrorProperty(obj) => Results.NotFound(new APIResponse<object>
        {
            Codigo = "404.CobranzaCredito-Credito-Tasas-Mercadeo-Notificaciones",
            Mensaje = "Resource not found",
            Folio = folio,
            Respuesta = obj
        }),
        _ => Results.Ok(new APIResponse<object>
        {
          Codigo = "200.CobranzaCredito-Credito-Tasas-Mercadeo-Notificaciones",
          Mensaje = "Request successful",
          Folio = folio,
          Respuesta = result
        })
      };
    }
    catch (Exception ex)
    {
      // Generar folio único para el error
      var partialFolio = Random.Shared.Next(1000, 9999);
      var folio = $"{partialFolio}-{DateTime.Now:yyyyMMddhhmmssffff}";

      var errorResponse = new APIResponse<object>
      {
        Codigo = "500.CobranzaCredito-Credito-Tasas-Mercadeo-Notificaciones",
        Mensaje = $"Error: {ex.Message}",
        Folio = folio,
        Respuesta = null
      };

      return Results.BadRequest(errorResponse);
    }
  }
  private static bool HasErrorProperty(object obj)
{
    var properties = obj.GetType().GetProperties();
    return properties.Any(p => p.Name.Equals("error", StringComparison.OrdinalIgnoreCase));
}
}
  






