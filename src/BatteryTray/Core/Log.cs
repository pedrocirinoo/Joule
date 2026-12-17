using System.Globalization;
using System.Text.RegularExpressions;
namespace BatteryTray.Core;

/// <summary>Log simples em arquivo, best-effort. Nunca lanca.</summary>
public static class Log
{
    private static readonly object Gate = new();
    private const long MaxBytes = 512 * 1024;

    /// <summary>O --selftest liga para nao sujar o joule.log de verdade com aparelhos de mentira.</summary>
    internal static bool Silent { get; set; }

    public static void Write(string message)
    {
        if (Silent) return;
        try
        {
            AppPaths.EnsureDir();
            lock (Gate)
            {
                var file = new FileInfo(AppPaths.LogFile);
                if (file.Exists && file.Length > MaxBytes)
                {
                    // Guarda o anterior: o erro que interessa costuma estar logo antes do corte.
                    try { File.Move(AppPaths.LogFile, AppPaths.LogFile + ".old", overwrite: true); } catch { }
                }
                File.AppendAllText(AppPaths.LogFile,
                    $"{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)}  {Scrub(message)}{Environment.NewLine}");
            }
        }
        catch { /* log nunca derruba o app */ }
    }

    /// <summary>
    /// O testador manda o joule.log quando algo da errado (plano de incidente): sem o nome de
    /// usuario do Windows (pasta e palavra solta) e sem o nome de dono que o celular poe no
    /// fone Bluetooth (auditoria de 2026-11-21, achado 11).
    /// </summary>
    internal static string Scrub(string message)
    {
        string profile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        if (profile.Length > 3) message = message.Replace(profile, "%USERPROFILE%", StringComparison.OrdinalIgnoreCase);
        string user = Environment.UserName;
        if (user.Length >= 3) message = Regex.Replace(message, $@"(?<![\p{{L}}\d]){Regex.Escape(user)}(?![\p{{L}}\d])", "[usuario]", RegexOptions.IgnoreCase);
        foreach (var owner in Owners(message).Distinct().ToList())
            message = Regex.Replace(message, $@"\b{Regex.Escape(owner)}\b", "[nome]");
        return message;
    }

    // Nome de dono que o celular poe no fone: "Fones de Maria", "Maria's AirPods" (revisao de 2026-11-14).
    private static readonly Regex OwnerName = new(@"\b(?:de|do|da|dos|das)\s+(?<n>\p{Lu}[\p{L}\-]+)|(?<n>\p{Lu}[\p{L}\-]+)['’]s\b", RegexOptions.Compiled);

    // "Controle do Xbox" nao tem dono: marca e plataforma ficam.
    private static readonly HashSet<string> NotOwners = new(StringComparer.OrdinalIgnoreCase)
        { "Xbox", "Mac", "Apple", "Microsoft", "Windows", "PlayStation", "Logitech", "Razer", "Samsung", "Sony", "JBL", "Bluetooth", "Gaming" };

    /// <summary>Os nomes proprios que aparecem como dono em nomes de aparelho (o envio e o log usam).</summary>
    internal static IEnumerable<string> Owners(string? name) =>
        name is null ? Array.Empty<string>() : OwnerName.Matches(name).Select(m => m.Groups["n"].Value).Where(n => n.Length >= 3 && !NotOwners.Contains(n));

    /// <summary>Com a pilha: so a mensagem nao diz de onde veio (o OutOfMemory de 2026-10-22 ficou sem origem).</summary>
    public static void Error(string context, Exception ex) =>
        Write($"ERRO {context}: {ex}");
}
