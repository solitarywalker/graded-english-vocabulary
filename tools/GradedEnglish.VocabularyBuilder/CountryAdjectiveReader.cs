using System.Net;
using System.Text.RegularExpressions;
using HtmlAgilityPack;

namespace GradedEnglish.VocabularyBuilder;

/// <summary>
/// Reads the words of the Adjectivals column from the HTML of the English Wikipedia article
/// "List of adjectival and demonymic forms for countries and nations" (wikipedia/).
/// </summary>
/// <remarks>
/// The word check (WordChecker in graded-english-distill) compares one word at a time, so an adjective of more than one word (South African) is split into words.
/// Only words that start with a capital letter and that the check picks up as one word (letters, possibly joined by
/// apostrophes or hyphens) are returned. Footnotes (sup) and the notes inside a cell (words in lower case) are left out.
/// </remarks>
public static partial class CountryAdjectiveReader
{
    [GeneratedRegex(@"^[A-Z][A-Za-z]*(?:['’\-][A-Za-z]+)*$")]
    private static partial Regex Word();

    [GeneratedRegex(@"[\s,;/()\[\]""“”]+")]
    private static partial Regex Separators();

    /// <returns>The number of rows of the table, and the words (no duplicates, in no order).</returns>
    public static (int Rows, IReadOnlySet<string> Words) Read(string path)
    {
        var document = new HtmlDocument();
        document.Load(path);
        var table = document.DocumentNode.SelectSingleNode("//table[contains(@class, 'wikitable')]")
            ?? throw new InvalidDataException($"No table was found: {path}");
        foreach (var removed in table.SelectNodes(".//sup|.//style")?.ToList() ?? [])
        {
            removed.Remove();
        }

        var rows = 0;
        var words = new HashSet<string>(StringComparer.Ordinal);
        foreach (var row in table.SelectNodes(".//tr") ?? Enumerable.Empty<HtmlNode>())
        {
            var cells = row.SelectNodes("./td|./th");
            if (cells is null || cells.Count < 2 || cells[0].Name == "th" && cells[1].Name == "th")
            {
                continue;
            }

            rows++;
            // A cell with more than one adjective has one li per item
            var items = cells[1].SelectNodes(".//li")?.Select(li => li.InnerText) ?? [cells[1].InnerText];
            foreach (var item in items)
            {
                words.UnionWith(Separators().Split(WebUtility.HtmlDecode(item)).Where(w => Word().IsMatch(w)));
            }
        }

        return (rows, words);
    }
}
