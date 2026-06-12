using Fsm.Model.Validation;

namespace Tests.Validation;

/// <summary>
/// Tests for <see cref="InitialFinalValidator"/>: initial states may not have
/// incoming transitions and final states may not have outgoing transitions.
/// </summary>
[TestFixture]
public class InitialFinalValidatorTests
{
    private static ValidationResult Validate(string file) =>
        new InitialFinalValidator().Validate(TestFsm.Load(file));

    [Test]
    public void Validate_InitialStateWithIncomingTransition_IsInvalid()
    {
        Assert.That(Validate(TestFsm.InvalidInitial).IsValid, Is.False);
    }

    [Test]
    public void Validate_FinalStateWithOutgoingTransition_IsInvalid()
    {
        Assert.That(Validate(TestFsm.InvalidFinal).IsValid, Is.False);
    }

    [Test]
    public void Validate_WellFormedInitialAndFinal_IsValid()
    {
        Assert.That(Validate(TestFsm.Lamp).IsValid, Is.True);
    }
}
