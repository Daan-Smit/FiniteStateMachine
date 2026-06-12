namespace Fsm.Console.Rendering;

/// <summary>
/// Concrete renderer (Abstract Factory product) that renders the FSM as a
/// PlantUML state diagram. The generated source is written to the console and
/// can be pasted into any PlantUML viewer to obtain an actual diagram image.
/// </summary>
public class GraphicalRenderer : IDiagramRenderer
{
    public void Render(Model.Fsm fsm)
    {
        var visitor = new GraphicalRenderVisitor();

        foreach (var state in fsm.GetRootStates())
            state.Accept(visitor);

        foreach (var transition in fsm.GetTransitions())
            transition.Accept(visitor);

        System.Console.WriteLine($"PlantUML diagram for '{fsm.Name}':");
        System.Console.WriteLine("(paste into https://www.plantuml.com/plantuml to view as image)");
        System.Console.WriteLine();
        System.Console.WriteLine(visitor.GetResult());
    }

    public void RenderElement(Model.Fsm fsm, Model.IFsmElement element)
    {
        var visitor = new GraphicalRenderVisitor();
        element.Accept(visitor);

        // For a state, also include the transitions touching it (and any
        // substates, handled by the visitor itself for a compound state).
        if (element is Model.States.State state)
            foreach (var transition in fsm.GetTransitions())
                if (transition.Source == state || transition.Destination == state)
                    transition.Accept(visitor);

        System.Console.WriteLine($"PlantUML diagram for part of '{fsm.Name}':");
        System.Console.WriteLine();
        System.Console.WriteLine(visitor.GetResult());
    }
}
