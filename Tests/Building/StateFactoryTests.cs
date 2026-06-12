using Fsm.Model.States;

namespace Tests.Building;

/// <summary>
/// Tests for <see cref="StateFactory"/>: it must create the concrete state
/// subtype that matches the textual state type, and reject unknown types.
/// </summary>
[TestFixture]
public class StateFactoryTests
{
    [TestCase("INITIAL", typeof(InitialState))]
    [TestCase("SIMPLE", typeof(SimpleState))]
    [TestCase("COMPOUND", typeof(CompoundState))]
    [TestCase("FINAL", typeof(FinalState))]
    public void Create_ReturnsSubtypeMatchingStateType(string stateType, Type expected)
    {
        State state = StateFactory.Create("id", "Name", stateType, parent: null);

        Assert.That(state, Is.TypeOf(expected));
    }

    [Test]
    public void Create_UnknownStateType_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(
            () => StateFactory.Create("id", "Name", "ROBOT", parent: null));
    }
}
