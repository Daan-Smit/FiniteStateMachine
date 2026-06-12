namespace Fsm.Model.States;

public class StateFactory
{
    public static State Create(string id, string name, string stateType, CompoundState? parent)
    {
        return stateType.ToUpper() switch
        {
            "INITIAL"  => new InitialState(id, name, parent),
            "FINAL"    => new FinalState(id, name, parent),
            "COMPOUND" => new CompoundState(id, name, parent),
            "SIMPLE"   => new SimpleState(id, name, parent),
            _          => throw new ArgumentException($"Unknown state type: {stateType}")
        };
    }
}
