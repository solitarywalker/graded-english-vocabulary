# graded-english-vocabulary

[日本語](README_JP.md)

The word lists that define an easy English vocabulary range: NGSL 1.2, the A1 to B1 words of the CEFR-J Wordlist, and the
lists made from them, with the program and the sources the made lists come from.

[graded-english-distill](https://github.com/solitarywalker/graded-english-distill), which makes conversations for teaching a model to speak easy English, uses these lists. Its word check
(`WordChecker`) reads the files and keeps the teacher's replies to the words inside the range. It downloads the files
from a tagged version of this repository and checks each file's SHA-256, so the content of a tag never changes.

This repository is not affiliated with or endorsed by the authors of NGSL or the CEFR-J Wordlist.

## The range

A word is inside the range when it is one of these.

- A word of NGSL 1.2 or its supplementary list, including the inflected forms the lists give.
- An A1, A2 or B1 word of the CEFR-J Wordlist 1.5.
- A noun, unless it is in `generated/excluded_nouns.csv`. Words of the CEFR-J A1 to B1 are allowed even when they are in that list.
- A country or regional adjective in `generated/country_adjectives.txt`, written in the same form (starting with a capital letter).
- A word in `vocabulary/allowed_words.txt`.

## Files

| File | Content |
| --- | --- |
| `ngsl/NGSL_12_lemmatized_for_research.csv` | NGSL 1.2, research version. Every possible inflected form |
| `ngsl/NGSL_12_lemmatized_for_teaching.csv` | NGSL 1.2, teaching version. Common inflected forms only |
| `ngsl/SUP_lemmatized.csv` | The NGSL supplementary list (days, months, numbers and so on, 52 words) |
| `cefrj/cefrj-vocabulary-profile-1.5.csv` | The CEFR-J Wordlist 1.5: headword, part of speech and CEFR level (A1 to B2) |
| `generated/excluded_nouns.csv` | Nouns outside NGSL that are treated as outside the range because they are related to verbs, adjectives or adverbs outside NGSL (about 10,000 nouns), with the related words. The relations are the derivation and pertainym links of Open English WordNet 2025. Words of the same form (the noun hike and the verb hike) and relations between nouns are not counted |
| `generated/country_adjectives.txt` | Country and regional adjectives (324 words, such as Chinese and Kenyan). Each value of the Adjectivals column of the English Wikipedia article "List of adjectival and demonymic forms for countries and nations" (revision 1384750644), split into single words (South African becomes South and African) |
| `vocabulary/allowed_words.txt` | Words allowed whatever their part of speech, to correct the mistakes of the word check (such as a wrong part of speech). Edited by hand |
| `wordnet/english-wordnet-2025.xml.gz` | Open English WordNet 2025 (about 11 MB), the source of `generated/excluded_nouns.csv`. From https://github.com/globalwordnet/english-wordnet/releases/tag/2025-edition (downloaded on 2026-11-14) |
| `wikipedia/List_of_adjectival_and_demonymic_forms_for_countries_and_nations-1384750644.html` | The HTML of revision 1384750644 of the English Wikipedia article, the source of `generated/country_adjectives.txt` (downloaded once on 2026-11-27) |
| `tools/GradedEnglish.VocabularyBuilder/` | The program that makes the two files in `generated/` |

graded-english-distill downloads only the word lists, not the sources or the program.

## Making the lists again

With the .NET 10 SDK, run this from the repository root.

```
dotnet run --project tools/GradedEnglish.VocabularyBuilder
```

It writes `generated/excluded_nouns.csv` and `generated/country_adjectives.txt` from the sources above. The result is the
same every time, so `git status` shows no change unless a source or the program was changed.

## Why the original lists are copied here

graded-english-distill compares each downloaded file with the SHA-256 in its list of files. If the files were downloaded
from the original sites, a change there (a new version or a corrected spelling) would break the hash, and the download
would fail. The changed lists would also no longer match the data made from them. The files here are the ones
the data was made from, unchanged. The sources of the made lists are kept for the same reason, so that the lists can
be made again and checked even if the original sites change or stop.

The terms of the CEFR-J Wordlist do not say whether it may be redistributed. The copy is here only for the reason above.
It will be taken down at once if the copyright holder asks.

## Sources and licenses

| Data | License | Source |
| --- | --- | --- |
| NGSL 1.2 (`ngsl/`) | CC BY-SA 4.0 | Browne, C., Culligan, B., & Phillips, J. *The New General Service List* (version 1.2). https://www.newgeneralservicelist.com/ (downloaded on 2026-11-08) |
| CEFR-J Wordlist 1.5 (`cefrj/`) | Its own terms (free for research and commercial use with attribution; not CC BY-SA) | The CEFR-J Wordlist Version 1.5. Compiled by Yukio Tono, Tokyo University of Foreign Studies. Copyright: Tono Laboratory, Tokyo University of Foreign Studies. https://github.com/openlanguageprofiles/olp-en-cefrj (originally http://www.cefr-j.org/download.html , downloaded on 2026-11-14) |
| `generated/excluded_nouns.csv` | CC BY-SA 4.0 | Made from NGSL 1.2 and Open English WordNet 2025 (McCrae, J. P., et al., CC BY 4.0, https://github.com/globalwordnet/english-wordnet). It adapts NGSL, so it is under the same license |
| `generated/country_adjectives.txt` | CC BY-SA 4.0 | Made from the table of https://en.wikipedia.org/wiki/List_of_adjectival_and_demonymic_forms_for_countries_and_nations (revision 1384750644, by Wikipedia contributors; the authors are in the page history) |
| `vocabulary/allowed_words.txt` | CC BY-SA 4.0 | Written by solitarywalker |
| Open English WordNet 2025 (`wordnet/`) | CC BY 4.0 | McCrae, J. P., et al. Open English WordNet. https://github.com/globalwordnet/english-wordnet |
| The Wikipedia article (`wikipedia/`) | CC BY-SA 4.0 | Wikipedia contributors. https://en.wikipedia.org/wiki/List_of_adjectival_and_demonymic_forms_for_countries_and_nations (revision 1384750644; the authors are in the page history) |
| `tools/` | MIT License (`tools/LICENSE`) | Written by solitarywalker |

CC BY-SA 4.0: https://creativecommons.org/licenses/by-sa/4.0/

## Versions

Each version is a tag (`v1`, `v2` …). The content of a tag is never changed, because the programs that use the lists keep the
SHA-256 of the files of the tag they download. A change to any file is released as a new tag.

## AI-generated content

This README, `README_JP.md`, the program in `tools/` and the comments at the top of the files were written with the help of an AI (Claude). Commits made with it carry a
`Co-Authored-By` line.
