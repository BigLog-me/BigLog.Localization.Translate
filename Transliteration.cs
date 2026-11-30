namespace BigLog.Localization.Translate
{
    public static partial class Transliteration
    {
        /// <summary>
        /// Transliteration of text from one alphabet to another
        /// </summary>
        /// <param name="Text"></param>
        /// <param name="Source"></param>
        /// <param name="Target"></param>
        /// <returns></returns>
        public static string Transliterate(string Text, string Source, string Target)
        {
            List<(string, string)>? Transliterator = FindTransliterator(Source, Target);
            if (Transliterator.Count == 0) return string.Empty;
            else return Transliterate(Text, Transliterator);
        }
        /// <summary>
        /// Transliteration tool search
        /// </summary>
        /// <param name="Source"></param>
        /// <param name="Target"></param>
        /// <returns></returns>
        public static List<(string, string)> FindTransliterator(string Source, string Target)
        {
            List<(string, string)>? Trans = Transliterator.FirstOrDefault(r => r.Count > 0 &&
            ((r[0].Item1.Equals(Source, StringComparison.InvariantCultureIgnoreCase) && r[0].Item2.Equals(Target, StringComparison.InvariantCultureIgnoreCase)) ||
            (r[0].Item1.Equals(Target, StringComparison.InvariantCultureIgnoreCase) && r[0].Item2.Equals(Source, StringComparison.InvariantCultureIgnoreCase))));
            if (Trans == null) return [];
            Trans = Trans[0].Item1.Equals(Source, StringComparison.InvariantCultureIgnoreCase) ?
                Trans[1..] :
                [.. Trans[1..].Select(r => (r.Item2, r.Item1))];
            return [.. Trans.OrderByDescending(r => r.Item1.Length)]; // sorting by the length of letter combinations
        }
        /// <summary>
        /// Transliteration using a transliterator
        /// </summary>
        /// <param name="Transliterator"></param>
        /// <param name="Text"></param>
        /// <returns></returns>
        public static string Transliterate(string Text, List<(string, string)> Transliterator)
        {
            string Result = string.Empty;
            while (Text.Length > 0)
            {
                (string, string) LetterCombination = Transliterator.FirstOrDefault(r => Text.StartsWith(r.Item1));
                if (LetterCombination.Item1 == null)
                {
                    Result += Text[0];
                    Text = Text[1..];
                }
                else
                {
                    Result += LetterCombination.Item2;
                    Text = Text[LetterCombination.Item1.Length..];
                }
            }
            return Result;
        }
        /// <summary>
        /// Correction of characters that are used by machine translators but not by humans
        /// </summary>
        /// <param name="Text"></param>
        /// <param name="Language"></param>
        /// <returns></returns>
        public static string CorrectDefinitelyStrangeLetters(string Text, string Language)
        {
            if (Text.Contains(Convert.ToChar(8212)))
                Text = Text.Replace(Convert.ToChar(8212), '-');
            if (Language.Equals("ru", StringComparison.InvariantCultureIgnoreCase))
                return Text.Replace('Ё', 'Е').Replace('ё', 'е');
            else return Text;
        }
        /// <summary>
        /// Attempt to transliterate empty texts
        /// </summary>
        /// <param name="row"></param>
        /// <param name="TemplateField"></param>
        /// <param name="prefix"></param>
        /// <param name="TargetCultures"></param>
        /// <param name="Cultures"></param>
        /// <returns></returns>
        public static List<TranslateResult> TransliterateTexts(Dictionary<string, string> Sources, string Target)
        {
            List<TranslateResult> Results = [];
            foreach (KeyValuePair<string, string> pair in Sources)
            {
                // Find a suitable source culture for transliteration
                List<(string, string)> Transliterator = FindTransliterator(pair.Key, Target);
                if (Transliterator.Count == 0) continue;
                // Transliterate
                string TrasliteratedText = Transliterate(pair.Value, Transliterator);
                Results.Add(new() { Text = TrasliteratedText, Score = 1, Sources = [$"{Transliterator[0].Item1}→{Transliterator[0].Item2} " + pair.Key] });
            }
            return Results;
        }
        /// <summary>
        /// An attempt to transliterate texts for several target cultures
        /// </summary>
        /// <param name="Sources"></param>
        /// <param name="TargetCultures"></param>
        /// <returns></returns>
        public static bool TransliterateEmptyTexts(this Dictionary<string, string> Sources, string[] TargetCultures)
        {
            foreach (string Target in TargetCultures)
            {
                foreach (KeyValuePair<string, string> Source in Sources)
                {
                    // Find a suitable source culture for transliteration
                    List<(string, string)> Transliterator = FindTransliterator(Source.Key, Target);
                    if (Transliterator.Count == 0 || string.IsNullOrEmpty(Source.Value)) continue;
                    // Transliterate
                    string TrasliteratedText = Transliterate(Source.Value, Transliterator);
                    if (!Sources.TryAdd(Target, TrasliteratedText)) 
                        Sources[Target] = TrasliteratedText;
                    break;
                }
            }
            return !TargetCultures.Any(r => !Sources.ContainsKey(r));
        }
    }
}
