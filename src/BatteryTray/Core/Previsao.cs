using System.Text.Json;

namespace BatteryTray.Core;

/// <summary>
/// Fork pedrocirinoo: estima quanto tempo a bateria dura e quanto falta para carregar.
/// Guarda a % de cada aparelho no ciclo atual e a velocidade (pontos por hora) dos ultimos
/// ciclos. A conta usa o ritmo deste ciclo quando ja ha dados; antes disso (por exemplo, em
/// 100% logo depois de carregar), usa a media dos ciclos anteriores. Sem nenhum dos dois,
/// nao mostra nada. O mouse no cabo e no receptor e' o mesmo aparelho (DeviceNames.Principal).
/// A descarga conta so as horas de uso: o tempo em que o aparelho responde as leituras (2026-12-17).
/// Com o PC desligado o M916 quase nao gasta (0,004 %/h), e parado ele dorme e gasta pouco; por
/// relogio, a previsao mudava com o tempo de PC desligado.
/// </summary>
public static class Previsao
{
    /// <param name="Vao">O Joule ficou sem ler antes deste ponto (PC desligado): o tempo ate ele nao conta como carga.</param>
    /// <param name="Uso">Descarga: horas de uso do ciclo ate este ponto. Null em ponto antigo (gravado antes de 2026-12-17): a conta cai no relogio.</param>
    public sealed record Ponto(DateTime Utc, int Percent, bool Vao = false, double? Uso = null);

    /// <summary>Um ciclo medido: pontos por hora e quantos pontos ele andou (o peso dele na media).</summary>
    public sealed record Ciclo(double Taxa, int Pontos);

    private sealed class Estado
    {
        public Dictionary<string, List<Ponto>> Pontos { get; set; } = new();
        public Dictionary<string, List<Ponto>> Carga { get; set; } = new();
        public Dictionary<string, List<Ciclo>> Descargas { get; set; } = new();
        public Dictionary<string, List<Ciclo>> Cargas { get; set; } = new();
        /// <summary>Minutos de 95% a 100% nas ultimas cargas: o fim da carga e' bem mais lento (medido 2026-12-16: 70 pontos em 52 min, os 5 ultimos em 39 min).</summary>
        public Dictionary<string, List<double>> Caudas { get; set; } = new();
        /// <summary>Horas de uso do ciclo de descarga atual: soma dos intervalos entre leituras com resposta (ate 10 min cada).</summary>
        public Dictionary<string, double> Uso { get; set; } = new();
    }

    /// <summary>Daqui ate 100% a carga e' a "cauda", medida a parte em minutos.</summary>
    private const int InicioCauda = 95;

    private static readonly object Gate = new();
    private static Estado? _estado;
    private static string? _pasta;
    private static string Arquivo => Path.Combine(_pasta ?? Path.GetDirectoryName(AppPaths.SettingsFile)!, "previsao.json");

    /// <summary>Leituras chegam a cada 1 min; mais que isto sem ler, carregando, e' um vao.</summary>
    private static readonly TimeSpan VaoDeLeitura = TimeSpan.FromMinutes(10);
    private static readonly Dictionary<string, DateTime> _vistoCarregando = new(StringComparer.OrdinalIgnoreCase);
    private static readonly HashSet<string> _comVao = new(StringComparer.OrdinalIgnoreCase);
    private static readonly Dictionary<string, DateTime> _lidoEm = new(StringComparer.OrdinalIgnoreCase);
    private static readonly Dictionary<string, double> _usoSalvo = new(StringComparer.OrdinalIgnoreCase);

    private static Estado Dados()
    {
        if (_estado is not null) return _estado;
        try
        {
            if (File.Exists(Arquivo))
                _estado = JsonSerializer.Deserialize<Estado>(File.ReadAllText(Arquivo));
        }
        catch (Exception ex) { Log.Error("Previsao.Load", ex); }
        _estado ??= new Estado();
        _estado.Pontos = new(_estado.Pontos ?? new(), StringComparer.OrdinalIgnoreCase);
        _estado.Carga = new(_estado.Carga ?? new(), StringComparer.OrdinalIgnoreCase);
        _estado.Descargas = new(_estado.Descargas ?? new(), StringComparer.OrdinalIgnoreCase);
        _estado.Cargas = new(_estado.Cargas ?? new(), StringComparer.OrdinalIgnoreCase);
        _estado.Caudas = new(_estado.Caudas ?? new(), StringComparer.OrdinalIgnoreCase);
        _estado.Uso = new(_estado.Uso ?? new(), StringComparer.OrdinalIgnoreCase);
        return _estado;
    }

    /// <summary>Uma leitura nova. Carregando, ou subiu: o ciclo de descarga termina e comeca outro.</summary>
    public static void Registrar(string key, int percent, bool charging, DateTime utc)
    {
        lock (Gate)
        {
            key = DeviceNames.Principal(key);
            var e = Dados();
            if (!e.Pontos.TryGetValue(key, out var pts)) e.Pontos[key] = pts = new List<Ponto>();
            if (!e.Carga.TryGetValue(key, out var carga)) e.Carga[key] = carga = new List<Ponto>();

            if (charging)
            {
                EncerrarDescarga(e, key, pts);
                _lidoEm.Remove(key); // o tempo no carregador nao e' uso da bateria
                if (percent > 0) RegistrarCarga(e, key, carga, percent, utc);
                Salvar();
                return;
            }

            // Chegou a 100% no mesmo minuto em que o "carregando" sumiu: esse e' o fim da carga, para medir a cauda.
            // (O M916 segue "carregando" em 100% ate sair do cabo; outros aparelhos apagam o aviso ao encher.)
            if (percent >= 100 && carga.Count > 0 && carga[^1].Percent is >= InicioCauda - 10 and < 100
                && _vistoCarregando.TryGetValue(key, out var visto) && utc - visto <= VaoDeLeitura)
                carga.Add(new Ponto(utc, 100));
            bool mudou = EncerrarCarga(e, key, carga);
            // Subiu sem o Joule ver a carga (aparelho desligado na base): o ciclo tambem termina.
            if (pts.Count > 0 && percent > pts[^1].Percent + 1) mudou |= EncerrarDescarga(e, key, pts);

            // Uso: o intervalo desde a leitura anterior conta se o aparelho respondeu ha ate 10 min.
            // PC desligado, Joule fechado ou mouse dormindo por mais que isso ficam de fora.
            double uso = e.Uso.GetValueOrDefault(key);
            if (_lidoEm.TryGetValue(key, out var antes) && utc > antes && utc - antes <= VaoDeLeitura)
                uso += (utc - antes).TotalHours;
            _lidoEm[key] = utc;
            e.Uso[key] = uso;

            if (pts.Count == 0 || pts[^1].Percent != percent) // so guarda mudanca
            {
                pts.Add(new Ponto(utc, percent, Uso: uso));
                if (pts.Count > 300) pts.RemoveRange(0, pts.Count - 300);
                mudou = true;
            }
            // O uso cresce a cada leitura: grava a cada 15 min dele, para nao escrever o arquivo todo minuto.
            if (mudou || uso - _usoSalvo.GetValueOrDefault(key) >= 0.25)
            {
                _usoSalvo[key] = uso;
                Salvar();
            }
        }
    }

    private static void RegistrarCarga(Estado e, string key, List<Ponto> carga, int percent, DateTime utc)
    {
        if (carga.Count > 0 && percent < carga[^1].Percent) EncerrarCarga(e, key, carga); // outra carga
        if (carga.Count == 0) _comVao.Remove(key);
        else if (utc - (_vistoCarregando.TryGetValue(key, out var visto) ? visto : carga[^1].Utc) > VaoDeLeitura) _comVao.Add(key);
        _vistoCarregando[key] = utc;
        if (carga.Count == 0 || carga[^1].Percent != percent) carga.Add(new Ponto(utc, percent, _comVao.Remove(key)));
    }

    /// <summary>"dura ~5 h" ou null quando ainda nao da para estimar.</summary>
    public static string? Texto(string key, int percentAgora)
    {
        lock (Gate)
        {
            key = DeviceNames.Principal(key);
            var e = Dados();
            e.Pontos.TryGetValue(key, out var pts);
            double? taxa = Misturar(pts is null ? null : MedirDescarga(pts), Media(e.Descargas, key));
            if (taxa is not > 0)
            {
                // Sem queda ainda: se ficou 1 h+ sem cair 2 pontos, a taxa e' menor que 2/horas,
                // entao dura PELO MENOS % x horas / 2 (o numero cresce enquanto nao cai).
                if (pts is { Count: > 0 } && pts[0].Percent - percentAgora < 2)
                {
                    double horasSemCair = pts[0].Uso is { } uso0
                        ? e.Uso.GetValueOrDefault(key) - uso0
                        : (DateTime.UtcNow - pts[0].Utc).TotalHours;
                    if (horasSemCair >= 1)
                    {
                        string m = Tempo(percentAgora * horasSemCair / 2, arredondaPraBaixo: true);
                        return L.T($"dura mais de ~{m} de uso", $"lasts over ~{m} of use");
                    }
                }
                return null;
            }
            string t = Tempo(percentAgora / taxa.Value);
            return L.T($"dura ~{t} de uso", $"lasts ~{t} of use");
        }
    }

    /// <summary>Minutos abaixo de 1 h; daí em diante sempre em horas (escolha do Pedro, 2026-11-26).</summary>
    private static string Tempo(double horas, bool arredondaPraBaixo = false)
    {
        Func<double, double> r = arredondaPraBaixo ? Math.Floor : Math.Round;
        if (horas < 1) return $"{Math.Max(5, (int)(r(horas * 60 / 5) * 5))} min";
        return $"{r(horas):0} h";
    }

    /// <summary>"carregado em ~40 min" ou null quando ainda nao da para estimar.</summary>
    public static string? TextoCarga(string key, int percentAgora)
    {
        if (MinutosCarga(key, percentAgora, DateTime.UtcNow) is not { } minutos) return null;
        double horas = minutos / 60;
        string t = horas < 1 ? $"{Math.Max(5, (int)Math.Round(horas * 60 / 5) * 5)} min"
            : $"{Math.Round(horas, horas < 3 ? 1 : 0):0.#} h";
        return L.T($"carregado em ~{t}", $"charged in ~{t}");
    }

    /// <summary>
    /// Minutos ate 100%: a velocidade aprendida ate 95% e, dali, a cauda aprendida (o fim da carga
    /// e' bem mais lento). Sem cauda medida ainda, a mesma velocidade ate 100%. Null sem dados.
    /// </summary>
    internal static double? MinutosCarga(string key, int percentAgora, DateTime agoraUtc)
    {
        lock (Gate)
        {
            if (percentAgora >= 100) return null;
            key = DeviceNames.Principal(key);
            var e = Dados();
            e.Carga.TryGetValue(key, out var pts);
            double? taxa = Misturar(pts is null ? null : MedirCarga(pts), Media(e.Cargas, key));
            double? cauda = MediaCauda(e, key);
            if (cauda is null)
                return taxa is > 0 ? (100 - percentAgora) / taxa.Value * 60 : null;
            if (percentAgora < InicioCauda)
                return taxa is > 0 ? (InicioCauda - percentAgora) / taxa.Value * 60 + cauda.Value : null;
            // Ja na cauda: desconta o tempo desde que chegou a 95% nesta carga.
            var desde = pts?.FirstOrDefault(p => p.Percent >= InicioCauda);
            double passou = desde is null ? 0 : (agoraUtc - desde.Utc).TotalMinutes;
            return Math.Max(5, cauda.Value - passou);
        }
    }

    /// <summary>So para o --selftest do JouleScan: le e grava o previsao.json nesta pasta, comecando do zero.</summary>
    internal static void UsarPasta(string pasta)
    {
        lock (Gate)
        {
            _pasta = pasta;
            _estado = null;
            _vistoCarregando.Clear();
            _comVao.Clear();
            _lidoEm.Clear();
            _usoSalvo.Clear();
        }
    }

    private const int CiclosGuardados = 5;

    /// <summary>Termina um ciclo: guarda a velocidade dele (ficam os ultimos 5) e limpa os pontos. True = havia pontos.</summary>
    private static bool Encerrar(Dictionary<string, List<Ciclo>> ciclos, string key, List<Ponto> pts, Func<List<Ponto>, Ciclo?> medir)
    {
        if (pts.Count == 0) return false;
        if (medir(pts) is { } ciclo)
        {
            if (!ciclos.TryGetValue(key, out var lista)) ciclos[key] = lista = new List<Ciclo>();
            lista.Add(ciclo);
            if (lista.Count > CiclosGuardados) lista.RemoveRange(0, lista.Count - CiclosGuardados);
        }
        pts.Clear();
        return true;
    }

    /// <summary>Termina uma descarga: guarda a velocidade e zera as horas de uso do ciclo.</summary>
    private static bool EncerrarDescarga(Estado e, string key, List<Ponto> pts)
    {
        e.Uso[key] = 0;
        _usoSalvo.Remove(key);
        return Encerrar(e.Descargas, key, pts, MedirDescarga);
    }

    /// <summary>Termina uma carga: guarda a velocidade ate 95% e, se ela chegou a 100%, os minutos da cauda.</summary>
    private static bool EncerrarCarga(Estado e, string key, List<Ponto> carga)
    {
        if (MedirCauda(carga) is { } minutos)
        {
            if (!e.Caudas.TryGetValue(key, out var lista)) e.Caudas[key] = lista = new List<double>();
            lista.Add(minutos);
            if (lista.Count > CiclosGuardados) lista.RemoveRange(0, lista.Count - CiclosGuardados);
        }
        return Encerrar(e.Cargas, key, carga, MedirCarga);
    }

    /// <summary>Minutos de 95% a 100% nesta carga, sem os vaos; null se ela nao passou pelos dois.</summary>
    private static double? MedirCauda(List<Ponto> pts)
    {
        int a = pts.FindIndex(p => p.Percent >= InicioCauda);
        int b = pts.FindIndex(p => p.Percent >= 100);
        if (a < 0 || b <= a) return null;
        double minutos = 0;
        for (int i = a + 1; i <= b; i++)
            if (!pts[i].Vao) minutos += (pts[i].Utc - pts[i - 1].Utc).TotalMinutes;
        return minutos >= 1 ? minutos : null;
    }

    /// <summary>Media das caudas, pesando mais a recente.</summary>
    private static double? MediaCauda(Estado e, string key)
    {
        if (!e.Caudas.TryGetValue(key, out var lista) || lista.Count == 0) return null;
        double soma = 0, pesos = 0;
        for (int i = 0; i < lista.Count; i++) { soma += lista[i] * (i + 1); pesos += i + 1; }
        return soma / pesos;
    }

    /// <summary>Media dos ciclos: pesa mais o recente (1, 2, 3...) e o que andou mais pontos (100 a 15 vale mais que 20 a 10).</summary>
    private static double? Media(Dictionary<string, List<Ciclo>> ciclos, string key)
    {
        if (!ciclos.TryGetValue(key, out var lista)) return null;
        double soma = 0, pesos = 0;
        for (int i = 0; i < lista.Count; i++)
        {
            double peso = (i + 1) * lista[i].Pontos;
            soma += lista[i].Taxa * peso;
            pesos += peso;
        }
        return pesos > 0 ? soma / pesos : null;
    }

    /// <summary>
    /// Ciclo atual + media: o ritmo de agora ganha peso conforme a % anda (vale sozinho com
    /// 20 pontos); sem media, so o de agora; sem dados de agora, so a media.
    /// </summary>
    private static double? Misturar(Ciclo? agora, double? media)
    {
        if (agora is null) return media;
        if (media is null) return agora.Taxa;
        double peso = Math.Clamp(agora.Pontos / 20.0, 0, 1);
        return peso * agora.Taxa + (1 - peso) * media.Value;
    }

    /// <summary>Velocidade desta carga ate 95%, com 2+ pontos em 10+ min lidos (os vaos e a cauda ficam de fora); senao null.</summary>
    private static Ciclo? MedirCarga(List<Ponto> pts)
    {
        int subida = 0;
        double horas = 0;
        for (int i = 1; i < pts.Count; i++)
        {
            if (pts[i].Percent > InicioCauda) break; // a cauda (95 a 100%) e' medida a parte
            if (pts[i].Vao) continue;
            subida += pts[i].Percent - pts[i - 1].Percent;
            horas += (pts[i].Utc - pts[i - 1].Utc).TotalHours;
        }
        return subida >= 2 && horas >= 1.0 / 6 ? new Ciclo(subida / horas, subida) : null;
    }

    /// <summary>
    /// Velocidade desta descarga em pontos por hora de uso, com queda de 2+ pontos em 20+ min; senao null.
    /// Comeca no primeiro ponto abaixo de 100%: saido do carregador, o M916 cai de 100 para 95 em
    /// minutos (2026-12-16: 10 min), e isso inflava o ritmo do comeco do ciclo.
    /// </summary>
    private static Ciclo? MedirDescarga(List<Ponto> pts)
    {
        int i0 = pts.Count > 0 && pts[0].Percent >= 100 ? pts.FindIndex(p => p.Percent < 100) : 0;
        if (i0 < 0 || pts.Count - i0 < 2) return null;
        var (a, b) = (pts[i0], pts[^1]);
        int queda = a.Percent - b.Percent;
        double horas = a.Uso is { } ua && b.Uso is { } ub ? ub - ua : (b.Utc - a.Utc).TotalHours;
        return queda >= 2 && horas >= 1.0 / 3 ? new Ciclo(queda / horas, queda) : null;
    }

    private static void Salvar()
    {
        try
        {
            AppPaths.EnsureDir();
            AppPaths.WriteAtomic(Arquivo, JsonSerializer.Serialize(_estado));
        }
        catch (Exception ex) { Log.Error("Previsao.Save", ex); }
    }
}
