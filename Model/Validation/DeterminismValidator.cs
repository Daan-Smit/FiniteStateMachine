using Fsm.Model.States;
using Fsm.Model.Transitions;

namespace Fsm.Model.Validation;

public class DeterminismValidator : IValidator
{
    public ValidationResult Validate(Fsm fsm)
    {
        var result = new ValidationResult();

        foreach (State state in fsm.GetAllStates())
        {
            var outgoing = new List<Transition>();
            foreach (Transition transition in fsm.GetTransitions())
            {
                if (transition.Source == state)
                    outgoing.Add(transition);
            }

            for (int i = 0; i < outgoing.Count; i++)
            {
                for (int j = i + 1; j < outgoing.Count; j++)
                {
                    if (Conflicts(outgoing[i], outgoing[j]))
                    {
                        result.AddError(
                            $"State '{state.Id}' has conflicting transitions " +
                            $"'{outgoing[i].Id}' and '{outgoing[j].Id}', which is non-deterministic.");
                    }
                }
            }
        }

        return result;
    }

    private static bool Conflicts(Transition a, Transition b)
    {
        if (IsUnconditionalAutomatic(a) || IsUnconditionalAutomatic(b))
            return true;
        
        return SameTrigger(a, b) && SameGuard(a, b);
    }

    private static bool IsUnconditionalAutomatic(Transition t)
    {
        return t.Trigger == null && string.IsNullOrEmpty(t.Guard);
    }

    private static bool SameTrigger(Transition a, Transition b)
    {
        if (a.Trigger == null && b.Trigger == null)
            return true;
        if (a.Trigger == null || b.Trigger == null)
            return false;
        return a.Trigger.Id == b.Trigger.Id;
    }

    private static bool SameGuard(Transition a, Transition b)
    {
        string guardA = a.Guard ?? string.Empty;
        string guardB = b.Guard ?? string.Empty;
        return guardA == guardB;
    }
}
