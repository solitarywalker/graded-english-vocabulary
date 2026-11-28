// Makes the two generated lists from the copies of their sources in this repository:
// generated/excluded_nouns.csv from NGSL 1.2 and Open English WordNet 2025 (wordnet/), and
// generated/country_adjectives.txt from the English Wikipedia article (wikipedia/).
//
// Usage (from the repository root): dotnet run --project tools/GradedEnglish.VocabularyBuilder
// Running it again gives the same files, so `git status` shows no change unless a source or this program changed.
using System.Text.RegularExpressions;
using GradedEnglish.VocabularyBuilder;

var root = FindRepositoryRoot();
var generatedDirectory = Path.Combine(root, "generated");
var wordNetPath = Path.Combine(root, "wordnet", "english-wordnet-2025.xml.gz");
var countryAdjectivesSource = Path.Combine(root, "wikipedia",
    "List_of_adjectival_and_demonymic_forms_for_countries_and_nations-1384750644.html");

string[] ngslLists = ["NGSL_12_lemmatized_for_research.csv", "NGSL_12_lemmatized_for_teaching.csv", "SUP_lemmatized.csv"];
var ngsl = NgslWordList.Load(ngslLists.Select(name => Path.Combine(root, "ngsl", name)));

Console.WriteLine($"Reading WordNet: {wordNetPath}");
var derivations = WordNetReader.ReadDerivations(wordNetPath);

// Only the forms the word check (WordChecker in graded-english-distill) picks up as one word (letters, possibly joined by hyphens)
var singleWord = new Regex(@"^[a-z]+(-[a-z]+)*$");

// Nouns outside NGSL that are related to verbs, adjectives or adverbs outside NGSL.
// Words of the same form (the noun hike and the verb hike) and relations between nouns are not counted.
var excludedNouns = derivations
    .Where(pair => pair.Key.PartOfSpeech == 'n'
        && singleWord.IsMatch(pair.Key.Word)
        && !IsNgsl(pair.Key.Word))
    .Select(pair => (
        Noun: pair.Key.Word,
        Related: pair.Value
            .Where(r => r.PartOfSpeech != 'n' && r.Word != pair.Key.Word && !IsNgsl(r.Word))
            .Select(r => r.Word)
            .Distinct()
            .Order(StringComparer.Ordinal)
            .ToList()))
    .Where(x => x.Related.Count > 0)
    // The same word can appear under more than one entry (differing in case and so on)
    .GroupBy(x => x.Noun)
    .Select(g => (Noun: g.Key, Related: g.SelectMany(x => x.Related).Distinct().Order(StringComparer.Ordinal).ToList()))
    .OrderBy(x => x.Noun, StringComparer.Ordinal)
    .ToList();

using (var writer = new StreamWriter(Path.Combine(generatedDirectory, "excluded_nouns.csv")))
{
    writer.NewLine = "\n";
    writer.WriteLine("## Nouns treated as outside the range because they are related to verbs, adjectives or adverbs outside NGSL.");
    writer.WriteLine("## Format: noun,related words outside NGSL (separated by spaces)");
    writer.WriteLine("## Made by tools/GradedEnglish.VocabularyBuilder. Do not edit by hand. Words of the CEFR-J A1 to B1 are allowed even when they are in this list.");
    writer.WriteLine("## Sources: NGSL 1.2 (CC BY-SA 4.0), Open English WordNet 2025 (CC BY 4.0)");
    writer.WriteLine("## License of this file: CC BY-SA 4.0");
    foreach (var (noun, related) in excludedNouns)
    {
        writer.WriteLine($"{noun},{string.Join(' ', related)}");
    }
}

Console.WriteLine($"Wrote {excludedNouns.Count} excluded nouns.");

// Country and regional adjectives (Chinese, Kenyan and so on). Most are in neither NGSL nor CEFR-J and are not nouns.
// Made from every row of the table, including the countries within a country such as England
var (countryRows, countryWords) = CountryAdjectiveReader.Read(countryAdjectivesSource);
var countryAdjectives = countryWords.Order(StringComparer.Ordinal).ToList();
using (var writer = new StreamWriter(Path.Combine(generatedDirectory, "country_adjectives.txt")))
{
    writer.NewLine = "\n";
    writer.WriteLine("## Country and regional adjectives. The word check of graded-english-distill allows them, whatever their part of speech, in this form (starting with a capital letter).");
    writer.WriteLine("## Format: one word per line. Adjectives of more than one word (South African) are split into words. Made by tools/GradedEnglish.VocabularyBuilder.");
    writer.WriteLine("## Source: the Adjectivals column of the table of the English Wikipedia article \"List of adjectival and demonymic forms for countries and nations\",");
    writer.WriteLine("## revision 1384750644 (Wikipedia contributors, CC BY-SA 4.0). License: CC BY-SA 4.0");
    foreach (var word in countryAdjectives)
    {
        writer.WriteLine(word);
    }
}

Console.WriteLine($"Wrote {countryAdjectives.Count} country adjectives from {countryRows} rows of the table.");

// A phrase (put off, well-being) is inside NGSL when all its words are
bool IsNgsl(string word) =>
    word.Split([' ', '-'], StringSplitOptions.RemoveEmptyEntries).All(ngsl.Contains);

static string FindRepositoryRoot()
{
    for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
    {
        if (File.Exists(Path.Combine(dir.FullName, "GradedEnglish.Vocabulary.slnx")))
        {
            return dir.FullName;
        }
    }

    throw new InvalidOperationException("The repository root (the directory with GradedEnglish.Vocabulary.slnx) was not found.");
}
