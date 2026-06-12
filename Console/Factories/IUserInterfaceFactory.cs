using Fsm.Console.Input;
using Fsm.Console.Rendering;

namespace Fsm.Console.Factories;

/// <summary>
/// Abstract Factory. Declares creation methods for a family of related
/// user-interface products (a renderer and an input handler) that belong
/// together. Concrete factories produce a matching console or graphical set.
/// </summary>
public interface IUserInterfaceFactory
{
    IDiagramRenderer CreateDiagramRenderer();
    IUserInputHandler CreateInputHandler();
}
