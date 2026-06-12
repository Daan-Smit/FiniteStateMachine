namespace Fsm.Model.States;

public class CompoundState : State
{
    public List<State> Children { get; }
    
    public CompoundState(string id, string name, CompoundState? parent) : base(id, name, parent)
    {
        Children = new List<State>();
    }
    
    public void AddChild(State child)
    {
        Children.Add(child);
    }
    
    public override void Accept(IFsmVisitor visitor)
    {
        visitor.Visit(this);
    }
}
