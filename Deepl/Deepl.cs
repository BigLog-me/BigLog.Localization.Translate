using DeepL;
using DeepL.Model;

namespace BigLog.Localization.Translate.Deepl
{
    public interface IDeeplTranslator
    {
        /// <summary>
        /// POST https://api.deepl.com/v2/translate
        /// Translation
        /// </summary>
        /// <param name="TargetCulture"></param>
        /// <param name="SourceCulture"></param>
        /// <param name="IsHtml"></param>
        /// <param name="token"></param>
        /// <param name="SourceTexts"></param>
        /// <returns></returns>
        Task<TextResult> Translate(string TargetCulture, string? SourceCulture, bool IsHtml, string SourceText, CancellationToken token = default);
        /// <summary>
        /// Text improvement
        /// </summary>
        /// <param name="SourceText"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        Task<WriteResult> RephraseTextAsync(string SourceText, string CultureWithAccent,
            WritingStyle WritingStyle = WritingStyle.Default, WritingTone WritingTone = WritingTone.Default, CancellationToken token = default);
        Task<SourceLanguage[]> GetSourceLanguages(CancellationToken token = default);
        Task<TargetLanguage[]> GetTargetLanguages(CancellationToken token = default);
    }
}
