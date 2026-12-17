using System.Net;
using System.Text.RegularExpressions;
using BatteryTray.Core;

namespace BatteryTray.Diag;

/// <summary>
/// Textos do app que faltam nas tabelas de traducao. Todo texto nasce em ingles no codigo
/// (L.T("pt", "en") e ui:Tr 'pt', 'en'); cada tabela traduz pelo texto em ingles. O que nao
/// esta na tabela aparece em ingles. --traducoes poe os que faltam no fim da tabela, ainda em
/// ingles e marcados // TODO, para o tradutor achar; o --selftest falha se algum faltar.
/// </summary>
internal static class Traducoes
{
    // A mesma funcao que o app usa para cada lingua (L.cs).
    private static readonly (string Lingua, string Arquivo, Func<string, string> Traduz)[] Linguas =
    {
        ("es", "Spanish.cs", Spanish.Of),
        ("fr", "French.cs", French.Of),
        ("ru", "RussianTranslations.cs", RussianTranslations.Translate),
        ("zh-TW", "TraditionalChinese.cs", TraditionalChinese.Of),
        ("tr", "Turkish.cs", Turkish.Of),
    };

    private const string Str = @"\$?@?""((?:[^""\\]|\\.)*)""";
    private static readonly Regex Cs = new(@"L\.T\(\s*" + Str + @"\s*,\s*" + Str);
    private static readonly Regex Xaml = new(@"ui:Tr '([^']*)',\s*'([^']*)'");

    public static IEnumerable<string> Nomes => Linguas.Select(l => l.Lingua);

    /// <summary>Textos em ingles que a lingua nao tem (nem traduzidos nem marcados TODO). Null = codigo nao achado.</summary>
    public static List<string>? Faltando(string lingua)
    {
        if (Pasta() is not { } core) return null;
        var l = Linguas.First(x => x.Lingua == lingua);
        string tabela = File.ReadAllText(Path.Combine(core, l.Arquivo));
        return Textos(core).Where(en => l.Traduz(en) == en && !tabela.Contains($"[{Literal(en)}] =")).ToList();
    }

    /// <summary>--traducoes: poe os textos que faltam no fim do Exact de cada tabela, marcados // TODO.</summary>
    public static int Marcar()
    {
        if (Pasta() is not { } core) { Console.WriteLine("Codigo nao achado: rode da pasta do repositorio."); return 1; }
        foreach (var l in Linguas)
        {
            var falta = Faltando(l.Lingua)!;
            string arquivo = Path.Combine(core, l.Arquivo);
            string texto = File.ReadAllText(arquivo);
            if (falta.Count > 0)
            {
                string nl = texto.Contains("\r\n") ? "\r\n" : "\n";
                int inicio = texto.IndexOf("Dictionary<string, string> Exact", StringComparison.Ordinal);
                int fim = inicio < 0 ? -1 : texto.IndexOf(nl + "    };", inicio, StringComparison.Ordinal);
                if (fim < 0) { Console.WriteLine($"{l.Lingua}: nao achei o fim da tabela Exact em {l.Arquivo}"); return 1; }
                var linhas = new List<string> { "", "        // New texts, still in English. Translate the right-hand side and delete \"// TODO\"." };
                linhas.AddRange(falta.Select(en => $"        [{Literal(en)}] = {Literal(en)}, // TODO"));
                texto = texto.Insert(fim, nl + string.Join(nl, linhas));
                File.WriteAllText(arquivo, texto);
            }
            int todos = Regex.Matches(texto, @"// TODO\s*$", RegexOptions.Multiline).Count;
            Console.WriteLine($"{l.Lingua,-6} {falta.Count,3} marcados agora, {todos,3} por traduzir em {l.Arquivo}");
        }
        return 0;
    }

    // shortcut: texto com valor variavel ({...}) depende dos Patterns de cada tabela e fica fora da conta; ver a mao se aparecer ingles.
    private static SortedSet<string> Textos(string core)
    {
        var tabelas = Linguas.Select(l => l.Arquivo).ToHashSet();
        var app = Path.GetDirectoryName(core)!;
        var textos = new SortedSet<string>(StringComparer.Ordinal);
        foreach (var f in Directory.EnumerateFiles(app, "*.*", SearchOption.AllDirectories))
        {
            if (f.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}") || f.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}")) continue;
            if (tabelas.Contains(Path.GetFileName(f))) continue;
            if (f.EndsWith(".cs", StringComparison.Ordinal))
                foreach (Match m in Cs.Matches(File.ReadAllText(f))) textos.Add(Unescape(m.Groups[2].Value));
            else if (f.EndsWith(".xaml", StringComparison.Ordinal))
                foreach (Match m in Xaml.Matches(File.ReadAllText(f))) textos.Add(WebUtility.HtmlDecode(m.Groups[2].Value));
        }
        textos.RemoveWhere(t => t.Contains('{') || !t.Any(char.IsLetter));
        return textos;
    }

    private static string Unescape(string s)
    {
        try { return Regex.Unescape(s); } catch (ArgumentException) { return s; }
    }

    private static string Literal(string s) =>
        "\"" + s.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", "\\n").Replace("\r", "\\r") + "\"";

    /// <summary>src/BatteryTray/Core do repositorio. Null = rodou fora dele.</summary>
    private static string? Pasta()
    {
        var root = new DirectoryInfo(AppContext.BaseDirectory);
        while (root is not null && !Directory.Exists(Path.Combine(root.FullName, "src", "BatteryTray"))) root = root.Parent;
        return root is null ? null : Path.Combine(root.FullName, "src", "BatteryTray", "Core");
    }
}
