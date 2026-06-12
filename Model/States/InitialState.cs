namespace Fsm.Model.States;

public class InitialState : State
{
    public InitialState(string id, string name, CompoundState? parent) : base(id, name, parent) {}
    
    public override void Accept(IFsmVisitor visitor)
    {
        visitor.Visit(this);
    }
}
