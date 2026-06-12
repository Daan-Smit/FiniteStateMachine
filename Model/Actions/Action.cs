namespace Fsm.Model.Actions;

public class Action
{
    public string Id { get; }
    public string Description { get; }
    public ActionType ActionType { get; }
    
    public Action(string id, string description, ActionType actionType)
    {
        Id = id;
        Description = description;
        ActionType = actionType;
    }
}
