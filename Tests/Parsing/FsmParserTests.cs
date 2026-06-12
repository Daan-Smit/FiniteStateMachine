using Fsm.Model.Building;
using Fsm.Model.Parsing;
using Fsm.Model.States;
using Fsm.Model.Transitions;
using ActionType = Fsm.Model.Actions.ActionType;
using FsmMachine = Fsm.Model.Fsm;

namespace Tests.Parsing;

/// <summary>
/// Tests for <see cref="FsmParser"/> and, indirectly, the builder/factory it
/// drives. They check that the text format from the assignment is translated
/// into the right object model and that malformed input is rejected clearly.
/// </summary>
[TestFixture]
public class FsmParserTests
{
    private static FsmMachine Parse(string text) => new FsmParser(new FsmBuilder()).ParseText(text);

    [Test]
    public void ParseText_AssignsCorrectStateSubtypePerType()
    {
        FsmMachine fsm = TestFsm.Load(TestFsm.Lamp);

        Assert.Multiple(() =>
        {
            Assert.That(fsm.FindState("initial"), Is.TypeOf<InitialState>());
            Assert.That(fsm.FindState("powered"), Is.TypeOf<CompoundState>());
            Assert.That(fsm.FindState("off"), Is.TypeOf<SimpleState>());
            Assert.That(fsm.FindState("final"), Is.TypeOf<FinalState>());
        });
    }

    [Test]
    public void ParseText_SimpleState_ReceivesItsEntryAndExitActions()
    {
        FsmMachine fsm = TestFsm.Load(TestFsm.Lamp);

        var on = (SimpleState)fsm.FindState("on")!;

        Assert.That(on.Actions.Select(a => a.ActionType),
            Is.EquivalentTo(new[] { ActionType.EntryAction, ActionType.ExitAction }));
    }

    [Test]
    public void ParseText_NestedCompoundStates_AreLinkedMoreThanOneLevelDeep()
    {
        // created -> inactive -> unverified is two nesting levels deep.
        FsmMachine fsm = TestFsm.Load(TestFsm.UserAccount);

        var created = (CompoundState)fsm.FindState("created")!;
        var inactive = (CompoundState)fsm.FindState("inactive")!;
        var unverified = (SimpleState)fsm.FindState("unverified")!;

        Assert.Multiple(() =>
        {
            Assert.That(created.Parent, Is.Null, "top-level compound has no parent");
            Assert.That(inactive.Parent, Is.SameAs(created));
            Assert.That(unverified.Parent, Is.SameAs(inactive));
            Assert.That(created.Children, Does.Contain(inactive));
        });
    }

    [Test]
    public void ParseText_TransitionWithTriggerAndGuard_PopulatesBothFields()
    {
        FsmMachine fsm = TestFsm.Load(TestFsm.Lamp);

        Transition t2 = fsm.GetTransitions().Single(t => t.Id == "t2");

        Assert.Multiple(() =>
        {
            Assert.That(t2.Trigger, Is.Not.Null);
            Assert.That(t2.Trigger!.Id, Is.EqualTo("push_switch"));
            Assert.That(t2.Guard, Is.EqualTo("time off > 10s"));
        });
    }

    [Test]
    public void ParseText_TransitionAction_IsLinkedToTransitionAsEffect()
    {
        FsmMachine fsm = TestFsm.Load(TestFsm.Lamp);

        Transition t2 = fsm.GetTransitions().Single(t => t.Id == "t2");

        Assert.That(t2.Effect, Is.Not.Null);
        Assert.That(t2.Effect!.Description, Is.EqualTo("reset off timer"));
    }

    [Test]
    public void ParseText_AutomaticTransition_HasNeitherTriggerNorGuard()
    {
        // t3 in invalid_deterministic3 is: state1 -> state4 "" (no trigger, empty guard).
        FsmMachine fsm = TestFsm.Load(TestFsm.InvalidDeterministic3);

        Transition t3 = fsm.GetTransitions().Single(t => t.Id == "t3");

        Assert.Multiple(() =>
        {
            Assert.That(t3.Trigger, Is.Null);
            Assert.That(t3.Guard, Is.Null);
        });
    }

    [Test]
    public void ParseText_CommentsAndBlankLines_AreIgnored()
    {
        string text =
            "# a diagram described with comments and blank lines\n" +
            "\n" +
            "STATE a _ \"A\" : INITIAL;\n" +
            "   # a comment-only line\n" +
            "STATE b _ \"B\" : SIMPLE;\n";

        FsmMachine fsm = Parse(text);

        Assert.That(fsm.GetAllStates(), Has.Count.EqualTo(2));
    }

    [Test]
    public void ParseText_DefinitionWithoutSemicolon_ThrowsWithLineNumber()
    {
        string text = "STATE a _ \"A\" : INITIAL\n"; // missing terminating ';'

        var ex = Assert.Throws<FsmParseException>(() => Parse(text));
        Assert.That(ex!.LineNumber, Is.EqualTo(1));
    }

    [Test]
    public void ParseText_UnknownKeyword_ThrowsFsmParseException()
    {
        string text = "ROBOT a _ \"A\" : INITIAL;\n";

        Assert.Throws<FsmParseException>(() => Parse(text));
    }

    [Test]
    public void ParseText_StateNameNotQuoted_ThrowsFsmParseException()
    {
        string text = "STATE a _ A : INITIAL;\n"; // name must be inside double quotes

        Assert.Throws<FsmParseException>(() => Parse(text));
    }
}
