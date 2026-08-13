namespace RxLabelReader;

/// <summary>
/// Holds the known prescription/sig abbreviations and their plain-English
/// meanings. This is deliberately a static dictionary rather than anything
/// fancier - the list of standard sig codes barely changes, so there's no
/// real benefit to making this configurable or database-backed for a tool
/// this size.
/// </summary>
public static class AbbreviationLookup
{
    // Frequency / timing abbreviations. Source: standard UK/Irish
    // pharmacy sig codes (British National Formulary style).
    public static readonly Dictionary<string, string> Frequency = new(StringComparer.OrdinalIgnoreCase)
    {
        { "OD", "once a day" },
        { "BD", "twice a day" },
        { "TDS", "three times a day" },
        { "TID", "three times a day" },
        { "QDS", "four times a day" },
        { "QID", "four times a day" },
        { "OM", "every morning" },
        { "ON", "every night" },
        { "NOCTE", "at night" },
        { "MANE", "in the morning" },
        { "PRN", "as needed" },
        { "STAT", "immediately, as a one-off dose" },
        { "ALT DIE", "every other day" },
        { "QOD", "every other day" },
    };

    // Route of administration.
    public static readonly Dictionary<string, string> Route = new(StringComparer.OrdinalIgnoreCase)
    {
        { "PO", "by mouth" },
        { "PR", "rectally" },
        { "PV", "vaginally" },
        { "SL", "under the tongue" },
        { "SC", "under the skin (subcutaneous injection)" },
        { "IM", "as an injection into the muscle" },
        { "IV", "into a vein" },
        { "TOP", "applied to the skin" },
        { "INH", "inhaled" },
        { "PO/NG", "by mouth or feeding tube" },
    };

    // Relation to food.
    public static readonly Dictionary<string, string> FoodTiming = new(StringComparer.OrdinalIgnoreCase)
    {
        { "AC", "before food" },
        { "PC", "after food" },
        { "CC", "with food" },
        { "EMPTY STOMACH", "on an empty stomach" },
    };

    // Dose form and quantity words.
    public static readonly Dictionary<string, string> DoseForm = new(StringComparer.OrdinalIgnoreCase)
    {
        { "TAB", "tablet" },
        { "TABS", "tablets" },
        { "CAP", "capsule" },
        { "CAPS", "capsules" },
        { "ML", "millilitres" },
        { "MG", "milligrams" },
        { "MCG", "micrograms" },
        { "DROP", "drop" },
        { "DROPS", "drops" },
        { "PUFF", "puff" },
        { "PUFFS", "puffs" },
        { "APPLICATORFUL", "applicator-full" },
        { "SACHET", "sachet" },
    };

    // Merge everything into one lookup for a single pass over the text.
    public static readonly Dictionary<string, string> All = BuildAll();

    private static Dictionary<string, string> BuildAll()
    {
        var merged = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var dict in new[] { Frequency, Route, FoodTiming, DoseForm })
        {
            foreach (var pair in dict)
            {
                merged[pair.Key] = pair.Value;
            }
        }
        return merged;
    }
}
