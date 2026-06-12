using Fsm.Model.Building;
using Fsm.Model.Parsing;
using FsmMachine = Fsm.Model.Fsm;

namespace Tests;

/// <summary>
/// Shared helper for the test suite. Loads the FSM definition files that were
/// supplied with the assignment. The files live in the project's TestFsms
/// folder and are copied next to the test assembly on build (see Tests.csproj),
/// so the validators are tested against the exact diagrams from the assignment.
/// </summary>
internal static class TestFsm
{
    /// <summary>Parses one of the supplied .fsm files by name.</summary>
    public static FsmMachine Load(string fileName)
    {
        string path = Path.Combine(AppContext.BaseDirectory, "TestFsms", fileName);
        return new FsmParser(new FsmBuilder()).Parse(path);
    }

    // File-name constants so a typo surfaces at compile time, not at run time.
    public const string Lamp = "example_lamp.fsm";
    public const string UserAccount = "example_user_account.fsm";
    public const string ValidDeterministic = "valid_deterministic.fsm";
    public const string InvalidDeterministic1 = "invalid_deterministic1.fsm";
    public const string InvalidDeterministic2 = "invalid_deterministic2.fsm";
    public const string InvalidDeterministic3 = "invalid_deterministic3.fsm";
    public const string InvalidInitial = "invalid_initial.fsm";
    public const string InvalidFinal = "invalid_final.fsm";
    public const string ValidCompound = "valid_compound.fsm";
    public const string InvalidCompound = "invalid_compound.fsm";
}
