module Analyzer

open System

// Immutable record holding all results
type AnalysisResult =
    { Words: int
      Sentences: int
      Paragraphs: int
      AvgSentenceLength: float
      TopWords: (string * int) list }

// ---------- Words ----------
let private separators =
    [| ' '; '\t'; '\r'; '\n'; ','; ';'; ':'; '.'; '!'; '?'; '"'; '('; ')'; '-' |]

let splitWords (text: string) : string seq =
    text.Split(separators, StringSplitOptions.RemoveEmptyEntries)
    |> Seq.map (fun w -> w.ToLowerInvariant().Trim('\''))
    |> Seq.filter (fun w -> w <> "")

// ---------- Sentences (pattern matching on each character) ----------
let countSentences (text: string) : int =
    let count, inSentence =
        text
        |> Seq.fold
            (fun (count, inSentence) c ->
                match c with
                | '.' | '!' | '?' -> if inSentence then (count + 1, false) else (count, false)
                | c when Char.IsLetterOrDigit c -> (count, true)
                | _ -> (count, inSentence))
            (0, false)
    if inSentence then count + 1 else count

// ---------- Paragraphs (separated by blank lines) ----------
let countParagraphs (text: string) : int =
    text.Replace("\r\n", "\n").Split([| "\n\n" |], StringSplitOptions.RemoveEmptyEntries)
    |> Seq.filter (fun p -> not (String.IsNullOrWhiteSpace p))
    |> Seq.length

// ---------- Word frequency ----------
let wordFrequency (words: string seq) : (string * int) list =
    words
    |> Seq.countBy id
    |> Seq.sortByDescending snd
    |> Seq.toList

// ---------- Readability: average sentence length ----------
let averageSentenceLength (wordCount: int) (sentenceCount: int) : float =
    match sentenceCount with
    | 0 -> 0.0
    | n -> float wordCount / float n

// ---------- Main analysis ----------
let analyze (topN: int) (text: string) : AnalysisResult =
    match text.Trim() with
    | "" ->
        { Words = 0; Sentences = 0; Paragraphs = 0; AvgSentenceLength = 0.0; TopWords = [] }
    | _ ->
        let words = splitWords text |> Seq.toList
        let sentences = countSentences text
        { Words = words.Length
          Sentences = sentences
          Paragraphs = countParagraphs text
          AvgSentenceLength = averageSentenceLength words.Length sentences
          TopWords = wordFrequency words |> List.truncate topN }

// ---------- Output text ----------
let format (r: AnalysisResult) : string =
    let top =
        r.TopWords
        |> List.mapi (fun i (word, count) -> sprintf "%d. %s (%d)" (i + 1) word count)
    [ sprintf "Words: %d" r.Words
      sprintf "Sentences: %d" r.Sentences
      sprintf "Paragraphs: %d" r.Paragraphs
      sprintf "Average sentence length: %.2f words" r.AvgSentenceLength
      ""
      "Most frequent words:" ]
    @ top
    |> String.concat Environment.NewLine