using System.Globalization;

namespace BatteryTray.Core;

/// <summary>
/// Idioma da interface: portugues, ingles, espanhol (do Mexico, PR #254), frances, russo, chines tradicional ou turco (PR #307).
/// Decidido ao abrir o app; trocar nas Configuracoes vale ao reabrir.
/// O log continua em portugues (e' para quem mantem o projeto, nao para quem usa).
/// </summary>
public static class L
{
    public static string Code { get; private set; } = "pt";
    public static bool En => Code == "en";
    public static bool Ru => Code == "ru";
    public static bool PercentSignFirst => Code == "tr";
    internal static CultureInfo TextCulture => Code == "tr" ? CultureInfo.GetCultureInfo("tr-TR") : CultureInfo.CurrentCulture;

    /// <summary>"auto" segue o idioma do Windows; os demais usam ingles.</summary>
    public static string Resolve(string? choice) =>
        choice switch
        {
            "pt" or "en" or "es" or "fr" or "ru" or "zh-TW" or "tr" => choice,
            _ => CultureInfo.CurrentUICulture.Name.StartsWith("zh-Hant", StringComparison.OrdinalIgnoreCase)
                 || CultureInfo.CurrentUICulture.Name.Equals("zh-TW", StringComparison.OrdinalIgnoreCase)
                 || CultureInfo.CurrentUICulture.Name.Equals("zh-HK", StringComparison.OrdinalIgnoreCase)
                 || CultureInfo.CurrentUICulture.Name.Equals("zh-MO", StringComparison.OrdinalIgnoreCase)
                ? "zh-TW"
                : CultureInfo.CurrentUICulture.TwoLetterISOLanguageName switch
                {
                    "pt" => "pt",
                    "es" => "es", // um espanhol so por ora, o do Mexico (decisao de 2026-11-24)
                    "fr" => "fr",
                    "ru" => "ru",
                    "tr" => "tr",
                    _ => "en",
                },
        };

    public static void Set(string? choice) => Code = Resolve(choice);

    public static string T(string pt, string en) => Code switch
    {
        "pt" => pt,
        "es" => Spanish.Of(en),
        "fr" => French.Of(en),
        "ru" => RussianTranslations.Translate(en),
        "zh-TW" => TraditionalChinese.Of(en),
        "tr" => Turkish.Of(en),
        _ => en,
    };

    public static string Percent(int value) => PercentSignFirst ? $"%{value}" : $"{value}%";

    /// <summary>Plural simples: um / varios.</summary>
    public static string N(int n, string ptOne, string ptMany, string enOne, string enMany) =>
        n == 1 ? T(ptOne, enOne) : T(ptMany, enMany);
}