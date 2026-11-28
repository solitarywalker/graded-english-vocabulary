using System.IO.Compression;
using System.Xml;
using System.Xml.Linq;

namespace GradedEnglish.VocabularyBuilder;

/// <summary>A WordNet lemma (in lower case) and its part of speech (n, v, a or r).</summary>
public sealed record WordNetLemma(string Word, char PartOfSpeech);

/// <summary>
/// Reads the relations between words from Open English WordNet (the WN-LMF XML, gzipped).
/// </summary>
public static class WordNetReader
{
    // derivation: serialization and serialize
    // pertainym: algorithmic and algorithm (an adjective or adverb "relating to" a word)
    private static readonly HashSet<string> RelationTypes = ["derivation", "pertainym"];

    /// <summary>
    /// Returns, for each lemma, the lemmas related to it by these relations (a relation counts in both directions).
    /// </summary>
    public static Dictionary<WordNetLemma, HashSet<WordNetLemma>> ReadDerivations(string path)
    {
        var lemmaBySense = new Dictionary<string, WordNetLemma>();
        var relations = new List<(string Source, string Target)>();

        using var file = File.OpenRead(path);
        using var gzip = new GZipStream(file, CompressionMode.Decompress);
        using var reader = XmlReader.Create(gzip, new XmlReaderSettings { DtdProcessing = DtdProcessing.Ignore });

        reader.MoveToContent();
        while (!reader.EOF)
        {
            if (reader.NodeType != XmlNodeType.Element)
            {
                reader.Read();
                continue;
            }

            switch (reader.LocalName)
            {
                case "LexicalEntry":
                    ReadLexicalEntry((XElement)XNode.ReadFrom(reader), lemmaBySense, relations);
                    break;
                case "Synset":
                    reader.Skip();
                    break;
                default:
                    reader.Read();
                    break;
            }
        }

        var derivations = new Dictionary<WordNetLemma, HashSet<WordNetLemma>>();
        foreach (var (source, target) in relations)
        {
            if (lemmaBySense.TryGetValue(source, out var a) && lemmaBySense.TryGetValue(target, out var b))
            {
                Add(derivations, a, b);
                Add(derivations, b, a);
            }
        }

        return derivations;
    }

    private static void ReadLexicalEntry(
        XElement entry,
        Dictionary<string, WordNetLemma> lemmaBySense,
        List<(string Source, string Target)> relations)
    {
        var lemma = entry.Element("Lemma")!;
        var partOfSpeech = lemma.Attribute("partOfSpeech")!.Value[0];
        // s (satellite adjective) counts as an adjective
        var word = new WordNetLemma(
            lemma.Attribute("writtenForm")!.Value.ToLowerInvariant(),
            partOfSpeech == 's' ? 'a' : partOfSpeech);

        foreach (var sense in entry.Elements("Sense"))
        {
            var senseId = sense.Attribute("id")!.Value;
            lemmaBySense[senseId] = word;

            foreach (var relation in sense.Elements("SenseRelation"))
            {
                if (RelationTypes.Contains(relation.Attribute("relType")!.Value))
                {
                    relations.Add((senseId, relation.Attribute("target")!.Value));
                }
            }
        }
    }

    private static void Add(Dictionary<WordNetLemma, HashSet<WordNetLemma>> map, WordNetLemma key, WordNetLemma value)
    {
        if (!map.TryGetValue(key, out var set))
        {
            map[key] = set = [];
        }

        set.Add(value);
    }
}
