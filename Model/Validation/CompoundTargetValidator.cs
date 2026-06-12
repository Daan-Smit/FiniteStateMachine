using Fsm.Model.States;
using Fsm.Model.Transitions;

namespace Fsm.Model.Validation;

public class CompoundTargetValidator : IValidator
{
    public ValidationResult Validate(Fsm fsm)
    {
        var result = new ValidationResult();

        foreach (Transition transition in fsm.GetTransitions())
        {
            if (transition.Destination is CompoundState)
                result.AddError(
                    $"Transition '{transition.Id}' ends on compound state " +
                    $"'{transition.Destination.Id}'; it must target a simple state inside it.");
        }

        return result;
    }
}
