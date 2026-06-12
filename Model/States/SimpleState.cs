namespace Fsm.Model.States;
using Action = Actions.Action;

public class SimpleState : State
{
    public List<Action> Actions { get; } = new();

    public SimpleState(string id, string name, CompoundState? parent) : base(id, name, parent) { }

    public void AddAction(Action action)
    {
        Actions.Add(action);
    }
    
    public override void Accept(IFsmVisitor visitor)
    {
        visitor.Visit(this);
    }
}
