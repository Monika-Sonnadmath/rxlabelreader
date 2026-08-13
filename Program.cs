using RxLabelReader;

if (args.Length > 0 && args[0].Equals("selfcheck", StringComparison.OrdinalIgnoreCase))
{
    return SelfCheck.Run();
}

var parser = new LabelParser();

Console.WriteLine("RxLabelReader");
Console.WriteLine("Turns shorthand prescription instructions into plain English.");
Console.WriteLine("Example input: 1 TAB PO BD PC");
Console.WriteLine("Type a label and press Enter. Type 'exit' to quit, or 'examples' to see a few.");
Console.WriteLine();

while (true)
{
    Console.Write("> ");
    var input = Console.ReadLine();

    if (input is null || input.Trim().Equals("exit", StringComparison.OrdinalIgnoreCase))
    {
        break;
    }

    if (input.Trim().Equals("examples", StringComparison.OrdinalIgnoreCase))
    {
        PrintExamples(parser);
        continue;
    }

    if (string.IsNullOrWhiteSpace(input))
    {
        continue;
    }

    try
    {
        var result = parser.Parse(input);
        Console.WriteLine($"  -> {result.PlainEnglish}");

        if (result.UnrecognisedTokens.Count > 0)
        {
            Console.WriteLine($"  (not recognised, check with your pharmacist: {string.Join(", ", result.UnrecognisedTokens)})");
        }
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine($"  Could not read that label: {ex.Message}");
    }

    Console.WriteLine();
}

Console.WriteLine("Goodbye.");
return 0;

static void PrintExamples(LabelParser parser)
{
    string[] examples =
    {
        "1 TAB PO BD PC",
        "2 TABS PO TDS AC",
        "1 CAP OD MANE",
        "5 ML PO QDS PRN",
        "1 PUFF INH BD",
    };

    foreach (var example in examples)
    {
        var result = parser.Parse(example);
        Console.WriteLine($"  \"{example}\" -> {result.PlainEnglish}");
    }
    Console.WriteLine();
}
