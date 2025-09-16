using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace API.Models;

public class Dato
{
  public int DatoId { get; set; }

  public int Pais { get; set; }
  
  public int Canal { get; set; }
  
  public int Promocion { get; set; }
  
  public string Cliente { get; set; }
  
  public string[] Familia { get; set; }
  
  public int Periodo { get; set; }
  
  public int[] Plazos { get; set; }
  
  public string[] Productos { get; set; }
  
  public string[] Sucursales { get; set; }
}
