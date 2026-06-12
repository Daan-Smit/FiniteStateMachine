using Fsm.Console.Input;
using Fsm.Console.Rendering;

namespace Fsm.Console.Factories;

/// <summary>
/// Concrete factory that produces the console family of UI products:
/// a text renderer and a console input handler.
/// </summary>
public class ConsoleUiFactory : IUserInterfaceFactory
{
    public IDiagramRenderer CreateDiagramRenderer() => new ConsoleRenderer();

    public IUserInputHandler CreateInputHandler() => new ConsoleInputHandler();
}
