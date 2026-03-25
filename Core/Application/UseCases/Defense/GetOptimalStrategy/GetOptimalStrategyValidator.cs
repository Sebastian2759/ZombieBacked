using FluentValidation;

namespace Application.UseCases.Defense.GetOptimalStrategy;

public class GetOptimalStrategyValidator : AbstractValidator<GetOptimalStrategyRequest>
{
    public GetOptimalStrategyValidator()
    {
        RuleFor(x => x.Bulletes)
            .GreaterThan(0).WithMessage("La cantidad de balas debe ser mayor a 0.");
        RuleFor(x => x.SecondsAvaliable)
            .GreaterThan(0).WithMessage("El tiempo disponible debe ser mayor a 0 segundos.");
    }
}
