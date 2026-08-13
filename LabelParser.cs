using System.Text;
using System.Text.RegularExpressions;

namespace RxLabelReader;

/// <summary>
/// Turns a raw prescription label/sig string (e.g. "1 TAB PO BD PC")
/// into a plain-English instruction a patient can actually read.
///
/// This is intentionally rule-based rather than ML/LLM-based: sig codes
/// are a small, well-defined vocabulary, and a dictionary lookup is both
/// more predictable and easier to audit than anything probabilistic for
/// something safety-relevant like medication instructions.
/// </summary>
public class LabelParser
{
    // Matches a leading quantity, e.g. "1", "2", "0.5", "1-2"
    private static readonly Regex QuantityPattern = new(@"^(\d+(\.\d+)?(-\d+(\.\d+)?)?)", RegexOptions.Compiled);

    public ParsedLabel Parse(string rawLabel)
    {
        if (string.IsNullOrWhiteSpace(rawLabel))
        {
            throw new ArgumentException("Label text cannot be empty.", nameof(rawLabel));
        }

        var tokens = rawLabel
            .Trim()
            .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        string? quantity = null;
        string? doseForm = null;
        var routeParts = new List<string>();
        var frequencyParts = new List<string>();
        var foodTimingParts = new List<string>();
        var unrecognised = new List<string>();

        foreach (var rawToken in tokens)
        {
            var token = rawToken.TrimEnd(',', '.');

            var quantityMatch = QuantityPattern.Match(token);
            if (quantityMatch.Success && quantity is null)
            {
                quantity = quantityMatch.Value;
                var remainder = token[quantityMatch.Length..];
                if (remainder.Length > 0 && AbbreviationLookup.DoseForm.TryGetValue(remainder, out var form))
                {
                    doseForm = form;
                }
                else if (remainder.Length > 0)
                {
                    unrecognised.Add(remainder);
                }
                continue;
            }

            if (doseForm is null && AbbreviationLookup.DoseForm.TryGetValue(token, out var doseFormMatch))
            {
                doseForm = doseFormMatch;
                continue;
            }

            if (AbbreviationLookup.Route.TryGetValue(token, out var routeMatch))
            {
                routeParts.Add(routeMatch);
                continue;
            }

            if (AbbreviationLookup.Frequency.TryGetValue(token, out var freqMatch))
            {
                frequencyParts.Add(freqMatch);
                continue;
            }

            if (AbbreviationLookup.FoodTiming.TryGetValue(token, out var foodMatch))
            {
                foodTimingParts.Add(foodMatch);
                continue;
            }

            unrecognised.Add(token);
        }

        var plainEnglish = BuildSentence(quantity, doseForm, routeParts, frequencyParts, foodTimingParts);

        return new ParsedLabel(
            RawLabel: rawLabel,
            PlainEnglish: plainEnglish,
            UnrecognisedTokens: unrecognised
        );
    }

    private static string BuildSentence(
        string? quantity,
        string? doseForm,
        List<string> routeParts,
        List<string> frequencyParts,
        List<string> foodTimingParts)
    {
        var sb = new StringBuilder("Take");

        if (quantity is not null)
        {
            sb.Append($" {quantity}");
        }

        sb.Append(doseForm is not null ? $" {Pluralise(quantity, doseForm)}" : " dose");

        if (routeParts.Count > 0)
        {
            sb.Append($" {string.Join(" and ", routeParts)}");
        }

        if (frequencyParts.Count > 0)
        {
            sb.Append($", {string.Join(" and ", frequencyParts)}");
        }

        if (foodTimingParts.Count > 0)
        {
            sb.Append($", {string.Join(" and ", foodTimingParts)}");
        }

        sb.Append('.');
        return sb.ToString();
    }

    // Very small heuristic: if quantity looks like more than one (e.g. "2"),
    // and the dose form doesn't already end in "s", the singular form we
    // stored ("tablet") gets pluralised to "tablets". Good enough for a
    // label reader; not trying to be a full grammar engine.
    private static string Pluralise(string? quantity, string doseForm)
    {
        if (doseForm.EndsWith('s') || quantity is null)
        {
            return doseForm;
        }

        var isPlural = quantity.Contains('-') || (double.TryParse(quantity, out var qty) && qty > 1);
        return isPlural ? doseForm + "s" : doseForm;
    }
}

/// <summary>
/// Result of parsing one label string.
/// </summary>
/// <param name="RawLabel">The original text as entered.</param>
/// <param name="PlainEnglish">The generated plain-language instruction.</param>
/// <param name="UnrecognisedTokens">
/// Any tokens the parser didn't understand. Surfacing these explicitly
/// (rather than silently dropping them) matters for a tool touching
/// medication instructions - if something wasn't understood, the patient
/// or carer should know to check with the pharmacist rather than trust an
/// incomplete summary.
/// </param>
public record ParsedLabel(string RawLabel, string PlainEnglish, List<string> UnrecognisedTokens);
