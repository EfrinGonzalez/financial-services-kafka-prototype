using FluentAssertions;
using Monta.FinancialServices.Application.ChargingSessions.Commands;

namespace Monta.FinancialServices.UnitTests.ChargingSessions;

public class RegisterCompletedChargingSessionValidatorTests
{
    [Fact]
    public void Should_Fail_When_CompletedBeforeStart()
    {
        var validator = new RegisterCompletedChargingSessionValidator();
        var cmd = new RegisterCompletedChargingSessionCommand("cpo", "evse", "user", 10, 0.4m, DateTimeOffset.UtcNow, DateTimeOffset.UtcNow.AddMinutes(-1), null);

        var result = validator.Validate(cmd);

        result.IsValid.Should().BeFalse();
    }
}
