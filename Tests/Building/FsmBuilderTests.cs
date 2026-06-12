using Fsm.Model.Building;
using Fsm.Model.States;
using FsmMachine = Fsm.Model.Fsm;

namespace Tests.Building;

/// <summary>
/// Tests for <see cref="FsmBuilder"/>: it must wire child states to their
/// compound parent and start fresh after <see cref="FsmBuilder.Reset"/>.
/// </summary>
[TestFixture]
public class FsmBuilderTests
{
    [Test]
    public void AddState_WithCompoundParent_RegistersChildOnThatParent()
    {
        var builder = new FsmBuilder();
        builder.Reset();
        builder.AddState("p", "_", "Parent", "COMPOUND");
        builder.AddState("c", "p", "Child", "SIMPLE");

        FsmMachine fsm = builder.Build();
        var parent = (CompoundState)fsm.FindState("p")!;
        var child = (SimpleState)fsm.FindState("c")!;

        Assert.Multiple(() =>
        {
            Assert.That(child.Parent, Is.SameAs(parent));
            Assert.That(parent.Children, Does.Contain(child));
        });
    }

    [Test]
    public void Reset_DiscardsPreviouslyAddedStates()
    {
        var builder = new FsmBuilder();
        builder.AddState("a", "_", "A", "SIMPLE");
        builder.Reset();

        Assert.That(builder.Build().GetAllStates(), Is.Empty);
    }
}
