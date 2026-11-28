namespace GradedEnglish.VocabularyBuilder;

/// <summary>The forms of NGSL: the headwords and the inflected forms the lists give (went, children).</summary>
public sealed class NgslWordList
{
    private readonly HashSet<string> _forms;

    private NgslWordList(HashSet<string> forms) => _forms = forms;

    /// <summary>
    /// Reads the lemmatized lists (one line per headword: "headword,form,form,..."). Lines starting with "##" are comments.
    /// </summary>
    /// <remarks>
    /// The research list has the most forms, but some (such as "don" of don't) are only in the teaching list,
    /// and the days, months and numbers are in the supplementary list, so all three are read.
    /// </remarks>
    public static NgslWordList Load(IEnumerable<string> paths)
    {
        var forms = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var rawLine in paths.SelectMany(File.ReadLines))
        {
            var line = rawLine.Trim().TrimStart('﻿');
            if (line.Length == 0 || line.StartsWith("##", StringComparison.Ordinal))
            {
                continue;
            }

            forms.UnionWith(line.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries));
        }

        return new NgslWordList(forms);
    }

    public bool Contains(string word) => _forms.Contains(word);
}
