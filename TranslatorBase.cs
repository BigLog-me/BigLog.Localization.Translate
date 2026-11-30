namespace BigLog.Localization.Translate
{
    public interface ITranslatorBase
    {
        /// <summary>
        /// Obtain translation options for a single text from multiple languages ​​using Deepl, Microsoft and Google, 
        /// then sort them by reliability (based on frequency of occurrence) and alphabetically.
        /// </summary>
        /// <param name="CultureId"></param>
        /// <param name="IsHtmlAllowed"></param>
        /// <param name="Sources"></param>
        /// <returns></returns>
        Task<List<TranslateResult>> MultiLanguageTranslate(string CultureId, bool IsHtmlAllowed, 
            Dictionary<string, string> Sources, CancellationToken token = default);
        /// <summary>
        /// Obtain all translation variants for the required languages ​​from a single source, for the purpose of automated substitution
        /// </summary>
        /// <param name="EmptyTargetCultures"></param>
        /// <param name="IsHtmlAllowed"></param>
        /// <param name="Source"></param>
        /// <returns></returns>
        Task<(bool IsSuccess, string Message, Dictionary<string, string> Texts)> TranslateEmptyTexts(string[] EmptyTargetCultures,
            bool IsHtmlAllowed, string Source, CancellationToken token = default);
    }
}
