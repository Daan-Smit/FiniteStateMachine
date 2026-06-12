using Action = Fsm.Model.Actions.Action;
using Fsm.Model.States;
using Fsm.Model.Transitions;

namespace Fsm.Model;

public class Fsm
{
    public string Name { get; set; } = string.Empty;
    private Dictionary<string, State> States { get; } = new();
    private List<Transition> Transitions { get; } = new();
    private List<Trigger> Triggers { get; } = new();
    private Dictionary<string, Action> _pendingActions { get; } = new();

    public State? FindState(string id)
    {
        return States.GetValueOrDefault(id);
    }
    
    public void AddAction(Actions.Action action)
    {
        if (action.ActionType == Actions.ActionType.TransitionAction)
        {
            _pendingActions[action.Id] = action;
            return;
        }
        State? state = States.GetValueOrDefault(action.Id);
        if (state is SimpleState simpleState)
            simpleState.AddAction(action);
    }

    public void AddTransition(string id, string sourceId, string destinationId, string? triggerId, string? guard, string? effectId)
    {
        State source = States[sourceId];
        State destination = States[destinationId];
        Trigger? trigger = triggerId != null ? Triggers.FirstOrDefault(t => t.Id == triggerId) : null;
        Action? effect = effectId != null ? _pendingActions.GetValueOrDefault(effectId) : null;
        Transitions.Add(new Transition(id, source, destination, trigger, guard, effect));
    }

    public void AddTrigger(Trigger trigger)
    {
        Triggers.Add(trigger);
    }

    public void AddState(State state)
    {
        States[state.Id] = state;
        state.Parent?.AddChild(state);
    }

    public List<State> GetRootStates()
    {
        return States.Values.Where(s => s.Parent == null).ToList();
    }
    
    public State GetInitialState()
    {
        return States.Values.First(s => s is InitialState);
    }

    /// <summary>
    /// Read-only view of all transitions. Used by the validators so they can
    /// inspect the diagram without being able to mutate the internal list.
    /// </summary>
    public IReadOnlyList<Transition> GetTransitions()
    {
        return Transitions;
    }

    /// <summary>
    /// Read-only view of every state in the machine (at all nesting levels),
    /// not just the root states.
    /// </summary>
    public IReadOnlyCollection<State> GetAllStates()
    {
        return States.Values;
    }
}
