using System.Runtime.InteropServices;
using System.Text;

namespace BatteryTray.Scan;

/// <summary>
/// P/Invokes usados so pelo coletor. Todos SOMENTE LEITURA:
///  - setupapi (devnodes): fica em Interop/DeviceProperties.cs, a mesma do app;
///  - hid: ler o descritor que o Windows ja tem carregado (preparsed data);
///  - bthprops: listar radios e dispositivos JA pareados. A busca por
///    dispositivos novos (inquiry) fica DESLIGADA de proposito: inquiry e'
///    operacao de radio ativa e pode atrapalhar conexoes existentes.
/// Nao existe aqui nenhuma chamada que escreva em dispositivo.
/// </summary>
internal static class ScanNative
{
    // setupapi (devnodes): em Interop/DeviceProperties.cs, a mesma copia do app (2026-11-24).

    // ---------------- hid: caps do descritor ----------------

    internal const int HIDP_INPUT = 0;
    internal const int HIDP_OUTPUT = 1;
    internal const int HIDP_FEATURE = 2;

    /// <summary>
    /// HIDP_VALUE_CAPS de hidpi.h. Os campos reservados sao declarados um a um
    /// para a struct continuar blittable; se o tamanho nao bater com o da API,
    /// HidP_GetValueCaps devolve lixo -- por isso o ScanSelfTest confere o
    /// sizeof (72 bytes) antes de qualquer coisa.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    internal struct HIDP_VALUE_CAPS
    {
        public ushort UsagePage;
        public byte ReportID;
        public byte IsAlias;
        public ushort BitField;
        public ushort LinkCollection;
        public ushort LinkUsage;
        public ushort LinkUsagePage;
        public byte IsRange;
        public byte IsStringRange;
        public byte IsDesignatorRange;
        public byte IsAbsolute;
        public byte HasNull;
        public byte Reserved;
        public ushort BitSize;
        public ushort ReportCount;
        public ushort Reserved2a, Reserved2b, Reserved2c, Reserved2d, Reserved2e;
        public uint UnitsExp;
        public uint Units;
        public int LogicalMin, LogicalMax;
        public int PhysicalMin, PhysicalMax;

        // Uniao Range/NotRange: 8 ushorts. Em NotRange, U0 e' o Usage.
        public ushort U0, U1, U2, U3, U4, U5, U6, U7;

        public ushort UsageMin => U0;
        public ushort UsageMax => IsRange != 0 ? U1 : U0;
    }

    [DllImport("hid.dll")]
    internal static extern int HidP_GetValueCaps(int reportType, [In, Out] HIDP_VALUE_CAPS[] caps, ref ushort capsLength, IntPtr preparsed);

    [DllImport("hid.dll", CharSet = CharSet.Unicode)]
    internal static extern bool HidD_GetSerialNumberString(IntPtr handle, byte[] buffer, int bufferLength);

    // ---------------- bluetooth (bthprops.cpl) ----------------

    [StructLayout(LayoutKind.Sequential)]
    internal struct BLUETOOTH_FIND_RADIO_PARAMS
    {
        public int dwSize;
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    internal struct BLUETOOTH_RADIO_INFO
    {
        public int dwSize;
        public ulong address;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 248)] public string szName;
        public uint ulClassofDevice;
        public ushort lmpSubversion;
        public ushort manufacturer;
    }

    [StructLayout(LayoutKind.Sequential)]
    internal struct SYSTEMTIME
    {
        public ushort wYear, wMonth, wDayOfWeek, wDay, wHour, wMinute, wSecond, wMilliseconds;

        public DateTime? ToDateTime()
        {
            if (wYear < 1601 || wMonth is < 1 or > 12 || wDay is < 1 or > 31) return null;
            try { return new DateTime(wYear, wMonth, wDay, wHour, wMinute, Math.Min(wSecond, (ushort)59), DateTimeKind.Utc); }
            catch { return null; }
        }
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    internal struct BLUETOOTH_DEVICE_INFO
    {
        public int dwSize;
        public ulong Address;
        public uint ulClassofDevice;
        [MarshalAs(UnmanagedType.Bool)] public bool fConnected;
        [MarshalAs(UnmanagedType.Bool)] public bool fRemembered;
        [MarshalAs(UnmanagedType.Bool)] public bool fAuthenticated;
        public SYSTEMTIME stLastSeen;
        public SYSTEMTIME stLastUsed;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 248)] public string szName;
    }

    [StructLayout(LayoutKind.Sequential)]
    internal struct BLUETOOTH_DEVICE_SEARCH_PARAMS
    {
        public int dwSize;
        [MarshalAs(UnmanagedType.Bool)] public bool fReturnAuthenticated;
        [MarshalAs(UnmanagedType.Bool)] public bool fReturnRemembered;
        [MarshalAs(UnmanagedType.Bool)] public bool fReturnUnknown;
        [MarshalAs(UnmanagedType.Bool)] public bool fReturnConnected;

        /// <summary>SEMPRE false: true dispara inquiry de radio, coisa que nao fazemos.</summary>
        [MarshalAs(UnmanagedType.Bool)] public bool fIssueInquiry;

        public byte cTimeoutMultiplier;
        public IntPtr hRadio;
    }

    [DllImport("bthprops.cpl", CharSet = CharSet.Unicode, SetLastError = true)]
    internal static extern IntPtr BluetoothFindFirstRadio(ref BLUETOOTH_FIND_RADIO_PARAMS parms, out IntPtr hRadio);

    [DllImport("bthprops.cpl", CharSet = CharSet.Unicode, SetLastError = true)]
    internal static extern bool BluetoothFindNextRadio(IntPtr hFind, out IntPtr hRadio);

    [DllImport("bthprops.cpl", CharSet = CharSet.Unicode, SetLastError = true)]
    internal static extern bool BluetoothFindRadioClose(IntPtr hFind);

    [DllImport("bthprops.cpl", CharSet = CharSet.Unicode)]
    internal static extern uint BluetoothGetRadioInfo(IntPtr hRadio, ref BLUETOOTH_RADIO_INFO info);

    [DllImport("bthprops.cpl", CharSet = CharSet.Unicode, SetLastError = true)]
    internal static extern IntPtr BluetoothFindFirstDevice(ref BLUETOOTH_DEVICE_SEARCH_PARAMS parms, ref BLUETOOTH_DEVICE_INFO info);

    [DllImport("bthprops.cpl", CharSet = CharSet.Unicode, SetLastError = true)]
    internal static extern bool BluetoothFindNextDevice(IntPtr hFind, ref BLUETOOTH_DEVICE_INFO info);

    [DllImport("bthprops.cpl", CharSet = CharSet.Unicode, SetLastError = true)]
    internal static extern bool BluetoothFindDeviceClose(IntPtr hFind);

    [DllImport("kernel32.dll", SetLastError = true)]
    internal static extern bool CloseHandle(IntPtr handle);
}
