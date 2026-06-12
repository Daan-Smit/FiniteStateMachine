namespace Fsm.Console.Input;

/// <summary>
/// Concrete input handler that reads commands from the standard console input.
/// </summary>
public class ConsoleInputHandler : IUserInputHandler
{
    public string ReadCommand()
    {
        System.Console.Write("> ");
        return System.Console.ReadLine()?.Trim() ?? string.Empty;
    }
}
