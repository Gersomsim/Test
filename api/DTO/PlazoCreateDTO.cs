using FluentValidation;

namespace API.DTO;

public class PlazoCreateDTO
{
  public int idCanal { get; set; }
  public int idPais { get; set; }
  public int idPeriodo { get; set; }
  public string codigoTipoCliente { get; set; }
  public int codigoTipoPromocion { get; set; }
}


public class PlazoCreateDTOValidator : AbstractValidator<PlazoCreateDTO>
{
  public PlazoCreateDTOValidator()
  {
    RuleFor(x => x.idCanal).GreaterThan(0).WithMessage("El idCanal es obligatorio");
    RuleFor(x => x.idPais).GreaterThan(0).WithMessage("El idPais es obligatorio");
    RuleFor(x => x.idPeriodo).GreaterThan(0).WithMessage("El idPeriodo es obligatorio");
    RuleFor(x => x.codigoTipoCliente).NotEmpty().WithMessage("El codigoTipoCliente es obligatorio");
    RuleFor(x => x.codigoTipoPromocion).GreaterThan(0).WithMessage("El codigoTipoPromocion es obligatorio");
  }
}