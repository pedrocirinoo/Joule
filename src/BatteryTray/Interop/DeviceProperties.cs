using System.Runtime.InteropServices;
using System.Text;

namespace BatteryTray.Interop;

/// <summary>
/// Leitura SOMENTE DE METADADOS das propriedades de devnode (setupapi): nada e'
/// aberto, nada vai ao aparelho. Uma copia so para o app (Bluetooth) e o JouleScan
/// (devnodes); antes cada um tinha a sua (auditoria de 2026-11-21, achado 8).
/// </summary>
internal static class DeviceProperties
{
    [StructLayout(LayoutKind.Sequential)]
    internal struct DevPropKey
    {
        public Guid Fmtid;
        public uint Pid;

        public DevPropKey(string guid, uint id)
        {
            Fmtid = new Guid(guid);
            Pid = id;
        }

        public override string ToString() => "{" + Fmtid.ToString().ToUpperInvariant() + "}," + Pid;
    }

    internal const int DIGCF_PRESENT = 0x02;
    internal const int DIGCF_ALLCLASSES = 0x04;

    // Tipos DEVPROP (devpropdef.h).
    internal const uint DEVPROP_TYPE_EMPTY = 0x00;
    internal const uint DEVPROP_TYPE_NULL = 0x01;
    internal const uint DEVPROP_TYPE_SBYTE = 0x02;
    internal const uint DEVPROP_TYPE_BYTE = 0x03;
    internal const uint DEVPROP_TYPE_INT16 = 0x04;
    internal const uint DEVPROP_TYPE_UINT16 = 0x05;
    internal const uint DEVPROP_TYPE_INT32 = 0x06;
    internal const uint DEVPROP_TYPE_UINT32 = 0x07;
    internal const uint DEVPROP_TYPE_INT64 = 0x08;
    internal const uint DEVPROP_TYPE_UINT64 = 0x09;
    internal const uint DEVPROP_TYPE_GUID = 0x0D;
    internal const uint DEVPROP_TYPE_FILETIME = 0x10;
    internal const uint DEVPROP_TYPE_BOOLEAN = 0x11;
    internal const uint DEVPROP_TYPE_STRING = 0x12;
    internal const uint DEVPROP_TYPE_STRING_LIST = 0x2012;
    internal const uint DEVPROP_TYPE_BINARY = 0x1003;

    [DllImport("setupapi.dll", CharSet = CharSet.Unicode, SetLastError = true, EntryPoint = "SetupDiGetClassDevsW")]
    internal static extern IntPtr SetupDiGetClassDevsAll(IntPtr classGuid, IntPtr enumerator, IntPtr parent, int flags);

    [DllImport("setupapi.dll", SetLastError = true)]
    internal static extern bool SetupDiEnumDeviceInfo(IntPtr devInfo, int index, ref HidNative.SP_DEVINFO_DATA data);

    [DllImport("setupapi.dll", CharSet = CharSet.Unicode, SetLastError = true, EntryPoint = "SetupDiGetDeviceInstanceIdW")]
    private static extern bool SetupDiGetDeviceInstanceId(IntPtr devInfo, ref HidNative.SP_DEVINFO_DATA data, StringBuilder id, int idSize, out int required);

    [DllImport("setupapi.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern bool SetupDiGetDevicePropertyW(
        IntPtr devInfo, ref HidNative.SP_DEVINFO_DATA data, ref DevPropKey key,
        out uint propertyType, byte[]? buffer, int bufferSize, out int requiredSize, uint flags);

    [DllImport("setupapi.dll", SetLastError = true)]
    internal static extern bool SetupDiGetDevicePropertyKeys(
        IntPtr devInfo, ref HidNative.SP_DEVINFO_DATA data,
        [Out] DevPropKey[]? keys, int keyArraySize, out int requiredKeys, uint flags);

    [DllImport("setupapi.dll", SetLastError = true)]
    internal static extern bool SetupDiDestroyDeviceInfoList(IntPtr devInfo);

    internal static string InstanceId(IntPtr set, ref HidNative.SP_DEVINFO_DATA info)
    {
        var sb = new StringBuilder(1024);
        return SetupDiGetDeviceInstanceId(set, ref info, sb, sb.Capacity, out _) ? sb.ToString() : "";
    }

    internal static (uint Type, byte[] Data)? ReadRaw(IntPtr set, ref HidNative.SP_DEVINFO_DATA info, DevPropKey key)
    {
        SetupDiGetDevicePropertyW(set, ref info, ref key, out _, null, 0, out int required, 0);
        if (required <= 0) return null;

        var buffer = new byte[required];
        if (!SetupDiGetDevicePropertyW(set, ref info, ref key, out uint type, buffer, buffer.Length, out _, 0)) return null;
        return (type, buffer);
    }

    internal static string? ReadString(IntPtr set, ref HidNative.SP_DEVINFO_DATA info, DevPropKey key)
    {
        var raw = ReadRaw(set, ref info, key);
        if (raw is null || raw.Value.Type != DEVPROP_TYPE_STRING) return null;

        string s = Encoding.Unicode.GetString(raw.Value.Data).TrimEnd('\0').Trim();
        return s.Length > 0 ? s : null;
    }

    internal static int? ReadNumber(IntPtr set, ref HidNative.SP_DEVINFO_DATA info, DevPropKey key) =>
        ReadRaw(set, ref info, key) is { } raw ? Number(raw.Type, raw.Data) : null;

    /// <summary>Inteiro de ate 32 bits, do tipo que vier (a bateria BT e' BYTE; a classe do aparelho, UINT32). Outro tipo ou curto demais: null.</summary>
    internal static int? Number(uint type, byte[] data) => type switch
    {
        DEVPROP_TYPE_BYTE or DEVPROP_TYPE_SBYTE when data.Length >= 1 => data[0],
        DEVPROP_TYPE_UINT16 or DEVPROP_TYPE_INT16 when data.Length >= 2 => BitConverter.ToUInt16(data),
        DEVPROP_TYPE_UINT32 or DEVPROP_TYPE_INT32 when data.Length >= 4 => BitConverter.ToInt32(data),
        _ => null,
    };

    internal static bool? ReadBool(IntPtr set, ref HidNative.SP_DEVINFO_DATA info, DevPropKey key)
    {
        var raw = ReadRaw(set, ref info, key);
        if (raw is null || raw.Value.Type != DEVPROP_TYPE_BOOLEAN || raw.Value.Data.Length < 1) return null;
        return raw.Value.Data[0] != 0;
    }

    internal static DateTime? ReadFileTime(IntPtr set, ref HidNative.SP_DEVINFO_DATA info, DevPropKey key)
    {
        var raw = ReadRaw(set, ref info, key);
        if (raw is null || raw.Value.Type != DEVPROP_TYPE_FILETIME || raw.Value.Data.Length < 8) return null;

        long ticks = BitConverter.ToInt64(raw.Value.Data);
        if (ticks <= 0) return null;

        try { return DateTime.FromFileTimeUtc(ticks); }
        catch (ArgumentOutOfRangeException) { return null; }
    }
}
