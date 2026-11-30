using Microsoft.Extensions.Configuration;
using System.Net.Mime;
using System.Text;
using System.Text.Json;

namespace BigLog.Localization.Translate.MicrosoftTranslate
{
    // Microsoft Translator documentation
    // https://docs.microsoft.com/azure/cognitive-services/translator/reference/v3-0-translate
    // Request limits https://learn.microsoft.com/uk-ua/azure/cognitive-services/translator/request-limits

    public class MicrosoftTranslator : IMicrosoftTranslator
    {
        private readonly string Region;
        private readonly string Key;
        private readonly string Key1;
        private readonly string EndPoint;
        private Languages? Languages;
        private readonly HttpClient HttpClient;
        public MicrosoftTranslator(IConfiguration Config, IHttpClientFactory HttpClientFactory)
        {
            HttpClient = HttpClientFactory.CreateClient();
            Region = Config["Microsoft:Translator:Region"] ?? string.Empty;
            Key = Config["Microsoft:Translator:Key"] ?? string.Empty;
            Key1 = Config["Microsoft:Translator:Key1"] ?? string.Empty;
            EndPoint = Config["Microsoft:Translator:EndPoint"] ?? string.Empty;
            if (string.IsNullOrEmpty(Region) || (string.IsNullOrEmpty(Key) && string.IsNullOrEmpty(Key1)) || string.IsNullOrEmpty(EndPoint))
                throw new Exception("Microsoft.Translator environment variables are not setted.");
        }
        /// <summary>
        /// languages GET Returns the set of languages currently supported by the translation, transliteration, and dictionary methods.
        /// This request doesn't require authentication headers and you don't need a Translator resource to view the supported language set.
        /// https://learn.microsoft.com/uk-ua/azure/cognitive-services/translator/reference/v3-0-languages
        /// List of languages ​​available for translation
        /// </summary>
        /// <returns></returns>
        public async Task<Languages?> GetLanguages(CancellationToken token = default)
        {
            string route = "/languages?api-version=3.0";
            using HttpRequestMessage request = new()
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri(EndPoint + route)
            };
            HttpResponseMessage response = await HttpClient.SendAsync(request, token);
            if (!response.IsSuccessStatusCode)
                throw new Exception($"Status code: {response.StatusCode}. Message: {response.ReasonPhrase}");
            string result = await response.Content.ReadAsStringAsync(token);
            Languages? languages = JsonSerializer.Deserialize<Languages>(result);
            return languages;
        }
        /// <summary>
        /// translate POST    Translate specified source language text into the target language text
        /// https://learn.microsoft.com/uk-ua/azure/cognitive-services/translator/reference/v3-0-translate
        /// Translation from one language into another or into several languages
        /// </summary>
        /// <param name="sourceText"></param>
        /// <returns></returns>
        public async Task<TranslationResult[]> Translate(string[] TargetCultures, string? SourceCulture, bool IsHtml, CancellationToken token, params string[] SourceTexts)
        {
            if (SourceTexts.Length == 0 || TargetCultures.Length == 0) return [];
            Languages ??= await GetLanguages(token);
            if (Languages == null || Languages.Translation.Count == 0)
                throw new Exception("Failed to load language data from Microsoft Translation Service");
            if (SourceCulture != null && !Languages.Translation.Any(r => r.Key.Equals(SourceCulture, StringComparison.CurrentCultureIgnoreCase)))
                throw new Exception($"The source language is not listed in Microsoft Translation language list"); // можно изменить, чтобы запрос был возможен и по имени языка
            TargetCultures = [.. Languages.Translation.Where(r => TargetCultures.ToList().Contains(r.Key, StringComparer.InvariantCultureIgnoreCase)).Select(r => r.Key)]; // можно изменить, чтобы запрос был возможен и по имени языка
            if (TargetCultures.Length == 0)
                throw new Exception($"The target language is not listed in Microsoft Translation language list");
            string route = "/translate?api-version=3.0";
            foreach (string targetCulture in TargetCultures) // &to=de&to=it&to=ja&to=th
            {
                route += "&to=" + targetCulture;
            }
            if (!string.IsNullOrEmpty(SourceCulture)) route += "&from=" + SourceCulture;
            if (IsHtml) route += "&textType=html";
            string result = await OcpPost([.. SourceTexts.Select(r => new { Text = r })], route, token); // new object[] { new { Text = @"こんにちは" } }
            TranslationResult[]? DeserializedOutput = JsonSerializer.Deserialize<TranslationResult[]>(result);
            return DeserializedOutput ?? [];
        }
        async Task<TranslationResult?> IMicrosoftTranslator.Translate(string TargetCulture, string? SourceCulture, bool IsHtml, string SourceText, CancellationToken token)
        {
            TranslationResult[]? result = await Translate([TargetCulture], SourceCulture, IsHtml, token, SourceText);
            if (result == null || result.Length == 0) return null;
            return result[0];
        }
        /// <summary>
        /// transliterate POST    Map source language script or alphabet to a target language script or alphabet
        /// https://learn.microsoft.com/uk-ua/azure/cognitive-services/translator/reference/v3-0-transliterate
        /// Transliteration of text from one alphabet to another
        /// </summary>
        /// <param name="Language"></param>
        /// <param name="FromScript"></param>
        /// <param name="ToScript"></param>
        /// <param name="SourceTexts"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        async Task<TextResult[]> IMicrosoftTranslator.Transliterate(string Language, string FromScript, string ToScript, CancellationToken token, params string[] SourceTexts)
        {
            if (SourceTexts.Length == 0) return [];
            Languages ??= await GetLanguages(token);
            if (Languages == null)
                throw new Exception("Failed to load language data from Microsoft Translation Service");
            Language? TrLang = Languages.Transliteration.FirstOrDefault(r => r.Key.Equals(Language, StringComparison.CurrentCultureIgnoreCase)).Value ??
                throw new Exception($"The language is not listed in Microsoft Transliteration language list");
            Language? FromScr = TrLang.Scripts.FirstOrDefault(r => r.Code.Equals(FromScript, StringComparison.CurrentCultureIgnoreCase)) ??
                throw new Exception($"The source script is not listed in Microsoft script list for selected language");
            Language? ToScr = FromScr.ToScripts.FirstOrDefault(r => r.Code.Equals(ToScript, StringComparison.CurrentCultureIgnoreCase));
            if (FromScr == null) // It can be modified so that queries can also be made using the name of the alphabet
                throw new Exception($"The target script is not listed in Microsoft script list for selected source script and the language");
            string route = $"/transliterate?api-version=3.0&language={Language}&fromScript={FromScript}&toScript={ToScript}"; // "/transliterate?api-version=3.0&language=ja&fromScript=jpan&toScript=latn"
            string result = await OcpPost([.. SourceTexts.Select(r => new { Text = r })], route, token); // new object[] { new { Text = @"こんにちは" } }
            TextResult[]? DeserializedOutput = JsonSerializer.Deserialize<TextResult[]>(result);
            return DeserializedOutput ?? [];
        }
        /// <summary>
        /// Пост-запрос на OCP
        /// </summary>
        /// <param name="Body"></param>
        /// <param name="route"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        private async Task<string> OcpPost(object[] Body, string route, CancellationToken token)
        {
            string requestBody = JsonSerializer.Serialize(Body);
            using HttpRequestMessage request = new()
            {
                Method = HttpMethod.Post,
                RequestUri = new Uri(EndPoint + route),
                Content = new StringContent(requestBody, Encoding.UTF8, MediaTypeNames.Application.Json)
            };
            request.Headers.Add("Ocp-Apim-Subscription-Key", string.IsNullOrEmpty(Key) ? Key1 : Key);
            request.Headers.Add("Ocp-Apim-Subscription-Region", Region);
            HttpResponseMessage response = await HttpClient.SendAsync(request, token).ConfigureAwait(false);
            if (!response.IsSuccessStatusCode)
                throw new Exception($"Status code: {response.StatusCode}. Message: {response.ReasonPhrase}");
            return await response.Content.ReadAsStringAsync(token);
        }

        /// <summary>
        /// detect POST    Identify the source language
        /// https://docs.microsoft.com/azure/cognitive-services/translator/reference/v3-0-detect
        /// </summary>
        /// <param name="SourceText"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        async Task<DetectResult[]> IMicrosoftTranslator.Detect(string? SourceText, CancellationToken token)
        {
            if (string.IsNullOrEmpty(SourceText)) return [];
            string route = "/detect?api-version=3.0";
            string result = await OcpPost([new { Text = SourceText }], route, token);
            DetectResult[]? DeserializedOutput = JsonSerializer.Deserialize<DetectResult[]>(result);
            return DeserializedOutput ?? [];
        }
        /// <summary>
        /// breakSentence POST    Returns an array of integers representing the length of sentences in a source text
        /// https://learn.microsoft.com/uk-ua/azure/cognitive-services/translator/reference/v3-0-break-sentence
        /// Breaking text into sentences
        /// </summary>
        /// <param name="SourceText"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        async Task<BreakSentenceResult[]> IMicrosoftTranslator.BreakSentence(string? SourceText, CancellationToken token)
        {
            if (string.IsNullOrEmpty(SourceText)) return [];
            string route = "/breaksentence?api-version=3.0";
            string result = await OcpPost([new { Text = SourceText }], route, token);
            BreakSentenceResult[]? DeserializedOutput = JsonSerializer.Deserialize<BreakSentenceResult[]>(result);
            return DeserializedOutput ?? [];
        }
        /// <summary>
        /// dictionary/lookup POST    Returns alternatives for single word translations
        /// https://learn.microsoft.com/uk-ua/azure/cognitive-services/translator/reference/v3-0-dictionary-lookup
        /// </summary>
        /// <param name="SourceCulture"></param>
        /// <param name="TargetCulture"></param>
        /// <param name="Texts"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        async Task<DictionaryResult[]> IMicrosoftTranslator.DictionaryLookup(string SourceCulture, string TargetCulture, CancellationToken token, params string[] Texts)
        {
            if (Texts.Length == 0) return [];
            if (Texts.Length > 10)
                throw new Exception($"It is not allowed to request more than 10 sentencies per one request");
            Languages ??= await GetLanguages(token);
            if (Languages == null)
                throw new Exception("Failed to load language data from Microsoft Translation Service");
            Language? DicLang = Languages.Dictionary.FirstOrDefault(r => r.Key.Equals(SourceCulture, StringComparison.CurrentCultureIgnoreCase)).Value ??
                throw new Exception($"The source language is not listed in Microsoft Dictionary language list");
            Language? TargetDic = DicLang.Translations.FirstOrDefault(r => r.Code.Equals(TargetCulture, StringComparison.CurrentCultureIgnoreCase)) ??
                throw new Exception($"The target language is not listed in Microsoft Dictionary taget languages for selected source language");
            string route = $"/dictionary/lookup?api-version=3.0?from={SourceCulture}&to={TargetCulture}";
            string result = await OcpPost([.. Texts.Select(r => new { Text = r })], route, token);
            DictionaryResult[]? DeserializedOutput = JsonSerializer.Deserialize<DictionaryResult[]>(result);
            return DeserializedOutput ?? [];
        }
        /// <summary>
        /// dictionary/examples POST    Returns how a term is used in context
        /// https://learn.microsoft.com/uk-ua/azure/cognitive-services/translator/reference/v3-0-dictionary-examples
        /// </summary>
        /// <param name="SourceCulture"></param>
        /// <param name="TargetCulture"></param>
        /// <param name="TextTranslations">Text: A string specifying the term to lookup. This should be the value of a normalizedText field from the back-translations of a previous Dictionary lookup request. 
        /// It can also be the value of the normalizedSource field.
        /// Translation: A string specifying the translated text previously returned by the Dictionary lookup operation. 
        /// This should be the value from the normalizedTarget field in the translations list of the Dictionary lookup response. 
        /// The service will return examples for the specific source-target word-pair</param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        async Task<DictExampleResult[]> IMicrosoftTranslator.DictionaryExamples(string SourceCulture, string TargetCulture,
            CancellationToken token, params KeyValuePair<string, string>[] TextTranslations)
        {
            if (TextTranslations.Length == 0) return [];
            // The request is applied only after DictionaryLookup, so there is no sense to check the source and target cultures.
            string route = $"/dictionary/examples?api-version=3.0&from={SourceCulture}&to={TargetCulture}";
            string result = await OcpPost([.. TextTranslations.Select(r => new { Text = r.Key, Translation = r.Value })], route, token);
            DictExampleResult[]? DeserializedOutput = JsonSerializer.Deserialize<DictExampleResult[]>(result);
            return DeserializedOutput ?? [];
        }
        /// <summary>
        /// Find information about a language using its code
        /// </summary>
        /// <param name="Culture"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        async Task<Language?> IMicrosoftTranslator.Language(string Culture, CancellationToken token)
        {
            Languages ??= await GetLanguages(token);
            if (Languages == null)
                throw new Exception("Failed to load language data from Microsoft Translation Service");
            return Languages.Translation.FirstOrDefault(r => r.Key.Equals(Culture, StringComparison.CurrentCultureIgnoreCase)).Value;
        }
    }
}
