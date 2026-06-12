using System.Text.RegularExpressions;
using Fsm.Model.Building;

namespace Fsm.Model.Parsing;

/// <summary>
/// Director in the Builder pattern.
///
/// The parser reads an FSM definition (see appendix A of the assignment) and
/// orchestrates the construction by calling the <see cref="IFsmBuilder"/> in the
/// fixed section order: states, triggers, actions, transitions.
///
/// The parser deliberately knows nothing about how a <see cref="Fsm"/> is built;
/// it only recognises lines and forwards the parts as strings to the builder.
/// This keeps the "how to read text" concern separate from the "how to assemble
/// the model" concern, and lets the model representation change without touching
/// the parser (and vice versa).
///
/// Pure parse errors (unknown keyword, malformed line, missing ';') throw an
/// <see cref="FsmParseException"/>. Semantic correctness of the diagram
/// (determinism, unreachable states, ...) is intentionally NOT checked here;
/// that is the responsibility of the validators, which run on the built model.
/// </summary>
public class FsmParser
{
    private readonly IFsmBuilder _builder;

    // Each line is "<KEYWORD> <rest> ;" with optional "# comment"-only lines.
    // The body patterns below match the part before the terminating ';'.
    private static readonly Regex StateRegex = new(
        """^STATE\s+(?<id>\S+)\s+(?<parent>\S+)\s+"(?<name>[^"]*)"\s*:\s*(?<type>\S+)$""",
        RegexOptions.Compiled);

    private static readonly Regex TriggerRegex = new(
        """^TRIGGER\s+(?<id>\S+)\s+"(?<desc>[^"]*)"$""",
        RegexOptions.Compiled);

    private static readonly Regex ActionRegex = new(
        """^ACTION\s+(?<id>\S+)\s+"(?<desc>[^"]*)"\s*:\s*(?<type>\S+)$""",
        RegexOptions.Compiled);

    // TRANSITION <id> <source> -> <destination> [<trigger>] ["<guard>"]
    // trigger and guard are both optional (see the supplied .fsm test files).
    private static readonly Regex TransitionRegex = new(
        """^TRANSITION\s+(?<id>\S+)\s+(?<source>\S+)\s*->\s*(?<dest>\S+)(?:\s+(?<trigger>[^"\s]+))?(?:\s+"(?<guard>[^"]*)")?$""",
        RegexOptions.Compiled);

    public FsmParser(IFsmBuilder builder)
    {
        _builder = builder;
    }

    /// <summary>Reads and parses an FSM definition from a file on disk.</summary>
    public Fsm Parse(string filePath)
    {
        string content = File.ReadAllText(filePath);
        return ParseText(content);
    }

    /// <summary>
    /// Parses an FSM definition from a string. Useful for unit tests so they
    /// don't need files on disk.
    /// </summary>
    public Fsm ParseText(string content)
    {
        _builder.Reset();

        string[] lines = content.Split('\n');
        for (int i = 0; i < lines.Length; i++)
        {
            string definition = StripComment(lines[i]).Trim();
            if (definition.Length == 0)
                continue; // blank or comment-only line

            ParseDefinition(definition, lineNumber: i + 1);
        }

        return _builder.Build();
    }

    /// <summary>
    /// Removes everything from the first '#' to the end of the line. Per the
    /// spec a '#' never appears on a line that also contains a definition, and
    /// names/descriptions are quoted, so a plain split on '#' is safe.
    /// </summary>
    private static string StripComment(string line)
    {
        int hash = line.IndexOf('#');
        return hash < 0 ? line : line[..hash];
    }

    private void ParseDefinition(string definition, int lineNumber)
    {
        if (!definition.EndsWith(';'))
            throw new FsmParseException(lineNumber, "definition must end with ';'.");

        // Drop the terminating ';' and trim trailing whitespace before it.
        string body = definition[..^1].TrimEnd();
        string keyword = body.Split((char[]?)null, 2, StringSplitOptions.RemoveEmptyEntries)
                             .FirstOrDefault() ?? string.Empty;

        switch (keyword)
        {
            case "STATE":      ParseState(body, lineNumber); break;
            case "TRIGGER":    ParseTrigger(body, lineNumber); break;
            case "ACTION":     ParseAction(body, lineNumber); break;
            case "TRANSITION": ParseTransition(body, lineNumber); break;
            default:
                throw new FsmParseException(lineNumber, $"unknown definition keyword '{keyword}'.");
        }
    }

    private void ParseState(string body, int lineNumber)
    {
        Match m = StateRegex.Match(body);
        if (!m.Success)
            throw new FsmParseException(lineNumber,
                "expected: STATE <id> <parent> \"<name>\" : <type> ;");

        _builder.AddState(
            id: m.Groups["id"].Value,
            parentId: m.Groups["parent"].Value,
            name: m.Groups["name"].Value,
            stateType: m.Groups["type"].Value);
    }

    private void ParseTrigger(string body, int lineNumber)
    {
        Match m = TriggerRegex.Match(body);
        if (!m.Success)
            throw new FsmParseException(lineNumber,
                "expected: TRIGGER <id> \"<description>\" ;");

        _builder.AddTrigger(
            id: m.Groups["id"].Value,
            description: m.Groups["desc"].Value);
    }

    private void ParseAction(string body, int lineNumber)
    {
        Match m = ActionRegex.Match(body);
        if (!m.Success)
            throw new FsmParseException(lineNumber,
                "expected: ACTION <id> \"<description>\" : <type> ;");

        _builder.AddAction(
            id: m.Groups["id"].Value,
            description: m.Groups["desc"].Value,
            actionType: m.Groups["type"].Value);
    }

    private void ParseTransition(string body, int lineNumber)
    {
        Match m = TransitionRegex.Match(body);
        if (!m.Success)
            throw new FsmParseException(lineNumber,
                "expected: TRANSITION <id> <source> -> <destination> [<trigger>] [\"<guard>\"] ;");

        // Optional groups: empty trigger/guard become null so the model layer
        // can treat them as "absent" rather than "empty string".
        string? trigger = m.Groups["trigger"].Success && m.Groups["trigger"].Value.Length > 0
            ? m.Groups["trigger"].Value
            : null;

        string? guard = m.Groups["guard"].Success && m.Groups["guard"].Value.Length > 0
            ? m.Groups["guard"].Value
            : null;

        // A transition's effect (TRANSITION_ACTION) is linked by convention:
        // the effect action shares the transition's id (see the .fsm files).
        string id = m.Groups["id"].Value;

        _builder.AddTransition(
            id: id,
            sourceId: m.Groups["source"].Value,
            destinationId: m.Groups["dest"].Value,
            triggerId: trigger,
            guard: guard,
            effectId: id);
    }
}
