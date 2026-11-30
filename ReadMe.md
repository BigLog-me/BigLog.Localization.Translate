# Translation library

This library contains a few interfaces and realization for the most popular translation APIs: Google, 
Microsoft and DeepL. Connect them to your desktop or web-application. 

Provide the language list and translation settings in *translator.config.json* and *googlecredentials.json*, the last could be renamed:
```
{
  "Languages": ["en", "es"...],
  "Google": {
    "JsonCredentials": "googlecredentials.json",
    "TranslatorKey": ""
  },
  "Microsoft": {
    "Translator": {
      "Key": "",
      "Key1": "",
      "Region": "westeurope",
      "Endpoint": "https://api.cognitive.microsofttranslator.com/"
    }
  },
  "Deepl": {
    "Key": ""
  }
}
```
It is allowed to provide Translator key or *googlecredentials.json* for Google translator on your choice.


Add services to your project (replace ServiceCollection with builder.Services for AspNet.Core application):
```
        bool Done = false;
        if (!string.IsNullOrEmpty(Settings.Microsoft?.Translator?.Key))
        { Done = true; ServiceCollection.AddSingleton<IMicrosoftTranslator, MicrosoftTranslator>(); }
        if (!string.IsNullOrEmpty(Settings.Google?.JsonCredentials))
        {
            string? CredentialsPath = EnsureUserConfigExists(Settings.Google.JsonCredentials);
            if (!string.IsNullOrEmpty(CredentialsPath))
            { // credentials
                Done = true;
                ServiceCollection.AddSingleton<IGoogleTranslator, GoogleTranslator>(sp =>
                {
                    IConfiguration config = sp.GetRequiredService<IConfiguration>();
                    return new GoogleTranslator(config, UserConfigDirectory);
                });
            }
            else if (!string.IsNullOrEmpty(Settings.Google?.TranslatorKey)) // api key
                ServiceCollection.AddSingleton<IGoogleTranslator, GoogleTranslator>();
        }
        if (!string.IsNullOrEmpty(Settings.DeepL?.Key))
        { Done = true; ServiceCollection.AddSingleton<IDeeplTranslator, DeeplTranslator>(); }
        if (Done) ServiceCollection.AddSingleton<ITranslatorBase, TranslatorBase>();
```

Add IGoogleTranslator without parameters for AspNet.Core application.


ITranslatorBase interface allows to use services depending on availability.
Use MultiLanguageTranslate to get translations from a few source languages to one target language:
```
Task<List<TranslateResult>> MultiLanguageTranslate(string CultureId, bool IsHtmlAllowed, 
            Dictionary<string, string> Sources, CancellationToken token = default);
```

Use TranslateEmptyTexts to get the translations from one source to a few target languages:
```
Task<(bool IsSuccess, string Message, Dictionary<string, string> Texts)> TranslateEmptyTexts(string[] EmptyTargetCultures,
            bool IsHtmlAllowed, string Source, CancellationToken token = default);
```

Update Transliteration.Sources.cs to make transliterated texts if you have the source 
with different alphabet for the same language.