namespace Fsm.Model.Validation;

public class ValidationResult
{
    private readonly List<string> _errors = new();

    public bool IsValid => _errors.Count == 0;

    public IReadOnlyList<string> GetErrors() => _errors;

    public void AddError(string message) => _errors.Add(message);
}
