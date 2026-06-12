namespace Fsm.Model.Parsing;

/// <summary>
/// Thrown when the parser encounters a line it cannot interpret
/// (unknown keyword, missing terminator, malformed definition, ...).
/// The line number refers to the original file/text (1-based).
/// </summary>
public class FsmParseException : Exception
{
    public int LineNumber { get; }

    public FsmParseException(int lineNumber, string message)
        : base($"Parse error on line {lineNumber}: {message}")
    {
        LineNumber = lineNumber;
    }
}
