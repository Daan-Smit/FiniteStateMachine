using Fsm.Model.States;
using Fsm.Model.Transitions;

namespace Fsm.Model.Validation;

public class InitialFinalValidator : IValidator
{
    public ValidationResult Validate(Fsm fsm)
    {
        var result = new ValidationResult();
        IReadOnlyList<Transition> transitions = fsm.GetTransitions();

        foreach (State state in fsm.GetAllStates())
        {
            if (state is InitialState && transitions.Any(t => t.Destination == state))
                result.AddError(
                    $"Initial state '{state.Id}' has an incoming transition, which is not allowed.");

            if (state is FinalState && transitions.Any(t => t.Source == state))
                result.AddError(
                    $"Final state '{state.Id}' has an outgoing transition, which is not allowed.");
        }

        return result;
    }
}
