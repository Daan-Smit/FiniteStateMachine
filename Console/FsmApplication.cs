using Fsm.Console.Factories;
using Fsm.Console.Input;
using Fsm.Console.Rendering;

namespace Fsm.Console;

/// <summary>
/// Client of the Abstract Factory. Holds a set of named UI factories and the
/// currently selected one, and uses it to create the renderer / input handler
/// without depending on any concrete UI implementation.
/// </summary>
public class FsmApplication
{
    private readonly Model.Fsm _fsm;
    private readonly IReadOnlyDictionary<string, IUserInterfaceFactory> _factories;
    private IUserInterfaceFactory _currentFactory;

    public FsmApplication(Model.Fsm fsm, IReadOnlyDictionary<string, IUserInterfaceFactory> factories)
    {
        if (factories.Count == 0)
            throw new ArgumentException("At least one UI factory is required.", nameof(factories));

        _fsm = fsm;
        _factories = factories;
        _currentFactory = factories.Values.First();
    }

    /// <summary>
    /// Switches the active user interface to the factory registered under
    /// <paramref name="key"/> (e.g. "console" or "graphical").
    /// </summary>
    public void SetUserInterface(string key)
    {
        if (!_factories.TryGetValue(key, out var factory))
            throw new ArgumentException($"Unknown user interface '{key}'.", nameof(key));

        _currentFactory = factory;
    }

    /// <summary>
    /// Renders the FSM using the renderer produced by the active factory.
    /// </summary>
    public void Render()
    {
        IDiagramRenderer renderer = _currentFactory.CreateDiagramRenderer();
        renderer.Render(_fsm);
    }

    /// <summary>
    /// Renders just one part of the diagram: the state with the given id
    /// (together with the transitions touching it) or the transition with that
    /// id. Lets the user select and draw a single element in isolation.
    /// </summary>
    public void RenderPart(string id)
    {
        Model.IFsmElement? element = _fsm.FindState(id);
        element ??= _fsm.GetTransitions().FirstOrDefault(t => t.Id == id);

        if (element == null)
        {
            System.Console.WriteLine($"No state or transition with id '{id}'.");
            return;
        }

        IDiagramRenderer renderer = _currentFactory.CreateDiagramRenderer();
        renderer.RenderElement(_fsm, element);
    }

    /// <summary>
    /// Simple interactive loop. Reads commands via the active factory's input
    /// handler and reacts to them. A command is a verb with an optional
    /// argument; only the verb is case-insensitive so state ids keep their case.
    /// </summary>
    public void Run()
    {
        IUserInputHandler input = _currentFactory.CreateInputHandler();
        PrintHelp();
        Render();

        while (true)
        {
            string raw = input.ReadCommand().Trim();
            string[] parts = raw.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
            string verb = parts.Length > 0 ? parts[0].ToLowerInvariant() : string.Empty;
            string argument = parts.Length > 1 ? parts[1].Trim() : string.Empty;

            switch (verb)
            {
                case "quit":
                case "exit":
                    return;
                case "render":
                    if (argument.Length == 0)
                        Render();
                    else
                        RenderPart(argument);
                    break;
                case "console":
                case "graphical":
                    SetUserInterface(verb);
                    input = _currentFactory.CreateInputHandler();
                    System.Console.WriteLine($"Switched to {verb} UI.");
                    Render();
                    break;
                case "help":
                    PrintHelp();
                    break;
                case "":
                    break;
                default:
                    System.Console.WriteLine($"Unknown command: '{verb}'.");
                    break;
            }
        }
    }

    private static void PrintHelp()
    {
        System.Console.WriteLine(
            "Commands: render | render <stateId|transitionId> | console | graphical | help | quit");
    }
}
