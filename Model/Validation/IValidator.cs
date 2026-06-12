namespace Fsm.Model.Validation;

public interface IValidator
{
    ValidationResult Validate(Fsm fsm);
}
