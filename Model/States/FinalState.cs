namespace Fsm.Model.States;

public class FinalState : State
{
    public FinalState(string id, string name, CompoundState? parent) : base(id, name, parent) {}
    
    public override void Accept(IFsmVisitor visitor)
    {
        visitor.Visit(this);
    }
}
