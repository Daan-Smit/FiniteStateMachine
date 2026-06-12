using Fsm.Model.States;

namespace Fsm.Model.Transitions;

public class Transition : IFsmElement
{
    public string Id { get; }
    public State Source { get; }
    public State Destination { get; }
    public Trigger? Trigger { get; }
    public string? Guard { get; }
    public Actions.Action? Effect { get; }

    public Transition(string id, State source, State destination, Trigger? trigger, string? guard, Actions.Action? effect)
    {
        Id = id;
        Source = source;
        Destination = destination;
        Trigger = trigger;
        Guard = guard;
        Effect = effect;
    }
    
    public void Accept(IFsmVisitor visitor)
    {
        visitor.Visit(this);
    }
}
