using Action = Fsm.Model.Actions.Action;
using Fsm.Model.States;
using Fsm.Model.Transitions;

namespace Fsm.Model;

public class Fsm
{
    public string Name { get; set; } = string.Empty;

    private readonly Dictionary<string, State> _states = new();
    private readonly List<Transition> _transitions = new();
    private readonly List<Trigger> _triggers = new();
    private readonly Dictionary<string, Action> _pendingActions = new();

    // --- Building up the model -------------------------------------------

    public void AddState(State state)
    {
        _states[state.Id] = state;
        state.Parent?.AddChild(state);
    }

    public void AddTrigger(Trigger trigger)
    {
        _triggers.Add(trigger);
    }

    public void AddAction(Action action)
    {
        if (action.ActionType == Actions.ActionType.TransitionAction)
        {
            _pendingActions[action.Id] = action;
            return;
        }

        State? state = _states.GetValueOrDefault(action.Id);
        if (state is SimpleState simpleState)
            simpleState.AddAction(action);
    }

    public void AddTransition(string id, string sourceId, string destinationId, string? triggerId, string? guard, string? effectId)
    {
        State source = _states[sourceId];
        State destination = _states[destinationId];
        Trigger? trigger = triggerId != null ? _triggers.FirstOrDefault(t => t.Id == triggerId) : null;
        Action? effect = effectId != null ? _pendingActions.GetValueOrDefault(effectId) : null;
        _transitions.Add(new Transition(id, source, destination, trigger, guard, effect));
    }

    // --- Querying the model ----------------------------------------------

    public State? FindState(string id)
    {
        return _states.GetValueOrDefault(id);
    }

    public List<State> GetRootStates()
    {
        return _states.Values.Where(s => s.Parent == null).ToList();
    }

    public State GetInitialState()
    {
        return _states.Values.First(s => s is InitialState);
    }

    /// <summary>Read-only view of all transitions, so callers can inspect but not mutate them.</summary>
    public IReadOnlyList<Transition> GetTransitions()
    {
        return _transitions;
    }

    /// <summary>Read-only view of every state at all nesting levels, not just the roots.</summary>
    public IReadOnlyCollection<State> GetAllStates()
    {
        return _states.Values;
    }
}
