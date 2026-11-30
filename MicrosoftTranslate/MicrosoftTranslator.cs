using System.Text.Json.Serialization;

namespace BigLog.Localization.Translate.MicrosoftTranslate
{
    public interface IMicrosoftTranslator
    {
        Task<Languages?> GetLanguages(CancellationToken token = default);
        Task<TranslationResult?> Translate(string TargetCulture, string? SourceCulture, bool IsHtml, string SourceText, CancellationToken token = default);
        Task<TranslationResult[]> Translate(string[] TargetCultures, string? SourceCulture, bool IsHtml, CancellationToken token, params string[] SourceTexts);
        Task<DetectResult[]> Detect(string? SourceText, CancellationToken token = default);
        Task<BreakSentenceResult[]> BreakSentence(string? SourceText, CancellationToken token = default);
        Task<TextResult[]> Transliterate(string Language, string FromScript, string ToScript, CancellationToken token, params string[] SourceTexts);
        Task<DictionaryResult[]> DictionaryLookup(string SourceCulture, string TargetCulture, CancellationToken token, params string[] Texts);
        Task<DictExampleResult[]> DictionaryExamples(string SourceCulture, string TargetCulture, CancellationToken token, params KeyValuePair<string, string>[] TextTranslations);
        Task<Language?> Language(string Culture, CancellationToken token = default);
    }

    /// <summary>
    /// The C# classes that represents the JSON returned by the Translator Text API.
    /// </summary>
    public class TranslationResult
    {
        [JsonPropertyName("detectedLanguage")]
        public DetectedLanguage DetectedLanguage { get; set; } = new();
        [JsonPropertyName("text")]
        public TextResult Text { get; set; } = new();
        [JsonPropertyName("translations")]
        public Translation[] Translations { get; set; } = [];
    }
    public class DetectedLanguage
    {
        [JsonPropertyName("language")]
        public string Language { get; set; } = string.Empty;
        [JsonPropertyName("score")]
        public float Score { get; set; } = 0;
    }
    public class TextResult
    {
        [JsonPropertyName("text")]
        public string Text { get; set; } = string.Empty;
        [JsonPropertyName("script")]
        public string Script { get; set; } = string.Empty;
    }
    public class Translation
    {
        [JsonPropertyName("text")]
        public string Text { get; set; } = string.Empty;
        [JsonPropertyName("transliteration")]
        public TextResult Transliteration { get; set; } = new();
        [JsonPropertyName("to")]
        public string To { get; set; } = string.Empty;
        [JsonPropertyName("alignment")]
        public Alignment Alignment { get; set; } = new();
        [JsonPropertyName("sentLen")]
        public SentenceLength SentLen { get; set; } = new();
    }
    public class Alignment
    {
        [JsonPropertyName("proj")]
        public string Proj { get; set; } = string.Empty;
    }
    public class SentenceLength
    {
        [JsonPropertyName("srcSentLen")]
        public int[] SrcSentLen { get; set; } = [];
        [JsonPropertyName("transSentLen")]
        public int[] TransSentLen { get; set; } = [];
    }
    public class DetectResult
    {
        [JsonPropertyName("language")]
        public string Language { get; set; } = string.Empty;
        [JsonPropertyName("score")]
        public float Score { get; set; }
        [JsonPropertyName("isTranslationSupported")]
        public bool IsTranslationSupported { get; set; }
        [JsonPropertyName("isTransliterationSupported")]
        public bool IsTransliterationSupported { get; set; }
        [JsonPropertyName("alternatives")]
        public AltTranslations[] Alternatives { get; set; } = [];
    }
    public class AltTranslations
    {
        [JsonPropertyName("language")]
        public string Language { get; set; } = string.Empty;
        [JsonPropertyName("score")]
        public float Score { get; set; }
        [JsonPropertyName("isTranslationSupported")]
        public bool IsTranslationSupported { get; set; }
        [JsonPropertyName("isTransliterationSupported")]
        public bool IsTransliterationSupported { get; set; }
    }
    public class BreakSentenceResult
    {
        [JsonPropertyName("sentLen")]
        public int[] SentLen { get; set; } = [];
        [JsonPropertyName("detectedLanguage")]
        public DetectedLanguage DetectedLanguage { get; set; } = new();
    }
    public class Languages
    {
        [JsonPropertyName("translation")]
        public Dictionary<string, Language> Translation { get; set; } = [];
        [JsonPropertyName("transliteration")]
        public Dictionary<string, Language> Transliteration { get; set; } = [];
        [JsonPropertyName("dictionary")]
        public Dictionary<string, Language> Dictionary { get; set; } = [];
    }
    public class Language
    {
        [JsonPropertyName("code")]
        public string Code { get; set; } = string.Empty;
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;
        [JsonPropertyName("nativeName")]
        public string NativeName { get; set; } = string.Empty;
        [JsonPropertyName("dir")]
        public string Dir { get; set; } = string.Empty;
        [JsonPropertyName("translations")]
        public List<Language> Translations { get; set; } = [];
        [JsonPropertyName("scripts")]
        public List<Language> Scripts { get; set; } = [];
        [JsonPropertyName("toScripts")]
        public List<Language> ToScripts { get; set; } = [];
    }
    public class DictionaryResult
    {
        [JsonPropertyName("normalizedSource")]
        public string NormalizedSource { get; set; } = string.Empty;
        [JsonPropertyName("displaySource")]
        public string DisplaySource { get; set; } = string.Empty;
        [JsonPropertyName("translations")]
        public List<DictTranslation> Translations { get; set; } = [];
    }
    public class DictTranslation
    {
        [JsonPropertyName("normalizedTarget")]
        public string NormalizedTarget { get; set; } = string.Empty;
        [JsonPropertyName("displayTarget")]
        public string DisplayTarget { get; set; } = string.Empty;
        [JsonPropertyName("posTag")]
        public string PosTag { get; set; } = string.Empty;
        [JsonPropertyName("confidence")]
        public float Confidence { get; set; }
        [JsonPropertyName("prefixWord")]
        public string PrefixWord { get; set; } = string.Empty;
        [JsonPropertyName("backTranslations")]
        public List<DictBackTranslation> BackTranslations { get; set; } = [];
    }
    public class DictBackTranslation
    {
        [JsonPropertyName("normalizedTarget")]
        public string NormalizedTarget { get; set; } = string.Empty;
        [JsonPropertyName("displayTarget")]
        public string DisplayTarget { get; set; } = string.Empty;
        [JsonPropertyName("numExamples")]
        public int NumExamples { get; set; }
        [JsonPropertyName("frequencyCount")]
        public int FrequencyCount { get; set; }
    }
    public class DictExampleResult
    {
        [JsonPropertyName("normalizedSource")]
        public string NormalizedSource { get; set; } = string.Empty;
        [JsonPropertyName("normalizedTarget")]
        public string NormalizedTarget { get; set; } = string.Empty;
        [JsonPropertyName("examples")]
        public List<DictExample> Examples { get; set; } = [];
    }
    public class DictExample
    {
        [JsonPropertyName("sourcePrefix")]
        public string SourcePrefix { get; set; } = string.Empty;
        [JsonPropertyName("sourceTerm")]
        public string SourceTerm { get; set; } = string.Empty;
        [JsonPropertyName("sourceSuffix")]
        public string SourceSuffix { get; set; } = string.Empty;
        [JsonPropertyName("targetPrefix")]
        public string TargetPrefix { get; set; } = string.Empty;
        [JsonPropertyName("targetTerm")]
        public string TargetTerm { get; set; } = string.Empty;
        [JsonPropertyName("targetSuffix")]
        public string TargetSuffix { get; set; } = string.Empty;
    }
}
