namespace Fsm.Model.Building;

public interface IFsmBuilder
{
    void Reset();
    void SetName(string name);
    void AddState(string id, string parentId, string name, string stateType);
    void AddTrigger(string id, string description);
    void AddAction(string id, string description, string actionType);
    void AddTransition(string id, string sourceId, string destinationId, string? triggerId, string? guard, string? effectId);
    Fsm Build();
}
