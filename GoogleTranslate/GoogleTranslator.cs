using Google.Cloud.Translation.V2;

namespace BigLog.Localization.Translate.GoogleTranslate
{
    public interface IGoogleTranslator
    {
        Task<IList<Language>> GetLanguages(string? TargetCulture, CancellationToken token);
        //Detection detection = await GoogleTranslator.DetectLanguage("Service account keys could pose a security risk if compromised. We recommend you avoid downloading service account keys and instead use the Workload Identity Federation. You can learn more about the best way to authenticate service accounts on Google Cloud here.");
        Task<Detection> DetectLanguage(string? Text, CancellationToken token);
        Task<IList<Detection>> DetectLanguages(IEnumerable<string> Texts, CancellationToken token);
        //Google.Cloud.Translation.V2.TranslationResult? gresult = await GoogleTranslator.Translate("uk", "en", false, "Service account keys could pose a security risk if compromised. We recommend you avoid downloading service account keys and instead use the Workload Identity Federation. You can learn more about the best way to authenticate service accounts on Google Cloud here.");
        Task<IList<TranslationResult>> Translate(string TargetCulture, string? SourceCulture, bool IsHtml, CancellationToken token, params string[] SourceTexts);
        Task<TranslationResult?> Translate(string TargetCulture, string? SourceCulture, bool IsHtml, string? SourceText, CancellationToken token);
        string? Language(string Culture);
    }
}
