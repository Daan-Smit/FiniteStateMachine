using Fsm.Model.Actions;
using Fsm.Model.States;
using Fsm.Model.Transitions;
using Action = Fsm.Model.Actions.Action;

namespace Fsm.Model.Building;

public class FsmBuilder : IFsmBuilder
{
    // Marker used in the file format to indicate a state has no parent.
    private const string NoParent = "_";

    private Fsm _fsm = new Fsm();

    public void Reset()
    {
        _fsm = new Fsm();
    }

    public void SetName(string name)
    {
        _fsm.Name = name;
    }

    public void AddState(string id, string parentId, string name, string stateType)
    {
        CompoundState? parent = parentId == NoParent ? null : (CompoundState?)_fsm.FindState(parentId);
        State state = StateFactory.Create(id, name, stateType, parent);
        _fsm.AddState(state);
    }

    public void AddTrigger(string id, string description)
    {
        _fsm.AddTrigger(new Trigger(id, description));
    }

    public void AddAction(string id, string description, string actionType)
    {
        ActionType type = actionType.ToUpper() switch
        {
            "ENTRY_ACTION"      => ActionType.EntryAction,
            "DO_ACTION"         => ActionType.DoAction,
            "EXIT_ACTION"       => ActionType.ExitAction,
            "TRANSITION_ACTION" => ActionType.TransitionAction,
            _                   => throw new ArgumentException($"Unknown action type: {actionType}")
        };

        _fsm.AddAction(new Action(id, description, type));
    }

    public void AddTransition(string id, string sourceId, string destinationId, string? triggerId, string? guard, string? effectId)
    {
        _fsm.AddTransition(id, sourceId, destinationId, triggerId, guard, effectId);
    }

    public Fsm Build()
    {
        return _fsm;
    }
}
