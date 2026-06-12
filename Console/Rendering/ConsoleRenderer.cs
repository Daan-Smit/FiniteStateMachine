namespace Fsm.Console.Rendering;

/// <summary>
/// Concrete renderer (Abstract Factory product) that renders the FSM as
/// indented text and writes it to the console.
/// </summary>
public class ConsoleRenderer : IDiagramRenderer
{
    public void Render(Model.Fsm fsm)
    {
        var visitor = new TextRenderVisitor();

        foreach (var state in fsm.GetRootStates())
            state.Accept(visitor);

        foreach (var transition in fsm.GetTransitions())
            transition.Accept(visitor);

        System.Console.WriteLine($"=== {fsm.Name} ===");
        System.Console.WriteLine(visitor.GetResult());
    }

    public void RenderElement(Model.Fsm fsm, Model.IFsmElement element)
    {
        var visitor = new TextRenderVisitor();
        element.Accept(visitor);

        // For a state, also show the transitions touching it so the rendered
        // part is meaningful on its own (the state with its in/outgoing arrows).
        if (element is Model.States.State state)
            foreach (var transition in fsm.GetTransitions())
                if (transition.Source == state || transition.Destination == state)
                    transition.Accept(visitor);

        System.Console.WriteLine($"=== {fsm.Name} (part) ===");
        System.Console.WriteLine(visitor.GetResult());
    }
}
