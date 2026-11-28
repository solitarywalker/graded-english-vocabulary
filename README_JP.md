# graded-english-vocabulary

[English](README.md)

易しい英語の語彙の範囲を決める語の一覧である。NGSL 1.2、CEFR-J Wordlist の A1〜B1 の語、それらから作った一覧と、作った一覧の元データと作るプログラムを置いている。
モデルに易しい英語を話させるための会話を作る [graded-english-distill](https://github.com/solitarywalker/graded-english-distill) が、この一覧を使う。その語のチェック（`WordChecker`）がファイルを読み、
先生の返答を範囲の内の語に収める。ファイルはこのリポジトリのタグを付けた版からダウンロードし、ファイルごとに SHA-256 を確かめるので、
打ったタグの中身は変えない。

このリポジトリは、NGSL と CEFR-J Wordlist の作者とは関係がなく、推薦や公認を受けたものでもない。

## 範囲

次のどれかに当たる語を範囲の内とする。

- NGSL 1.2 か、その補足リストの語。リストにある活用形も含む。
- CEFR-J Wordlist 1.5 の A1・A2・B1 の語。
- 名詞。ただし `generated/excluded_nouns.csv` にあるものは除く。CEFR-J の A1〜B1 の語は、この一覧にあっても許す。
- `generated/country_adjectives.txt` にある国・地域の形容詞。同じ形（大文字で始まる形）で書いたときだけ。
- `vocabulary/allowed_words.txt` にある語。

## ファイル

| ファイル | 内容 |
| --- | --- |
| `ngsl/NGSL_12_lemmatized_for_research.csv` | NGSL 1.2 の研究用。考えられる活用形をすべて含む |
| `ngsl/NGSL_12_lemmatized_for_teaching.csv` | NGSL 1.2 の教育用。よく使われる活用形だけ |
| `ngsl/SUP_lemmatized.csv` | NGSL の補足リスト（曜日・月・数詞など52語） |
| `cefrj/cefrj-vocabulary-profile-1.5.csv` | CEFR-J Wordlist 1.5。見出し語・品詞・CEFR の段階（A1〜B2） |
| `generated/excluded_nouns.csv` | NGSL 外の名詞のうち、NGSL 外の動詞・形容詞・副詞と関係があるため範囲の外とするもの（約10,000語）と、関係のある語。関係は Open English WordNet 2025 の derivation と pertainym。同じ形の語（名詞の hike と動詞の hike）と、名詞どうしの関係は数えない |
| `generated/country_adjectives.txt` | 国・地域の形容詞（Chinese・Kenyan など324語）。英語版 Wikipedia の記事「List of adjectival and demonymic forms for countries and nations」（版 1384750644）の表の Adjectivals の列の値を、1語ずつに分けたもの（South African は South と African） |
| `vocabulary/allowed_words.txt` | 語のチェックの誤り（品詞の取り違えなど）を直すため、品詞にかかわらず許す語。手で直す |
| `wordnet/english-wordnet-2025.xml.gz` | Open English WordNet 2025（約11MB）。`generated/excluded_nouns.csv` の元データ。https://github.com/globalwordnet/english-wordnet/releases/tag/2025-edition から取った（2026-11-14 に取得） |
| `wikipedia/List_of_adjectival_and_demonymic_forms_for_countries_and_nations-1384750644.html` | 英語版 Wikipedia の記事の版 1384750644 の HTML。`generated/country_adjectives.txt` の元データ（2026-11-27 に1回だけ取得） |
| `tools/GradedEnglish.VocabularyBuilder/` | `generated/` の2つのファイルを作るプログラム |

graded-english-distill がダウンロードするのは語の一覧だけで、元データとプログラムは取らない。

## 一覧を作り直す

.NET 10 SDK を入れて、リポジトリのルートで次を実行する。

```
dotnet run --project tools/GradedEnglish.VocabularyBuilder
```

上の元データから `generated/excluded_nouns.csv` と `generated/country_adjectives.txt` を書き出す。毎回同じ結果になるので、
元データかプログラムを変えないかぎり、`git status` に差分は出ない。

## 元のリストの写しを置いている理由

graded-english-distill は、ダウンロードしたファイルを、ファイルの一覧にある SHA-256 と照らし合わせる。元のサイトから直接ダウンロードすると、
そちらでファイルが差し替えられたとき（版の更新や綴りの手直しなど）にハッシュが合わなくなり、ダウンロードが通らなくなる。差し替えられたリストは、そこから作ったデータとも食い違う。ここに置いているのは、データを作ったときのファイルで、
中身は変えていない。作った一覧の元データも、同じ理由で置いている。元のサイトで差し替えられたり、配布が止まったりしても、
一覧を作り直して確かめられるようにするためである。

CEFR-J Wordlist の利用条件には、再配布してよいかが書かれていない。写しを置いているのは上の理由のためだけである。
権利者から求められたら、すぐに取り下げる。

## 出典とライセンス

| データ | ライセンス | 出典 |
| --- | --- | --- |
| NGSL 1.2（`ngsl/`） | CC BY-SA 4.0 | Browne, C., Culligan, B., & Phillips, J. *The New General Service List* (version 1.2). https://www.newgeneralservicelist.com/ （2026-11-08 に取得） |
| CEFR-J Wordlist 1.5（`cefrj/`） | 独自の条件（研究・商用とも無料、出典の表示が要る。CC BY-SA ではない） | The CEFR-J Wordlist Version 1.5. Compiled by Yukio Tono, Tokyo University of Foreign Studies. 著作権は東京外国語大学 投野研究室。https://github.com/openlanguageprofiles/olp-en-cefrj （元の配布は http://www.cefr-j.org/download.html 、2026-11-14 に取得） |
| `generated/excluded_nouns.csv` | CC BY-SA 4.0 | NGSL 1.2 と Open English WordNet 2025（McCrae, J. P., et al.、CC BY 4.0、https://github.com/globalwordnet/english-wordnet）から作った。NGSL を加工したものなので、同じライセンスにする |
| `generated/country_adjectives.txt` | CC BY-SA 4.0 | https://en.wikipedia.org/wiki/List_of_adjectival_and_demonymic_forms_for_countries_and_nations の表から作った（版 1384750644、Wikipedia の寄稿者による。執筆者はページの履歴に載っている） |
| `vocabulary/allowed_words.txt` | CC BY-SA 4.0 | solitarywalker が作った |
| Open English WordNet 2025（`wordnet/`） | CC BY 4.0 | McCrae, J. P., et al. Open English WordNet. https://github.com/globalwordnet/english-wordnet |
| Wikipedia の記事（`wikipedia/`） | CC BY-SA 4.0 | Wikipedia の寄稿者。https://en.wikipedia.org/wiki/List_of_adjectival_and_demonymic_forms_for_countries_and_nations （版 1384750644、執筆者はページの履歴に載っている） |
| `tools/` | MIT License（`tools/LICENSE`） | solitarywalker が作った |

CC BY-SA 4.0：https://creativecommons.org/licenses/by-sa/4.0/

## 版

版ごとにタグ（`v1`、`v2` …）を打つ。一覧を使うプログラムは、ダウンロードするタグのファイルの SHA-256 を持っているので、打ったタグの中身は変えない。
どれかのファイルを変えたら、新しいタグとして出す。

## AI で作ったもの

この README と `README_JP.md`、`tools/` のプログラム、ファイルの頭のコメントは、AI（Claude）の助けを借りて書いた。AI を使ったコミットには `Co-Authored-By` の行を付けている。
