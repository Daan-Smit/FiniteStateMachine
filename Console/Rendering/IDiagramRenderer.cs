namespace Fsm.Console.Rendering;

/// <summary>
/// Abstract product of the Abstract Factory: knows how to render a complete
/// FSM diagram in a specific output format (console text, graphical, ...).
/// </summary>
public interface IDiagramRenderer
{
    /// <summary>Renders the complete FSM diagram.</summary>
    void Render(Model.Fsm fsm);

    /// <summary>
    /// Renders a single part of the diagram: one state (with the transitions
    /// touching it, and any substates if it is compound) or one transition.
    /// Enables the user to select and draw a portion of the model in isolation.
    /// </summary>
    void RenderElement(Model.Fsm fsm, Model.IFsmElement element);
}
