using FluentValidation;

namespace Monta.FinancialServices.Application.ChargingSessions.Commands;

public sealed class RegisterCompletedChargingSessionValidator : AbstractValidator<RegisterCompletedChargingSessionCommand>
{
    public RegisterCompletedChargingSessionValidator()
    {
        RuleFor(x => x.CpoId).NotEmpty();
        RuleFor(x => x.EvseId).NotEmpty();
        RuleFor(x => x.UserAccountId).NotEmpty();
        RuleFor(x => x.EnergyKwh).GreaterThan(0);
        RuleFor(x => x.PricePerKwh).GreaterThan(0);
        RuleFor(x => x.CompletedAtUtc).GreaterThan(x => x.StartedAtUtc);
    }
}
