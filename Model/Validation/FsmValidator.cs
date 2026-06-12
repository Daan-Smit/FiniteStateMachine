namespace Fsm.Model.Validation;

public class FsmValidator
{
    private readonly List<IValidator> _validators;

    public FsmValidator(IEnumerable<IValidator> validators)
    {
        _validators = validators.ToList();
    }

    public void AddValidator(IValidator validator)
    {
        _validators.Add(validator);
    }

    public ValidationResult ValidateAll(Fsm fsm)
    {
        ValidationResult combined = new ValidationResult();

        foreach (IValidator validator in _validators)
        {
            ValidationResult result = validator.Validate(fsm);
            foreach (string error in result.GetErrors())
                combined.AddError(error);
        }

        return combined;
    }
}
