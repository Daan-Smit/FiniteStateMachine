using Fsm.Console;
using Fsm.Console.Factories;
using Fsm.Model;
using Fsm.Model.Building;
using Fsm.Model.Parsing;
using Fsm.Model.Validation;

// 1. Determine which FSM definition file to read.
string filePath = args.Length > 0
    ? args[0]
    : Path.Combine(AppContext.BaseDirectory, "example_lamp.fsm");

if (!File.Exists(filePath))
{
    System.Console.Error.WriteLine($"FSM definition file not found: {filePath}");
    return 1;
}

// 2. Parse the file. The parser acts as director of the builder, assembling
//    the Fsm model from the text definition.
Fsm.Model.Fsm fsm;
try
{
    var parser = new FsmParser(new FsmBuilder());
    fsm = parser.Parse(filePath);
}
catch (FsmParseException ex)
{
    System.Console.Error.WriteLine(ex.Message);
    return 1;
}

// 3. Validate the built model. Only a structurally valid FSM may be run.
var validator = new FsmValidator(new IValidator[]
{
    new InitialFinalValidator(),
    new DeterminismValidator(),
    new CompoundTargetValidator(),
});

ValidationResult validation = validator.ValidateAll(fsm);
if (!validation.IsValid)
{
    System.Console.Error.WriteLine("The FSM is invalid:");
    foreach (string error in validation.GetErrors())
        System.Console.Error.WriteLine($"  - {error}");
    return 1;
}

// 4. Register the family of UI factories (Abstract Factory pattern) and run.
var factories = new Dictionary<string, IUserInterfaceFactory>
{
    ["console"] = new ConsoleUiFactory(),
    ["graphical"] = new GraphicalUiFactory(),
};

var app = new FsmApplication(fsm, factories);
app.SetUserInterface("console");
app.Run();

return 0;
