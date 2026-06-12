namespace Fsm.Console.Input;

/// <summary>
/// Abstract product of the Abstract Factory: reads a command from the user
/// using an input mechanism specific to the active user interface.
/// </summary>
public interface IUserInputHandler
{
    string ReadCommand();
}
