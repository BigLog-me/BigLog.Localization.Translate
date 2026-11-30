using BigLog.Localization.Translate.Deepl;
using BigLog.Localization.Translate.GoogleTranslate;
using BigLog.Localization.Translate.MicrosoftTranslate;
using DeepL;
using DeepL.Model;
using System.Net;

namespace BigLog.Localization.Translate
{
    public class TranslatorBase(IGoogleTranslator? GoogleTranslator = null,
        IMicrosoftTranslator? MicrosoftTranslator = null, IDeeplTranslator? DeeplTranslator = null) : ITranslatorBase
    {
        /// <summary>
        /// Obtain translation options for a single text from multiple languages ​​using Deepl, Microsoft and Google, 
        /// then sort them by reliability (based on frequency of occurrence) and alphabetically.
        /// </summary>
        /// <param name="CultureId"></param>
        /// <param name="IsHtmlAllowed"></param>
        /// <param name="Sources"></param>
        /// <returns></returns>
        public async Task<List<TranslateResult>> MultiLanguageTranslate(string CultureId, bool IsHtmlAllowed, 
            Dictionary<string, string> Sources, CancellationToken token = default)
        {
            List<TranslateResult> Results = [];
            bool TargetLanguageNotListed = false;
            foreach (KeyValuePair<string, string> pair in Sources)
            {
                if (MicrosoftTranslator != null)
                {
                    Languages? MicrosoftLanguages = await MicrosoftTranslator.GetLanguages(token);
                    if (MicrosoftLanguages != null &&
                    MicrosoftLanguages.Translation.Any(r => r.Key.Equals(pair.Key, StringComparison.CurrentCultureIgnoreCase)))
                    {
                        TargetLanguageNotListed = !MicrosoftLanguages.Translation.Any(r => r.Key.Equals(CultureId, StringComparison.InvariantCultureIgnoreCase));
                        if (!TargetLanguageNotListed)
                            try
                            {
                                TranslationResult? MicrosoftResult = await MicrosoftTranslator.Translate(CultureId, string.IsNullOrEmpty(pair.Key) ?
                                    null : pair.Key, IsHtmlAllowed, pair.Value, token);
                                if (MicrosoftResult != null)
                                    foreach (Translation trans in MicrosoftResult.Translations)
                                    {
                                        trans.Text = WebUtility.HtmlDecode(Transliteration.CorrectDefinitelyStrangeLetters(trans.Text, trans.To));
                                        TranslateResult? result = Results.FirstOrDefault(r => r.Text == trans.Text);
                                        if (result == null)
                                            Results.Add(new() { Text = trans.Text, Score = 1, Sources = ["Microsoft " + pair.Key] });
                                        else
                                        {
                                            result.Score += 1;
                                            result.Sources.Add("Microsoft " + pair.Key);
                                        }
                                    }
                            }
                            catch (Exception ex)
                            { }
                    }
                }
                if (GoogleTranslator != null)
                {
                    IList<Google.Cloud.Translation.V2.Language> GoogleLanguages = await GoogleTranslator.GetLanguages(null, token);
                    if (GoogleLanguages.Any(r => r.Code.Equals(pair.Key, StringComparison.CurrentCultureIgnoreCase)))
                    {
                        TargetLanguageNotListed = !GoogleLanguages.Any(r => r.Code.Equals(CultureId, StringComparison.CurrentCultureIgnoreCase));
                        if (!TargetLanguageNotListed)
                            try
                            {
                                Google.Cloud.Translation.V2.TranslationResult? GoogleResult = await GoogleTranslator.Translate(CultureId, string.IsNullOrEmpty(pair.Key) ?
                                    null : pair.Key, IsHtmlAllowed, pair.Value, token);
                                if (GoogleResult != null)
                                {
                                    string Text = WebUtility.HtmlDecode(GoogleResult.TranslatedText);
                                    TranslateResult? result = Results.FirstOrDefault(r => r.Text == Text);
                                    if (result == null)
                                        Results.Add(new() { Text = GoogleResult.TranslatedText, Score = 1, Sources = ["Google " + pair.Key] });
                                    else
                                    {
                                        result.Score += 1;
                                        result.Sources.Add("Google " + pair.Key);
                                    }
                                }
                            }
                            catch (Exception ex)
                            { }
                    }
                }
                if (DeeplTranslator != null)
                {
                    SourceLanguage[] SourceLanguages = await DeeplTranslator.GetSourceLanguages(token);
                    TargetLanguage[] TargetLanguages = await DeeplTranslator.GetTargetLanguages(token);
                    if (TargetLanguages.Length > 0 && SourceLanguages.Any(r => r.Code.Equals(pair.Key, StringComparison.InvariantCultureIgnoreCase)))
                    {
                        TargetLanguageNotListed = !TargetLanguages.Any(r => r.Code.Equals(CultureId, StringComparison.InvariantCultureIgnoreCase));
                        if (!TargetLanguageNotListed)
                            try
                            {
                                DeepL.Model.TextResult? DeeplResult = await DeeplTranslator.Translate(CultureId, string.IsNullOrEmpty(pair.Key) ?
                                    null : pair.Key, IsHtmlAllowed, pair.Value, token);
                                if (DeeplResult != null)
                                {
                                    string Text = WebUtility.HtmlDecode(DeeplResult.Text);
                                    TranslateResult? result = Results.FirstOrDefault(r => r.Text == Text);
                                    if (result == null)
                                        Results.Add(new() { Text = DeeplResult.Text, Score = 1, Sources = ["DeepL " + pair.Key] });
                                    else
                                    {
                                        result.Score += 1;
                                        result.Sources.Add("DeepL " + pair.Key);
                                    }
                                }
                            }
                            catch (Exception ex)
                            { }
                    }
                }
            }
            if (TargetLanguageNotListed)
                Results.AddRange(Transliteration.TransliterateTexts(Sources, CultureId));
            return [.. Results.OrderByDescending(r => r.Score).ThenBy(r => r.Text)];
        }
        /// <summary>
        /// Obtain all translation variants for the required languages ​​from a single source, for the purpose of automated substitution
        /// </summary>
        /// <param name="EmptyTargetCultures"></param>
        /// <param name="IsHtmlAllowed"></param>
        /// <param name="Source"></param>
        /// <returns></returns>
        public async Task<(bool IsSuccess, string Message, Dictionary<string, string> Texts)> TranslateEmptyTexts(string[] EmptyTargetCultures, 
            bool IsHtmlAllowed, string Source, CancellationToken token = default)
        {
            TranslationResult[] MicrosoftResult = [];
            bool IsSuccess = false;
            string Message = string.Empty;
            Dictionary<string, string> Texts = [];
            if (MicrosoftTranslator != null)
            {
                MicrosoftTranslate.Language? MsLanguage = null;
                try
                {
                    // throw new Exception(); 
                    MicrosoftResult = await MicrosoftTranslator.Translate(EmptyTargetCultures, null, IsHtmlAllowed, token, Source);
                    IsSuccess = true;
                    MsLanguage = await MicrosoftTranslator.Language(MicrosoftResult[0].DetectedLanguage.Language, token);
                    if (MsLanguage != null)
                        Message = "<i>" + Source + "</i><br />" + string.Format("Translated with Microsoft, detected language {0}, {1}, {2} with score {3}",
                            MicrosoftResult[0].DetectedLanguage.Language, MsLanguage.Name, MsLanguage.NativeName, MicrosoftResult[0].DetectedLanguage.Score.ToString("p0"));
                }
                catch (Exception ex)
                {
                    // Here an attempt at translation is made for all cultures simultaneously, and if an error arises, it is unclear in which language it occurred.
                    Message = "Failed to translate with Microsoft Translator." + " " + ex.Message.TrimEnd('.') + '.';
                }
            }
            if (IsSuccess && MicrosoftResult.Length > 0)
                foreach (string culture in EmptyTargetCultures)
                {
                    string? Text = Transliteration.CorrectDefinitelyStrangeLetters(WebUtility.HtmlDecode(MicrosoftResult[0].Translations
                        .FirstOrDefault(r => r.To.Equals(culture, StringComparison.InvariantCultureIgnoreCase))?.Text) ?? string.Empty, culture);
                    Texts.Add(culture, Text);
                    if (!string.IsNullOrEmpty(Text)) EmptyTargetCultures = [.. EmptyTargetCultures.Except([culture])];
                }
            if (GoogleTranslator != null)
            {
                string? GLanguage = null;
                foreach (string culture in EmptyTargetCultures)
                {
                    try
                    {
                        Google.Cloud.Translation.V2.TranslationResult? GoogleResult = await GoogleTranslator.Translate(culture, null, IsHtmlAllowed, Source, token);
                        if (GoogleResult != null)
                        {
                            string? Text = WebUtility.HtmlDecode(GoogleResult.TranslatedText);
                            Texts.Add(culture, Text); 
                            if (!string.IsNullOrEmpty(Text)) EmptyTargetCultures = [.. EmptyTargetCultures.Except([culture])];
                            if (string.IsNullOrEmpty(GLanguage))
                            {
                                GLanguage = GoogleTranslator.Language(GoogleResult.DetectedSourceLanguage);
                                if (!string.IsNullOrEmpty(GLanguage))
                                    Message = "<i>" + Source + "</i><br />" + string.Format("Translated with Google, detected language {0}, {1}",
                                        GoogleResult.DetectedSourceLanguage, GLanguage);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Message = string.Format("Failed to translate the value for culture {0} with Google Cloud.", culture) + " " +
                            ex.Message.TrimEnd('.') + '.';
                    }
                }
            }
            if (EmptyTargetCultures.Length > 0 && DeeplTranslator != null)
            {
                string? DLanguage = null;
                foreach (string culture in EmptyTargetCultures)
                {
                    try
                    {
                        DeepL.Model.TextResult? DeeplResult = await DeeplTranslator.Translate(culture, null, IsHtmlAllowed, Source, token);
                        if (DeeplResult != null)
                        {
                            string? Text = WebUtility.HtmlDecode(DeeplResult.Text);
                            Texts.Add(culture, Text);
                            if (!string.IsNullOrEmpty(Text)) EmptyTargetCultures = [.. EmptyTargetCultures.Except([culture])];
                            if (string.IsNullOrEmpty(DLanguage))
                            {
                                DLanguage = DeeplResult.DetectedSourceLanguageCode;
                                if (!string.IsNullOrEmpty(DLanguage))
                                    Message = "<i>" + Source + "</i><br />" + string.Format("Translated with DeepL, detected language {0}", DLanguage);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Message = string.Format("Failed to translate the value for culture {0} with Google Cloud.", culture) + " " +
                            ex.Message.TrimEnd('.') + '.';
                    }
                }
            }
            // Here, the translation is performed into each language in turn, and the source of the error is clear:
            // it is the target language’s culture. Trying to transliterate to that language from all the available source languages.
            foreach (string culture in EmptyTargetCultures)
            {
                if (Texts.TransliterateEmptyTexts([culture]))
                    Message += (Message.Length == 0 ? null : " ") + string.Format("Value for culture {0} is transliterated.", culture);
            }
            return (IsSuccess, Message, Texts);
        }
    }
}
