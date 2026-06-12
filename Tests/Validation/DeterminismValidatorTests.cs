using Fsm.Model.Validation;

namespace Tests.Validation;

/// <summary>
/// Tests for <see cref="DeterminismValidator"/>, using the deterministic /
/// non-deterministic example diagrams supplied with the assignment.
/// </summary>
[TestFixture]
public class DeterminismValidatorTests
{
    private static ValidationResult Validate(string file) =>
        new DeterminismValidator().Validate(TestFsm.Load(file));

    [Test]
    public void Validate_TriggersAndGuardsMakeEveryTransitionUnique_IsValid()
    {
        Assert.That(Validate(TestFsm.ValidDeterministic).IsValid, Is.True);
    }

    [Test]
    public void Validate_SameTriggerWithoutGuards_IsNonDeterministic()
    {
        Assert.That(Validate(TestFsm.InvalidDeterministic1).IsValid, Is.False);
    }

    [Test]
    public void Validate_SameTriggerAndSameGuard_IsNonDeterministic()
    {
        Assert.That(Validate(TestFsm.InvalidDeterministic2).IsValid, Is.False);
    }

    [Test]
    public void Validate_AutomaticTransitionNextToTriggeredOnes_IsNonDeterministic()
    {
        Assert.That(Validate(TestFsm.InvalidDeterministic3).IsValid, Is.False);
    }
}
