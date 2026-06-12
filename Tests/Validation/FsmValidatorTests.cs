using Fsm.Model.Validation;

namespace Tests.Validation;

/// <summary>
/// Tests for <see cref="FsmValidator"/>, which runs the full set of validators
/// and aggregates their errors into a single result.
/// </summary>
[TestFixture]
public class FsmValidatorTests
{
    private static FsmValidator AllValidators() => new(new IValidator[]
    {
        new InitialFinalValidator(),
        new DeterminismValidator(),
        new CompoundTargetValidator(),
    });

    [Test]
    public void ValidateAll_ValidLampDiagram_HasNoErrors()
    {
        ValidationResult result = AllValidators().ValidateAll(TestFsm.Load(TestFsm.Lamp));

        Assert.Multiple(() =>
        {
            Assert.That(result.IsValid, Is.True);
            Assert.That(result.GetErrors(), Is.Empty);
        });
    }

    [Test]
    public void ValidateAll_NestedCompoundUserAccount_IsValid()
    {
        ValidationResult result = AllValidators().ValidateAll(TestFsm.Load(TestFsm.UserAccount));

        Assert.That(result.IsValid, Is.True);
    }

    [Test]
    public void ValidateAll_InvalidDiagram_ReportsAtLeastOneError()
    {
        ValidationResult result = AllValidators().ValidateAll(TestFsm.Load(TestFsm.InvalidCompound));

        Assert.Multiple(() =>
        {
            Assert.That(result.IsValid, Is.False);
            Assert.That(result.GetErrors(), Is.Not.Empty);
        });
    }
}
