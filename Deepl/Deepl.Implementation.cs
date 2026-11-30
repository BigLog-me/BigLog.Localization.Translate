using DeepL;
using DeepL.Model;
using Microsoft.Extensions.Configuration;
using TextResult = DeepL.Model.TextResult;

namespace BigLog.Localization.Translate.Deepl
{
    /// <summary>
    /// A DeepL subscription allows you to use your own terminology and glossaries, adjust the formality of the text, and more.
    /// Only two types of requests are enabled; document translation, the creation and editing of glossaries and styles, and translation memory management are not enabled.
    /// Manual https://developers.deepl.com/api-reference/translate/request-translation
    /// Library https://github.com/DeepL/deepl-dotnet/blob/main/README.md
    /// </summary>
    public class DeeplTranslator : IDeeplTranslator
    {
        private DeepLClient DeepLClient { get; set; }
        public SourceLanguage[]? SourceLanguages { get; private set; }
        public TargetLanguage[]? TargetLanguages { get; private set; }

        private readonly TextTranslateOptions DefaultOptions = new()
        {
            SentenceSplittingMode = SentenceSplittingMode.All,
            PreserveFormatting = false,
            Formality = Formality.Default,
            Glossary = null,
            StyleRule = null,
            Context = null,
            ModelType = ModelType.QualityOptimized,
            TagHandling = "html",
        };
        public DeeplTranslator(IConfiguration Config)
        {
            string authKey = Config["Deepl:Key"] ?? string.Empty;
            if (string.IsNullOrEmpty(authKey))
                throw new Exception("{Deepl} auth key is not setted.");
            DeepLClientOptions options = new()
            {
                appInfo = new AppInfo { AppName = "BigLog.Localization", AppVersion = "0.1.2" }
            };
            DeepLClient = new(authKey, options);
        }

        public async Task<SourceLanguage[]> GetSourceLanguages(CancellationToken token = default)
        {
            SourceLanguages ??= await DeepLClient.GetSourceLanguagesAsync(token);
            return SourceLanguages;
        }
        public async Task<TargetLanguage[]> GetTargetLanguages(CancellationToken token = default)
        {
            TargetLanguages ??= await DeepLClient.GetTargetLanguagesAsync(token);
            return TargetLanguages;
        }
        /// <summary>
        /// POST https://api.deepl.com/v2/translate
        /// Text translation
        /// </summary>
        /// <param name="TargetCulture"></param>
        /// <param name="SourceCulture"></param>
        /// <param name="IsHtml"></param>
        /// <param name="token"></param>
        /// <param name="SourceTexts"></param>
        /// <returns></returns>
        public async Task<TextResult> Translate(string TargetCulture, string? SourceCulture, bool IsHtml, string SourceText, CancellationToken token = default)
        {
            SourceLanguages ??= await DeepLClient.GetSourceLanguagesAsync(token);
            TargetLanguages ??= await DeepLClient.GetTargetLanguagesAsync(token);
            if (SourceCulture != null && !SourceLanguages.Any(r => r.Code.Equals(SourceCulture, StringComparison.InvariantCultureIgnoreCase)))
                throw new Exception($"The source language is not listed in Deepl language list");
            if (!TargetLanguages.Any(r => r.Code.Equals(TargetCulture, StringComparison.InvariantCultureIgnoreCase)))
                throw new Exception($"The target language is not listed in Deepl language list");

            TextTranslateOptions TranslateOptions = DefaultOptions;
            TranslateOptions.TagHandling = IsHtml ? "html" : null;
            TextResult TranslatedText = await DeepLClient.TranslateTextAsync(SourceText, SourceCulture, TargetCulture, TranslateOptions, token);
            return TranslatedText;
        }
        /// <summary>
        /// Text improvement
        /// </summary>
        /// <param name="SourceText"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<WriteResult> RephraseTextAsync(string SourceText, string CultureWithAccent, 
            WritingStyle WritingStyle = WritingStyle.Default, WritingTone WritingTone = WritingTone.Default, CancellationToken token = default)
        {
            if (WritingStyle != WritingStyle.Default && WritingTone != WritingTone.Default)
                throw new Exception($"Only one option style or tone could be set");
            TextRephraseOptions RephraseOptions;
            if (WritingStyle != WritingStyle.Default)
                RephraseOptions = new() { WritingStyle = WritingStyle.ToString()};
            else
                RephraseOptions = new() { WritingTone = WritingTone.ToString()};
            WriteResult Text = await DeepLClient.RephraseTextAsync(SourceText, CultureWithAccent, RephraseOptions, token);
            return Text;
        }
    }
}
