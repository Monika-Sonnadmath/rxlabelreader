# RxLabelReader

A small C# console tool that turns prescription shorthand like `1 TAB PO BD PC` into plain English: *"Take 1 tablet by mouth, twice a day, after food."*

## Why

Prescription labels are full of abbreviations (`BD`, `PRN`, `AC`, `TDS`...) that make perfect sense to pharmacists and clinicians but are genuinely opaque to a lot of patients — especially anyone with a reading difficulty, English as a second language, or who's just trying to double-check a label at 11pm without googling every abbreviation on it.

This is a rule-based lookup, not an AI/LLM tool — medication instructions felt like the wrong place to use something probabilistic. A fixed dictionary of standard sig codes is predictable, and if a term isn't recognised, the tool says so explicitly instead of guessing.

## Usage

```bash
dotnet run
```

```
> 1 TAB PO BD PC
  -> Take 1 tablet by mouth, twice a day, after food.

> 2 TABS PO TDS AC
  -> Take 2 tablets by mouth, three times a day, before food.

> exit
```

Type `examples` at the prompt to see a few sample labels parsed.

### Self-check

There's no external test framework here (see note below on why) — instead there's a small set of hand-written checks you can run directly:

```bash
dotnet run -- selfcheck
```

## What it covers

- **Frequency**: OD, BD, TDS/TID, QDS/QID, OM, ON, NOCTE, MANE, PRN, STAT, and a few others
- **Route**: PO, PR, PV, SL, SC, IM, IV, topical, inhaled
- **Food timing**: AC (before food), PC (after food), CC (with food)
- **Dose form**: tablets, capsules, ml, drops, puffs, sachets

Full list is in [`AbbreviationLookup.cs`](AbbreviationLookup.cs).

If a token isn't recognised, it's flagged explicitly rather than silently dropped — the point is to help read a label faster, not to replace checking with a pharmacist if something's unclear.

## Why no test framework

This project has zero NuGet dependencies on purpose, including no xUnit/NUnit. For something this size, `SelfCheck.cs` is plain enough to read start to finish, and it means the project builds and runs anywhere `dotnet` is installed, with no package restore step required — useful if you ever need to build this on a locked-down network.

## Limitations

- UK/Irish sig code conventions — some abbreviations vary by region.
- Doesn't validate dosages or check for interactions — it's a translation tool for shorthand, not a clinical safety check.
- Won't catch spelling variants (e.g. "TABLET" instead of "TAB") — only standard abbreviations.

## License

MIT — see [LICENSE](LICENSE).

**Not a substitute for advice from a pharmacist or prescriber.** Always check with them if a label instruction is unclear.
