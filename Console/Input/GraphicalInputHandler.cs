namespace Fsm.Console.Input;

/// <summary>
/// Concrete input handler for the graphical user interface. In this console
/// host there is no GUI event loop, so commands are still read from standard
/// input; in a real graphical front-end this would translate UI events
/// (button clicks, menu selections) into commands.
/// </summary>
public class GraphicalInputHandler : IUserInputHandler
{
    public string ReadCommand()
    {
        System.Console.Write("[graphical] command> ");
        return System.Console.ReadLine()?.Trim() ?? string.Empty;
    }
}
