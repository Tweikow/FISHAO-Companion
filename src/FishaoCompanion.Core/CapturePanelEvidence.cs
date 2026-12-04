using System.Text.RegularExpressions;

namespace FishaoCompanion.Core;

public static class CapturePanelEvidence
{
    // Independent calendar labels: a single incidental word never rejects a catch.
    public static bool IsAdventCalendar(string text)
    {
        bool heading=Regex.IsMatch(text,@"\badvent\s+calendar\b",RegexOptions.IgnoreCase);
        bool day=Regex.IsMatch(text,@"\bday\s*\d{1,2}\b",RegexOptions.IgnoreCase);
        bool presents=Regex.IsMatch(text,@"\b(?:next\s+present|opened\s+\d+\s+of\s+24|open(?:ed)?\s+this\s+present|finish\s+each\s+day)",RegexOptions.IgnoreCase);
        return (heading&&presents)||(day&&presents);
    }
}
