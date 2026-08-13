namespace RxLabelReader;

/// <summary>
/// A small set of hand-written sanity checks for LabelParser.
///
/// This intentionally doesn't pull in a test framework (xUnit/NUnit/etc).
/// For a project this size, a test framework is more ceremony than value -
/// this file is plain enough to read top to bottom, and running it doesn't
/// require restoring any NuGet packages, which matters if you ever need to
/// build this somewhere offline or heavily locked down (a genuine concern
/// in some NHS/clinical network environments).
///
/// Run with: dotnet run -- selfcheck
/// </summary>
public static class SelfCheck
{
    public static int Run()
    {
        var parser = new LabelParser();
        var failures = 0;

        failures += Check(parser, "1 TAB PO BD PC",
            "Take 1 tablet by mouth, twice a day, after food.");

        failures += Check(parser, "2 TABS PO TDS AC",
            "Take 2 tablets by mouth, three times a day, before food.");

        failures += Check(parser, "1 CAP OD MANE",
            "Take 1 capsule, once a day and in the morning.");

        failures += Check(parser, "5 ML PO QDS PRN",
            "Take 5 millilitres by mouth, four times a day and as needed.");

        failures += Check(parser, "1 PUFF INH BD",
            "Take 1 puff inhaled, twice a day.");

        // Unrecognised tokens should be surfaced, not silently dropped -
        // this matters for a tool touching medication instructions.
        var unknownResult = parser.Parse("1 XYZ FOO");
        if (unknownResult.UnrecognisedTokens.Count != 2)
        {
            Console.WriteLine($"FAIL: expected 2 unrecognised tokens for '1 XYZ FOO', got {unknownResult.UnrecognisedTokens.Count}");
            failures++;
        }

        // Empty input should throw rather than return a misleading result.
        try
        {
            parser.Parse("");
            Console.WriteLine("FAIL: expected ArgumentException for empty input, none was thrown");
            failures++;
        }
        catch (ArgumentException)
        {
            // expected
        }

        if (failures == 0)
        {
            Console.WriteLine("All self-checks passed.");
        }
        else
        {
            Console.WriteLine($"{failures} self-check(s) failed.");
        }

        return failures;
    }

    private static int Check(LabelParser parser, string input, string expected)
    {
        var result = parser.Parse(input);
        if (result.PlainEnglish != expected)
        {
            Console.WriteLine($"FAIL: '{input}'");
            Console.WriteLine($"  expected: {expected}");
            Console.WriteLine($"  actual:   {result.PlainEnglish}");
            return 1;
        }

        Console.WriteLine($"PASS: '{input}' -> {result.PlainEnglish}");
        return 0;
    }
}
