using Fsm.Model.Validation;

namespace Tests.Validation;

/// <summary>
/// Tests for <see cref="CompoundTargetValidator"/>: a transition must target a
/// simple state inside a compound, not the compound state itself.
/// </summary>
[TestFixture]
public class CompoundTargetValidatorTests
{
    private static ValidationResult Validate(string file) =>
        new CompoundTargetValidator().Validate(TestFsm.Load(file));

    [Test]
    public void Validate_TransitionEndingOnCompoundState_IsInvalid()
    {
        Assert.That(Validate(TestFsm.InvalidCompound).IsValid, Is.False);
    }

    [Test]
    public void Validate_TransitionEndingOnSimpleStateInsideCompound_IsValid()
    {
        Assert.That(Validate(TestFsm.ValidCompound).IsValid, Is.True);
    }
}
