using Microsoft.Win32;

namespace BatteryTray.Core;

/// <summary>
/// Autostart via HKCU\Software\Microsoft\Windows\CurrentVersion\Run.
/// Nao exige administrador e nao toca em HKLM.
/// </summary>
public static class Autostart
{
    private const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string ValueName = Ui.AppInfo.Id;

    public static string ExecutablePath => Environment.ProcessPath ?? System.Windows.Forms.Application.ExecutablePath;

    private static string CommandLine => $"\"{ExecutablePath}\" --startup";

    public static bool IsEnabled()
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(RunKey, writable: false);
            return key?.GetValue(ValueName) is string s && s.Length > 0;
        }
        catch (Exception ex) { Log.Error("Autostart.IsEnabled", ex); return false; }
    }

    public static bool Set(bool enabled)
    {
        try
        {
            using var key = Registry.CurrentUser.CreateSubKey(RunKey, writable: true);
            if (key is null) return false;
            if (enabled)
                key.SetValue(ValueName, CommandLine, RegistryValueKind.String);
            else if (key.GetValue(ValueName) is not null)
                key.DeleteValue(ValueName, throwOnMissingValue: false);
            return true;
        }
        catch (Exception ex) { Log.Error("Autostart.Set", ex); return false; }
    }

    /// <summary>Se o exe foi movido, atualiza o caminho registrado.</summary>
    public static void RefreshPathIfEnabled()
    {
        try
        {
            // A limpeza do autostart "BatteryTray" de antes do Joule saiu em 2026-11-24 (auditoria, achado 15):
            // apagava a entrada de qualquer programa com esse nome, e so os PCs do dono tiveram o nome antigo.
            using var key = Registry.CurrentUser.OpenSubKey(RunKey, writable: true);
            if (key?.GetValue(ValueName) is string current &&
                !string.Equals(current, CommandLine, StringComparison.OrdinalIgnoreCase))
            {
                key.SetValue(ValueName, CommandLine, RegistryValueKind.String);
            }
        }
        catch (Exception ex) { Log.Error("Autostart.Refresh", ex); }
    }
}
