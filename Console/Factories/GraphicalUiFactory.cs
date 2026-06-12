using Fsm.Console.Input;
using Fsm.Console.Rendering;

namespace Fsm.Console.Factories;

/// <summary>
/// Concrete factory that produces the graphical family of UI products:
/// a PlantUML renderer and a graphical input handler.
/// </summary>
public class GraphicalUiFactory : IUserInterfaceFactory
{
    public IDiagramRenderer CreateDiagramRenderer() => new GraphicalRenderer();

    public IUserInputHandler CreateInputHandler() => new GraphicalInputHandler();
}
