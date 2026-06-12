namespace Fsm.Model.States;

public abstract class State : IFsmElement
{
    public string Id { get; }
    public string Name { get; }
    public CompoundState? Parent { get; }
    
    public State(string id, string name, CompoundState? parent)
    {
        Id = id;
        Name = name;
        Parent = parent;
    }

    public abstract void Accept(IFsmVisitor visitor);
}
