// using Google.Cloud.Translate.V3; // Error during gRPC request when using V3
using Google.Apis.Auth.OAuth2;
using Google.Cloud.Translation.V2;
using Microsoft.Extensions.Configuration;

namespace BigLog.Localization.Translate.GoogleTranslate
{
    public class GoogleTranslator : IGoogleTranslator
    {
        /// <summary>
        /// https://cloud.google.com/translate
        /// https://cloud.google.com/dotnet/docs/reference/Google.Cloud.Translation.V2/latest
        /// https://cloud.google.com/dotnet/docs/reference/Google.Cloud.Translation.V2/latest/Google.Cloud.Translation.V2.AdvancedTranslationClient
        /// </summary>
        private readonly AdvancedTranslationClient Client;
        public IList<Language> Languages { get; private set; }
        public GoogleTranslator(IConfiguration Config, string? RootPath = null)
        {
            // You can connect to the translation system by creating a ServiceAccount and JsonCredentials, or by using the same API key that is used for other services.
            // The more complex first option is recommended by Google.
            GoogleCredential? GoogleCredential = CreateGoogleCredential(Config, RootPath);
            string? Key = Config["Google:TranslatorKey"];
            Client = GoogleCredential != null ? 
                new AdvancedTranslationClientBuilder
            {
                GoogleCredential = GoogleCredential,
            }.Build() : 
            new AdvancedTranslationClientBuilder
            {
                ApiKey = Key,
            }.Build();
            try
            {
                Languages = Client.ListLanguages(LanguageCodes.English);
            }
            catch (Exception)
            {
                Languages = [];
            }
        }
        /// <summary>
        /// Verifying whether GoogleCredential is working
        /// </summary>
        /// <param name="Config"></param>
        /// <param name="WebRootPath">If a path is specified, we check for the file's existence.</param>
        /// <returns></returns>
        public static GoogleCredential? CreateGoogleCredential(IConfiguration Config, string? WebRootPath = null)
        {
            string? JsonCredentialsPath = Config["Google:JsonCredentials"];
            if (string.IsNullOrEmpty(JsonCredentialsPath)) return null;
            if (!string.IsNullOrEmpty(WebRootPath) && Path.Exists(Path.Combine(WebRootPath, JsonCredentialsPath)))
                return CredentialFactory.FromFile<ServiceAccountCredential>(Path.Combine(WebRootPath, JsonCredentialsPath)).ToGoogleCredential();
            else if (Path.Exists(JsonCredentialsPath))
                return CredentialFactory.FromFile<ServiceAccountCredential>(JsonCredentialsPath).ToGoogleCredential();
            else return null;
        }
        /// <summary>
        /// List of working languages ​​with names in the TargetCulture language
        /// </summary>
        /// <param name="TargetCulture"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        async Task<IList<Language>> IGoogleTranslator.GetLanguages(string? TargetCulture, CancellationToken token)
        {
            if (string.IsNullOrEmpty(TargetCulture) || TargetCulture.Equals(LanguageCodes.English, StringComparison.InvariantCultureIgnoreCase)) return Languages;
            else return await Client.ListLanguagesAsync(TargetCulture, null, token);
        }
        /// <summary>
        /// Language identification from a text quote, with an indication of confidence level
        /// </summary>
        /// <param name="SourceText"></param>
        /// <returns></returns>
        async Task<Detection> IGoogleTranslator.DetectLanguage(string? Text, CancellationToken token) => await Client.DetectLanguageAsync(Text, token);
        /// <summary>
        /// Language identification for multiple quotes
        /// </summary>
        /// <param name="textItems"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        async Task<IList<Detection>> IGoogleTranslator.DetectLanguages(IEnumerable<string> Texts, CancellationToken token) => await Client.DetectLanguagesAsync(Texts, token);
        /// <summary>
        /// Multiple text translation
        /// </summary>
        /// <param name="TargetCulture"></param>
        /// <param name="SourceCulture"></param>
        /// <param name="IsHtml"></param>
        /// <param name="SourceTexts"></param>
        /// <returns></returns>
        async Task<IList<TranslationResult>> IGoogleTranslator.Translate(string TargetCulture, string? SourceCulture, bool IsHtml, CancellationToken token, params string[] SourceTexts)
        {
            if (SourceTexts.Length == 0) return [];
            if (Languages.Count == 0)
                throw new Exception("Failed to load language data from Google Cloud Translation Service");
            if (SourceCulture != null && !Languages.Any(r => r.Code.Equals(SourceCulture, StringComparison.CurrentCultureIgnoreCase)))
                throw new Exception($"The source language is not listed in Google Cloud Translation language list");
            if (TargetCulture != null && !Languages.Any(r => r.Code.Equals(TargetCulture, StringComparison.CurrentCultureIgnoreCase)))
                throw new Exception($"The source language is not listed in Google Cloud Translation language list"); 
            if (!IsHtml)
                return await Client.TranslateHtmlAsync(SourceTexts, TargetCulture, SourceCulture, null, token); 
            else
                return await Client.TranslateTextAsync(SourceTexts, TargetCulture, SourceCulture, null, token);
        }
        /// <summary>
        /// Single text translation
        /// </summary>
        /// <param name="SourceText"></param>
        /// <param name="TargetCulture"></param>
        /// <param name="SourceCulture"></param>
        /// <param name="IsHtml"></param>
        /// <returns></returns>
        async Task<TranslationResult?> IGoogleTranslator.Translate(string TargetCulture, string? SourceCulture, bool IsHtml, string? SourceText, CancellationToken token)
        {
            if (string.IsNullOrEmpty(SourceText)) return null;
            if (Languages.Count == 0)
                throw new Exception("Failed to load language data from Google Cloud Translation Service");
            if (SourceCulture != null && !Languages.Any(r => r.Code.Equals(SourceCulture, StringComparison.CurrentCultureIgnoreCase)))
                throw new Exception("The source language is not listed in Google Cloud Translation language list"); 
            if (TargetCulture != null && !Languages.Any(r => r.Code.Equals(TargetCulture, StringComparison.CurrentCultureIgnoreCase)))
                throw new Exception("The target language is not listed in Google Cloud Translation language list"); 
            if (!IsHtml)
                return await Client.TranslateHtmlAsync(SourceText, TargetCulture, SourceCulture, null, token); 
            else
                return await Client.TranslateTextAsync(SourceText, TargetCulture, SourceCulture, null, token);
        }
        /// <summary>
        /// Language name by its code
        /// </summary>
        /// <param name="Culture"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        string? IGoogleTranslator.Language(string Culture)
        {
            if (Languages.Count == 0)
                throw new Exception("Failed to load language data from Google Cloud Translation Service");
            return Languages.FirstOrDefault(r => r.Code.Equals(Culture, StringComparison.CurrentCultureIgnoreCase))?.Name;
        }

        /// Reference https://cloud.google.com/dotnet/docs/reference/Google.Cloud.Translate.V3/latest/index
        /// Setup https://www.craftedpod.com/tech/google-cloud-translate-v3-with-csharp/
        /// Tutory https://codelabs.developers.google.com/codelabs/cloud-translation-csharp#0
    }
}
