using System.ComponentModel;
using System.Text.Json.Serialization;

namespace BigLog.Localization.Translate
{
    /// <summary>
    /// A class for returning translation results
    /// </summary>
    public class TranslateResult
    {
        public List<string> Sources { get; set; } = [];
        public float Score { get; set; }
        public string Text { get; set; } = string.Empty;
    }
    public class DeeplSettings
    {
        [Description("{DeepL} api key")]
        [JsonPropertyName("Key")]
        public string? Key { get; set; }
    }
    public class MicrosoftTranslatorSettings
    {
        [Description("{Microsoft} translator region")]
        [JsonPropertyName("Region")]
        public string? Region { get; set; }
        [Description("{Microsoft} translator subscription key")]
        [JsonPropertyName("Key")]
        public string? Key { get; set; }
        [Description("{Microsoft} translator subscription key one")]
        [JsonPropertyName("Key1")]
        public string? Key1 { get; set; }
        [Description("{Microsoft} translator endpoint")]
        [JsonPropertyName("Endpoint")]
        public string? EndPoint { get; set; }
    }
    public class GoogleTranslatorSettings
    {
        [Description("{Google Auth} JSON credentials should be provided by separate file in an app root folder")]
        [JsonPropertyName("JsonCredentials")]
        public string JsonCredentials { get; set; } = string.Empty; 
        [Description("{Google} translator subscription key")]
        [JsonPropertyName("TranslatorKey")]
        public string? TranslatorKey { get; set; }
    }
}
