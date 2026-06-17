using System.Text;
using Fsm.Model;
using Fsm.Model.States;
using Fsm.Model.Transitions;

namespace Fsm.Console.Rendering;

/// <summary>
/// Concrete visitor that renders the FSM as PlantUML state-diagram source.
/// The resulting text can be pasted into any PlantUML viewer to produce an
/// actual diagram image. Exposed through <see cref="GetResult"/>.
/// </summary>
public class GraphicalRenderVisitor : IFsmVisitor
{
    private readonly StringBuilder _states = new();
    private readonly StringBuilder _transitions = new();
    private int _indent = 1;

    private string Pad => new(' ', _indent * 4);

    public void Visit(SimpleState s)
    {
        _states.AppendLine($"{Pad}state \"{s.Name}\" as {SafeId(s.Id)}");
        foreach (var action in s.Actions)
            _states.AppendLine($"{Pad}{SafeId(s.Id)} : {action.ActionType} / {action.Description}");
    }

    // Initial and final states are PlantUML's [*] pseudo-state, not named states,
    // so they emit nothing here; the connecting transition renders [*] (see NodeFor).
    public void Visit(InitialState s) { }

    public void Visit(FinalState s) { }

    public void Visit(CompoundState s)
    {
        _states.AppendLine($"{Pad}state \"{s.Name}\" as {SafeId(s.Id)} {{");
        _indent++;
        foreach (var child in s.Children)
            child.Accept(this);
        _indent--;
        _states.AppendLine($"{Pad}}}");
    }

    public void Visit(Transition t)
    {
        var label = new StringBuilder();
        if (t.Trigger != null) label.Append(t.Trigger.Description);
        if (t.Guard != null) label.Append($" [{t.Guard}]");
        if (t.Effect != null) label.Append($" / {t.Effect.Description}");

        var arrow = $"{Pad}{NodeFor(t.Source)} --> {NodeFor(t.Destination)}";
        if (label.Length > 0)
            arrow += $" : {label.ToString().Trim()}";
        _transitions.AppendLine(arrow);
    }

    /// <summary>Initial/final states map to the [*] pseudo-state; everything else to its safe id.</summary>
    private static string NodeFor(State state) =>
        state is InitialState or FinalState ? "[*]" : SafeId(state.Id);

    public string GetResult()
    {
        var sb = new StringBuilder();
        sb.AppendLine("@startuml");
        sb.Append(_states);
        sb.Append(_transitions);
        sb.AppendLine("@enduml");
        return sb.ToString();
    }

    private static string SafeId(string id) =>
        new(id.Select(c => char.IsLetterOrDigit(c) ? c : '_').ToArray());
}
