using System.Text;
using Fsm.Model;
using Fsm.Model.States;
using Fsm.Model.Transitions;

namespace Fsm.Console.Rendering;

/// <summary>
/// Concrete visitor that renders the FSM as an indented plain-text tree.
/// Accumulates output and exposes it through <see cref="GetResult"/>.
/// </summary>
public class TextRenderVisitor : IFsmVisitor
{
    private readonly StringBuilder _builder = new();
    private int _indent;

    private string Pad => new(' ', _indent * 2);

    public void Visit(SimpleState s)
    {
        _builder.AppendLine($"{Pad}- {s.Name} (simple)");
        foreach (var action in s.Actions)
            _builder.AppendLine($"{Pad}    [{action.ActionType}] {action.Description}");
    }

    public void Visit(InitialState s)
    {
        _builder.AppendLine($"{Pad}- {s.Name} (initial)");
    }

    public void Visit(FinalState s)
    {
        _builder.AppendLine($"{Pad}- {s.Name} (final)");
    }

    public void Visit(CompoundState s)
    {
        _builder.AppendLine($"{Pad}+ {s.Name} (compound)");
        _indent++;
        foreach (var child in s.Children)
            child.Accept(this);
        _indent--;
    }

    public void Visit(Transition t)
    {
        var trigger = t.Trigger != null ? $" : {t.Trigger.Description}" : string.Empty;
        var guard = t.Guard != null ? $" [{t.Guard}]" : string.Empty;
        var effect = t.Effect != null ? $" / {t.Effect.Description}" : string.Empty;
        _builder.AppendLine($"{Pad}{t.Source.Name} --> {t.Destination.Name}{trigger}{guard}{effect}");
    }

    public string GetResult() => _builder.ToString();
}
