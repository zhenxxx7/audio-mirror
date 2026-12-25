using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace AudioMirrorApp
{
    #region COM Interfaces & Native Imports

    [ComImport, Guid("A95664D2-9614-4F35-A746-DE8DB63617E6"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IMMDeviceEnumerator
    {
        [PreserveSig] int EnumAudioEndpoints(int dataFlow, int dwStateMask, out IMMDeviceCollection ppDevices);
        [PreserveSig] int GetDefaultAudioEndpoint(int dataFlow, int role, out IMMDevice ppEndpoint);
        [PreserveSig] int GetDevice([MarshalAs(UnmanagedType.LPWStr)] string pwstrId, out IMMDevice ppDevice);
    }

    [ComImport, Guid("0BD7A1BE-7A1A-44DB-8397-CC5392387B5E"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IMMDeviceCollection
    {
        [PreserveSig] int GetCount(out uint pcDevices);
        [PreserveSig] int Item(uint nDevice, out IMMDevice ppDevice);
    }

    [ComImport, Guid("D666063F-1587-4E43-81F1-B948E807363F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IMMDevice
    {
        [PreserveSig] int Activate(ref Guid iid, int dwClsCtx, IntPtr pActivationParams, [MarshalAs(UnmanagedType.IUnknown)] out object ppInterface);
        [PreserveSig] int OpenPropertyStore(int stgmAccess, out IPropertyStore ppProperties);
        [PreserveSig] int GetId([MarshalAs(UnmanagedType.LPWStr)] out string ppstrId);
        [PreserveSig] int GetState(out int pdwState);
    }

    [ComImport, Guid("886d8eeb-8cf2-4446-8d02-cdba1dbdcf99"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IPropertyStore
    {
        [PreserveSig] int GetCount(out uint cProps);
        [PreserveSig] int GetAt(uint iProp, out PROPERTYKEY pkey);
        [PreserveSig] int GetValue(ref PROPERTYKEY key, out PROPVARIANT pv);
    }

    [ComImport, Guid("1CB9AD4C-DBFA-4c32-B178-C2F568A703B2"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IAudioClient
    {
        [PreserveSig] int Initialize(int ShareMode, uint StreamFlags, long hnsBufferDuration, long hnsPeriodicity, IntPtr pFormat, IntPtr AudioSessionGuid);
        [PreserveSig] int GetBufferSize(out uint pNumBufferFrames);
        [PreserveSig] int GetStreamLatency(out long phnsLatency);
        [PreserveSig] int GetCurrentPadding(out uint pNumPaddingFrames);
        [PreserveSig] int IsFormatSupported(int ShareMode, IntPtr pFormat, out IntPtr ppClosestMatch);
        [PreserveSig] int GetMixFormat(out IntPtr ppDeviceFormat);
        [PreserveSig] int GetDevicePeriod(out long phnsDefaultDevicePeriod, out long phnsMinimumDevicePeriod);
        [PreserveSig] int Start();
        [PreserveSig] int Stop();
        [PreserveSig] int Reset();
        [PreserveSig] int SetEventHandle(IntPtr eventHandle);
        [PreserveSig] int GetService(ref Guid riid, [MarshalAs(UnmanagedType.IUnknown)] out object ppv);
    }

    [ComImport, Guid("7ED4EE07-8E67-4CD4-8C1A-2B7A5987AD42"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IAudioClient3
    {
        [PreserveSig] int Initialize(int ShareMode, uint StreamFlags, long hnsBufferDuration, long hnsPeriodicity, IntPtr pFormat, IntPtr AudioSessionGuid);
        [PreserveSig] int GetBufferSize(out uint pNumBufferFrames);
        [PreserveSig] int GetStreamLatency(out long phnsLatency);
        [PreserveSig] int GetCurrentPadding(out uint pNumPaddingFrames);
        [PreserveSig] int IsFormatSupported(int ShareMode, IntPtr pFormat, out IntPtr ppClosestMatch);
        [PreserveSig] int GetMixFormat(out IntPtr ppDeviceFormat);
        [PreserveSig] int GetDevicePeriod(out long phnsDefaultDevicePeriod, out long phnsMinimumDevicePeriod);
        [PreserveSig] int Start();
        [PreserveSig] int Stop();
        [PreserveSig] int Reset();
        [PreserveSig] int SetEventHandle(IntPtr eventHandle);
        [PreserveSig] int GetService(ref Guid riid, [MarshalAs(UnmanagedType.IUnknown)] out object ppv);
        [PreserveSig] int IsOffloadCapable(int Category, [MarshalAs(UnmanagedType.Bool)] out bool pbOffloadCapable);
        [PreserveSig] int SetClientProperties(IntPtr pProperties);
        [PreserveSig] int GetBufferSizeLimits(IntPtr pFormat, [MarshalAs(UnmanagedType.Bool)] bool bEventDriven, out long phnsMinBufferDuration, out long phnsMaxBufferDuration);
        [PreserveSig] int GetSharedModeEnginePeriod(IntPtr pFormat, out uint pDefaultPeriodInFrames, out uint pFundamentalPeriodInFrames, out uint pMinPeriodInFrames, out uint pMaxPeriodInFrames);
        [PreserveSig] int GetCurrentSharedModeEnginePeriod(out IntPtr ppFormat, out uint pCurrentPeriodInFrames);
        [PreserveSig] int InitializeSharedAudioStream(uint StreamFlags, uint PeriodInFrames, IntPtr pFormat, IntPtr AudioSessionGuid);
    }

    [ComImport, Guid("C8ADBD64-E71E-48a0-A4DE-185C395CD317"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IAudioCaptureClient
    {
        [PreserveSig] int GetBuffer(out IntPtr ppData, out uint pNumFramesToRead, out uint pdwFlags, out ulong pu64DevicePosition, out ulong pu64QPCPosition);
        [PreserveSig] int ReleaseBuffer(uint NumFramesRead);
        [PreserveSig] int GetNextPacketSize(out uint pNumFramesInNextPacket);
    }

    [ComImport, Guid("F294ACFC-3146-4483-A7BF-ADDCA7C260E2"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IAudioRenderClient
    {
        [PreserveSig] int GetBuffer(uint NumFramesRequested, out IntPtr ppData);
        [PreserveSig] int ReleaseBuffer(uint NumFramesWritten, uint dwFlags);
    }

    [ComImport, Guid("5CDF2C82-841E-4546-9722-0CF74078229A"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IAudioEndpointVolume
    {
        [PreserveSig] int RegisterControlChangeNotify(IntPtr pNotify);
        [PreserveSig] int UnregisterControlChangeNotify(IntPtr pNotify);
        [PreserveSig] int GetChannelCount(out uint pnChannelCount);
        [PreserveSig] int SetMasterVolumeLevel(float fLevelDB, IntPtr pguidEventContext);
        [PreserveSig] int SetMasterVolumeLevelScalar(float fLevel, IntPtr pguidEventContext);
        [PreserveSig] int GetMasterVolumeLevel(out float pfLevelDB);
        [PreserveSig] int GetMasterVolumeLevelScalar(out float pfLevel);
        [PreserveSig] int SetChannelVolumeLevel(uint nChannel, float fLevelDB, IntPtr pguidEventContext);
        [PreserveSig] int SetChannelVolumeLevelScalar(uint nChannel, float fLevel, IntPtr pguidEventContext);
        [PreserveSig] int GetChannelVolumeLevel(uint nChannel, out float pfLevelDB);
        [PreserveSig] int GetChannelVolumeLevelScalar(uint nChannel, out float pfLevel);
        [PreserveSig] int SetMute([MarshalAs(UnmanagedType.Bool)] bool bMute, IntPtr pguidEventContext);
        [PreserveSig] int GetMute([MarshalAs(UnmanagedType.Bool)] out bool pbMute);
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    struct WAVEFORMATEX
    {
        public ushort wFormatTag;
        public ushort nChannels;
        public uint nSamplesPerSec;
        public uint nAvgBytesPerSec;
        public ushort nBlockAlign;
        public ushort wBitsPerSample;
        public ushort cbSize;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    struct WAVEFORMATEXTENSIBLE
    {
        public WAVEFORMATEX Format;
        public ushort wValidBitsPerSample;
        public uint dwChannelMask;
        public Guid SubFormat;
    }

    [StructLayout(LayoutKind.Sequential)]
    struct AudioClientProperties
    {
        public uint cbSize;
        [MarshalAs(UnmanagedType.Bool)] public bool bIsOffload;
        public int eCategory;
        public uint Options;
    }

    [StructLayout(LayoutKind.Sequential)]
    struct PROPERTYKEY
    {
        public Guid fmtid;
        public uint pid;
    }

    [StructLayout(LayoutKind.Explicit)]
    struct PROPVARIANT
    {
        [FieldOffset(0)] public ushort vt;
        [FieldOffset(8)] public IntPtr ptr;
        [FieldOffset(16)] public IntPtr extra;
    }

    [ComImport, Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")]
    class MMDeviceEnumeratorComObject
    {
    }

    [ComImport, Guid("870af99c-171d-4f9e-af0d-e63df40c2bc9")]
    class PolicyConfigClientComObject
    {
    }

    [ComImport, Guid("f8679f50-850a-41cf-9c72-430f290290c8"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IPolicyConfig
    {
        [PreserveSig] int GetMixFormat([MarshalAs(UnmanagedType.LPWStr)] string pszDeviceName, out IntPtr ppFormat);
        [PreserveSig] int GetDeviceFormat([MarshalAs(UnmanagedType.LPWStr)] string pszDeviceName, int bDefault, out IntPtr ppFormat);
        [PreserveSig] int ResetDeviceFormat([MarshalAs(UnmanagedType.LPWStr)] string pszDeviceName);
        [PreserveSig] int SetDeviceFormat([MarshalAs(UnmanagedType.LPWStr)] string pszDeviceName, IntPtr pEndpointFormat, IntPtr MixFormat);
        [PreserveSig] int GetProcessingPeriod([MarshalAs(UnmanagedType.LPWStr)] string pszDeviceName, int bDefault, out long pmftDefaultPeriod, out long pmftMinimumPeriod);
        [PreserveSig] int SetProcessingPeriod([MarshalAs(UnmanagedType.LPWStr)] string pszDeviceName, IntPtr pmftPeriod);
        [PreserveSig] int GetShareMode([MarshalAs(UnmanagedType.LPWStr)] string pszDeviceName, IntPtr pMode);
        [PreserveSig] int SetShareMode([MarshalAs(UnmanagedType.LPWStr)] string pszDeviceName, IntPtr mode);
        [PreserveSig] int GetPropertyValue([MarshalAs(UnmanagedType.LPWStr)] string pszDeviceName, int bFxStore, IntPtr key, IntPtr pv);
        [PreserveSig] int SetPropertyValue([MarshalAs(UnmanagedType.LPWStr)] string pszDeviceName, int bFxStore, IntPtr key, IntPtr pv);
        [PreserveSig] int SetDefaultEndpoint([MarshalAs(UnmanagedType.LPWStr)] string pszDeviceName, int role);
        [PreserveSig] int SetEndpointVisibility([MarshalAs(UnmanagedType.LPWStr)] string pszDeviceName, int bVisible);
    }

    static class NativeMethods
    {
        [DllImport("winmm.dll", EntryPoint = "timeBeginPeriod")]
        public static extern uint TimeBeginPeriod(uint uPeriod);

        [DllImport("winmm.dll", EntryPoint = "timeEndPeriod")]
        public static extern uint TimeEndPeriod(uint uPeriod);

        [DllImport("avrt.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        public static extern IntPtr AvSetMmThreadCharacteristics(string taskName, ref uint taskIndex);

        [DllImport("avrt.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool AvRevertMmThreadCharacteristics(IntPtr avrtHandle);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool SetProcessDpiAwarenessContext(IntPtr dpiContext);

        [DllImport("user32.dll")]
        public static extern bool SetProcessDPIAware();

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern bool DestroyIcon(IntPtr handle);

        [DllImport("dwmapi.dll")]
        public static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        [DllImport("user32.dll")]
        public static extern bool SetForegroundWindow(IntPtr hWnd);

        [DllImport("uxtheme.dll", ExactSpelling = true, CharSet = CharSet.Unicode)]
        public static extern int SetWindowTheme(IntPtr hWnd, string pszSubAppName, string pszSubIdList);

        [DllImport("uxtheme.dll", EntryPoint = "#135")]
        public static extern int SetPreferredAppMode(int appMode);

        [StructLayout(LayoutKind.Sequential)]
        public struct AccentPolicy
        {
            public int AccentState;
            public int AccentFlags;
            public uint GradientColor;
            public int AnimationId;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct WindowCompositionAttributeData
        {
            public int Attribute;
            public IntPtr Data;
            public int SizeOfData;
        }

        [DllImport("user32.dll")]
        public static extern int SetWindowCompositionAttribute(IntPtr hwnd, ref WindowCompositionAttributeData data);
    }

    #endregion

    #region Logging & Settings

    static class Logger
    {
        private static readonly object _lock = new object();
        public static string LogPath = null;

        public static void Init(string path, bool truncate)
        {
            LogPath = path;
            if (!string.IsNullOrEmpty(LogPath))
            {
                try
                {
                    string dir = Path.GetDirectoryName(Path.GetFullPath(LogPath));
                    if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                    {
                        Directory.CreateDirectory(dir);
                    }
                    if (truncate)
                    {
                        File.WriteAllText(LogPath, string.Empty);
                    }
                }
                catch { }
            }
        }

        public static void Write(string msg)
        {
            string line = string.Format("[{0}] {1}", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"), msg);
            lock (_lock)
            {
                if (!string.IsNullOrEmpty(LogPath))
                {
                    try
                    {
                        using (StreamWriter sw = new StreamWriter(LogPath, true))
                        {
                            sw.WriteLine(line);
                            sw.Flush();
                        }
                    }
                    catch { }
                }
            }
        }
    }

    class AppSettings
    {
        public string SourceId = "";
        public string SourceName = "";
        public List<string> TargetIds = new List<string>();
        public List<string> TargetNames = new List<string>();
        public bool AllOutputs = false;
        public bool ExclusiveMode = true;
        public bool LinkVolumes = true;
        public int MainDelayMs = 0;
        public Dictionary<string, int> DelaysById = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        public bool Exists = false;

        public static string GetPath(string baseDir)
        {
            return Path.Combine(baseDir, "settings.ini");
        }

        public static AppSettings Load(string path)
        {
            AppSettings s = new AppSettings();
            if (!File.Exists(path)) return s;
            s.Exists = true;
            try
            {
                string[] lines = File.ReadAllLines(path);
                for (int i = 0; i < lines.Length; i++)
                {
                    string line = lines[i].Trim();
                    if (line.Length == 0 || line.StartsWith("#")) continue;
                    int eq = line.IndexOf('=');
                    if (eq <= 0) continue;
                    string key = line.Substring(0, eq).Trim();
                    string val = line.Substring(eq + 1).Trim();
                    if (key == "SourceId") s.SourceId = val;
                    else if (key == "SourceName") s.SourceName = val;
                    else if (key == "AllOutputs") s.AllOutputs = string.Equals(val, "True", StringComparison.OrdinalIgnoreCase);
                    else if (key == "ExclusiveMode") s.ExclusiveMode = string.Equals(val, "True", StringComparison.OrdinalIgnoreCase);
                    else if (key == "LinkVolumes") s.LinkVolumes = string.Equals(val, "True", StringComparison.OrdinalIgnoreCase);
                    else if (key == "MainDelayMs")
                    {
                        int md;
                        if (int.TryParse(val, out md))
                        {
                            if (md < 0) md = 0;
                            if (md > 2500) md = 2500;
                            s.MainDelayMs = md;
                        }
                    }
                    else if (key == "TargetIds" && val.Length > 0)
                    {
                        s.TargetIds = new List<string>(val.Split(new string[] { "||" }, StringSplitOptions.RemoveEmptyEntries));
                    }
                    else if (key == "TargetNames" && val.Length > 0)
                    {
                        s.TargetNames = new List<string>(val.Split(new string[] { "||" }, StringSplitOptions.RemoveEmptyEntries));
                    }
                    else if (key == "Delays" && val.Length > 0)
                    {
                        string[] entries = val.Split(new string[] { "||" }, StringSplitOptions.RemoveEmptyEntries);
                        for (int j = 0; j < entries.Length; j++)
                        {
                            int sep = entries[j].LastIndexOf('=');
                            if (sep > 0 && sep + 1 < entries[j].Length)
                            {
                                string dId = entries[j].Substring(0, sep).Trim();
                                int msVal;
                                if (int.TryParse(entries[j].Substring(sep + 1).Trim(), out msVal))
                                {
                                    if (msVal < 0) msVal = 0;
                                    if (msVal > 2500) msVal = 2500;
                                    s.DelaysById[dId] = msVal;
                                }
                            }
                        }
                    }
                }
            }
            catch { }
            return s;
        }

        public void Save(string path)
        {
            try
            {
                string dir = Path.GetDirectoryName(Path.GetFullPath(path));
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }
                List<string> lines = new List<string>();
                lines.Add("SourceId=" + SourceId);
                lines.Add("SourceName=" + SourceName);
                lines.Add("AllOutputs=" + (AllOutputs ? "True" : "False"));
                lines.Add("ExclusiveMode=" + (ExclusiveMode ? "True" : "False"));
                lines.Add("LinkVolumes=" + (LinkVolumes ? "True" : "False"));
                lines.Add("MainDelayMs=" + MainDelayMs.ToString());
                lines.Add("TargetIds=" + string.Join("||", TargetIds.ToArray()));
                lines.Add("TargetNames=" + string.Join("||", TargetNames.ToArray()));
                List<string> delayPairs = new List<string>();
                foreach (KeyValuePair<string, int> kv in DelaysById)
                {
                    if (kv.Value > 0)
                    {
                        delayPairs.Add(kv.Key + "=" + kv.Value.ToString());
                    }
                }
                lines.Add("Delays=" + string.Join("||", delayPairs.ToArray()));
                File.WriteAllLines(path, lines.ToArray());
            }
            catch { }
        }
    }

    #endregion

    #region Core Audio Helpers & Multi-Output Engine

    class AudioDeviceInfo
    {
        public string Id;
        public string Name;
        public bool IsDefault;
        public int VolumePercent;
        public bool IsMuted;
        public string NativeFormatSummary;

        public override string ToString()
        {
            return IsDefault ? (Name + "  [Default]") : Name;
        }
    }

    static class AudioConstants
    {
        public const int CLSCTX_ALL = 23;
        public const int AUDCLNT_SHAREMODE_SHARED = 0;
        public const int AUDCLNT_SHAREMODE_EXCLUSIVE = 1;
        public const int AUDCLNT_E_BUFFER_SIZE_NOT_ALIGNED = unchecked((int)0x88890019);
        public const uint AUDCLNT_STREAMFLAGS_LOOPBACK = 0x00020000u;
        public const uint AUDCLNT_STREAMFLAGS_EVENTCALLBACK = 0x00040000u;
        public const uint AUDCLNT_STREAMFLAGS_AUTOCONVERTPCM = 0x80000000u;
        public const uint AUDCLNT_STREAMFLAGS_SRC_DEFAULT_QUALITY = 0x08000000u;
        public const uint AUDCLNT_BUFFERFLAGS_SILENT = 0x2u;

        public const uint BUS_SAMPLE_RATE = 44100u;
        public const ushort BUS_CHANNELS = 2;

        public static readonly Guid IID_IAudioClient = new Guid("1CB9AD4C-DBFA-4c32-B178-C2F568A703B2");
        public static readonly Guid IID_IAudioClient3 = new Guid("7ED4EE07-8E67-4CD4-8C1A-2B7A5987AD42");
        public static readonly Guid IID_IAudioCaptureClient = new Guid("C8ADBD64-E71E-48a0-A4DE-185C395CD317");
        public static readonly Guid IID_IAudioRenderClient = new Guid("F294ACFC-3146-4483-A7BF-ADDCA7C260E2");
        public static readonly Guid IID_IAudioEndpointVolume = new Guid("5CDF2C82-841E-4546-9722-0CF74078229A");
        public static readonly Guid KSDATAFORMAT_SUBTYPE_IEEE_FLOAT = new Guid("00000003-0000-0010-8000-00aa00389b71");

        public static PROPERTYKEY PKEY_Device_FriendlyName = new PROPERTYKEY
        {
            fmtid = new Guid("a45c254e-df1c-4efd-8020-67d146a850e0"),
            pid = 14
        };
    }

    static class AudioHelper
    {
        public static void SafeRelease(object comObj)
        {
            if (comObj != null && Marshal.IsComObject(comObj))
            {
                try { Marshal.ReleaseComObject(comObj); } catch { }
            }
        }

        public static List<AudioDeviceInfo> EnumerateActiveRenderDevices()
        {
            List<AudioDeviceInfo> list = new List<AudioDeviceInfo>();
            IMMDeviceEnumerator enumerator = null;
            IMMDeviceCollection col = null;
            try
            {
                enumerator = (IMMDeviceEnumerator)(new MMDeviceEnumeratorComObject());
                string defaultId = "";
                IMMDevice defDev = null;
                if (enumerator.GetDefaultAudioEndpoint(0, 0, out defDev) >= 0 && defDev != null)
                {
                    defDev.GetId(out defaultId);
                    SafeRelease(defDev);
                }

                if (enumerator.EnumAudioEndpoints(0, 1, out col) < 0 || col == null) return list;
                uint count;
                if (col.GetCount(out count) < 0) return list;

                for (uint i = 0; i < count; i++)
                {
                    IMMDevice dev = null;
                    if (col.Item(i, out dev) < 0 || dev == null) continue;
                    try
                    {
                        string id = "";
                        dev.GetId(out id);
                        string name = GetFriendlyName(dev);
                        if (string.IsNullOrEmpty(name)) continue;

                        AudioDeviceInfo info = new AudioDeviceInfo();
                        info.Id = id;
                        info.Name = name;
                        info.IsDefault = string.Equals(id, defaultId, StringComparison.OrdinalIgnoreCase);

                        int pct;
                        bool muted;
                        GetVolume(dev, out pct, out muted);
                        info.VolumePercent = pct;
                        info.IsMuted = muted;
                        info.NativeFormatSummary = GetMixFormatSummary(dev);
                        list.Add(info);
                    }
                    finally
                    {
                        SafeRelease(dev);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Write("EnumerateActiveRenderDevices error: " + ex.Message);
            }
            finally
            {
                SafeRelease(col);
                SafeRelease(enumerator);
            }

            list.Sort(delegate(AudioDeviceInfo a, AudioDeviceInfo b)
            {
                if (a.IsDefault != b.IsDefault) return a.IsDefault ? -1 : 1;
                return string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase);
            });
            return list;
        }

        public static string GetFriendlyName(IMMDevice dev)
        {
            IPropertyStore store = null;
            if (dev.OpenPropertyStore(0, out store) < 0 || store == null) return null;
            try
            {
                PROPVARIANT pv;
                if (store.GetValue(ref AudioConstants.PKEY_Device_FriendlyName, out pv) < 0 || pv.ptr == IntPtr.Zero)
                    return null;
                string name = Marshal.PtrToStringUni(pv.ptr);
                Marshal.FreeCoTaskMem(pv.ptr);
                return name;
            }
            finally
            {
                SafeRelease(store);
            }
        }

        public static void GetVolume(IMMDevice dev, out int pct, out bool muted)
        {
            pct = -1;
            muted = false;
            object obj = null;
            Guid iid = AudioConstants.IID_IAudioEndpointVolume;
            if (dev.Activate(ref iid, AudioConstants.CLSCTX_ALL, IntPtr.Zero, out obj) < 0 || obj == null) return;
            IAudioEndpointVolume vol = (IAudioEndpointVolume)obj;
            try
            {
                float scalar = 0f;
                if (vol.GetMasterVolumeLevelScalar(out scalar) >= 0)
                    pct = (int)Math.Round(scalar * 100.0f);
                bool m = false;
                if (vol.GetMute(out m) >= 0)
                    muted = m;
            }
            finally
            {
                SafeRelease(vol);
            }
        }

        public static string GetMixFormatSummary(IMMDevice dev)
        {
            IAudioClient ac = null;
            IntPtr pFmt = IntPtr.Zero;
            try
            {
                ac = ActivateAudioClient(dev);
                if (ac.GetMixFormat(out pFmt) < 0 || pFmt == IntPtr.Zero) return "";
                WAVEFORMATEX fmt = (WAVEFORMATEX)Marshal.PtrToStructure(pFmt, typeof(WAVEFORMATEX));
                double khz = fmt.nSamplesPerSec / 1000.0;
                string khzStr = (fmt.nSamplesPerSec % 1000 == 0) ? ((int)khz).ToString() : khz.ToString("F1");
                return string.Format("{0} kHz / {1}-bit / {2}ch", khzStr, fmt.wBitsPerSample, fmt.nChannels);
            }
            catch
            {
                return "";
            }
            finally
            {
                if (pFmt != IntPtr.Zero) Marshal.FreeCoTaskMem(pFmt);
                SafeRelease(ac);
            }
        }

        public static IAudioClient ActivateAudioClient(IMMDevice dev)
        {
            object obj;
            Guid iid = AudioConstants.IID_IAudioClient;
            int hr = dev.Activate(ref iid, AudioConstants.CLSCTX_ALL, IntPtr.Zero, out obj);
            if (hr < 0 || obj == null) throw new COMException("Activate(IAudioClient) failed", hr);
            return (IAudioClient)obj;
        }

        public static IAudioClient3 TryActivateAudioClient3(IMMDevice dev)
        {
            object obj;
            Guid iid = AudioConstants.IID_IAudioClient3;
            int hr = dev.Activate(ref iid, AudioConstants.CLSCTX_ALL, IntPtr.Zero, out obj);
            if (hr < 0 || obj == null) return null;
            return obj as IAudioClient3;
        }

        public static IntPtr AllocBusFloat32Format()
        {
            WAVEFORMATEXTENSIBLE wf = new WAVEFORMATEXTENSIBLE();
            wf.Format.wFormatTag = 0xFFFE;
            wf.Format.nChannels = AudioConstants.BUS_CHANNELS;
            wf.Format.nSamplesPerSec = AudioConstants.BUS_SAMPLE_RATE;
            wf.Format.wBitsPerSample = 32;
            wf.Format.nBlockAlign = (ushort)(wf.Format.nChannels * 4);
            wf.Format.nAvgBytesPerSec = wf.Format.nSamplesPerSec * wf.Format.nBlockAlign;
            wf.Format.cbSize = 22;
            wf.wValidBitsPerSample = 32;
            wf.dwChannelMask = 3u;
            wf.SubFormat = AudioConstants.KSDATAFORMAT_SUBTYPE_IEEE_FLOAT;

            IntPtr ptr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(WAVEFORMATEXTENSIBLE)));
            Marshal.StructureToPtr(wf, ptr, false);
            return ptr;
        }

        public static IntPtr AllocPcm16Format(uint sampleRate)
        {
            WAVEFORMATEX pcm16 = new WAVEFORMATEX();
            pcm16.wFormatTag = 1;
            pcm16.nChannels = 2;
            pcm16.nSamplesPerSec = sampleRate;
            pcm16.wBitsPerSample = 16;
            pcm16.nBlockAlign = 4;
            pcm16.nAvgBytesPerSec = sampleRate * 4u;
            pcm16.cbSize = 0;

            IntPtr ptr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(WAVEFORMATEX)));
            Marshal.StructureToPtr(pcm16, ptr, false);
            return ptr;
        }

        public static int TrySetRawMode(IAudioClient3 client3)
        {
            AudioClientProperties props = new AudioClientProperties();
            props.cbSize = (uint)Marshal.SizeOf(typeof(AudioClientProperties));
            props.bIsOffload = false;
            props.eCategory = 6; // AudioCategory_GameEffects
            props.Options = 1u;  // AUDCLNT_STREAMOPTIONS_RAW

            IntPtr pProps = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(AudioClientProperties)));
            try
            {
                Marshal.StructureToPtr(props, pProps, false);
                return client3.SetClientProperties(pProps);
            }
            finally
            {
                Marshal.FreeHGlobal(pProps);
            }
        }

        public static IMMDevice GetDeviceById(IMMDeviceEnumerator enumerator, string id)
        {
            IMMDevice dev = null;
            int hr = enumerator.GetDevice(id, out dev);
            if (hr < 0 || dev == null) return null;
            int state = 0;
            if (dev.GetState(out state) < 0 || state != 1)
            {
                SafeRelease(dev);
                return null;
            }
            return dev;
        }

        public static string GetDefaultRenderDeviceId()
        {
            IMMDeviceEnumerator en = null;
            IMMDevice dev = null;
            try
            {
                en = (IMMDeviceEnumerator)(new MMDeviceEnumeratorComObject());
                if (en.GetDefaultAudioEndpoint(0, 0, out dev) >= 0 && dev != null)
                {
                    string id = "";
                    dev.GetId(out id);
                    return id;
                }
            }
            catch { }
            finally
            {
                SafeRelease(dev);
                SafeRelease(en);
            }
            return "";
        }

        public static bool SetDefaultPlaybackDevice(string deviceId)
        {
            if (string.IsNullOrEmpty(deviceId)) return false;
            IPolicyConfig pc = null;
            try
            {
                pc = (IPolicyConfig)(new PolicyConfigClientComObject());
                int hr0 = pc.SetDefaultEndpoint(deviceId, 0);
                int hr1 = pc.SetDefaultEndpoint(deviceId, 1);
                int hr2 = pc.SetDefaultEndpoint(deviceId, 2);
                Logger.Write(string.Format("SetDefaultPlaybackDevice('{0}'): hr=[0x{1:X8}, 0x{2:X8}, 0x{3:X8}]",
                    deviceId, hr0, hr1, hr2));
                return hr0 >= 0 && hr1 >= 0 && hr2 >= 0;
            }
            catch (Exception ex)
            {
                Logger.Write("SetDefaultPlaybackDevice FAILED: " + ex.Message);
                return false;
            }
            finally
            {
                SafeRelease(pc);
            }
        }

        public static void EnsureUnmuted(string deviceId)
        {
            SetMute(deviceId, false, true);
        }

        public static void GetVolumeById(string deviceId, out int pct, out bool muted)
        {
            pct = -1;
            muted = false;
            if (string.IsNullOrEmpty(deviceId)) return;
            IMMDeviceEnumerator en = null;
            IMMDevice dev = null;
            try
            {
                en = (IMMDeviceEnumerator)(new MMDeviceEnumeratorComObject());
                dev = GetDeviceById(en, deviceId);
                if (dev == null) return;
                GetVolume(dev, out pct, out muted);
            }
            catch { }
            finally
            {
                SafeRelease(dev);
                SafeRelease(en);
            }
        }

        public static void SetVolume(string deviceId, int percent)
        {
            if (string.IsNullOrEmpty(deviceId)) return;
            if (percent < 0) percent = 0;
            if (percent > 100) percent = 100;
            IMMDeviceEnumerator en = null;
            IMMDevice dev = null;
            IAudioEndpointVolume vol = null;
            try
            {
                en = (IMMDeviceEnumerator)(new MMDeviceEnumeratorComObject());
                dev = GetDeviceById(en, deviceId);
                if (dev == null) return;
                object obj;
                Guid iid = AudioConstants.IID_IAudioEndpointVolume;
                if (dev.Activate(ref iid, AudioConstants.CLSCTX_ALL, IntPtr.Zero, out obj) >= 0 && obj != null)
                {
                    vol = (IAudioEndpointVolume)obj;
                    vol.SetMasterVolumeLevelScalar(percent / 100.0f, IntPtr.Zero);
                }
            }
            catch (Exception ex)
            {
                Logger.Write("SetVolume error: " + ex.Message);
            }
            finally
            {
                SafeRelease(vol);
                SafeRelease(dev);
                SafeRelease(en);
            }
        }

        public static void SetMute(string deviceId, bool mute, bool onlyIfChanged)
        {
            if (string.IsNullOrEmpty(deviceId)) return;
            IMMDeviceEnumerator en = null;
            IMMDevice dev = null;
            IAudioEndpointVolume vol = null;
            try
            {
                en = (IMMDeviceEnumerator)(new MMDeviceEnumeratorComObject());
                dev = GetDeviceById(en, deviceId);
                if (dev == null) return;
                object obj;
                Guid iid = AudioConstants.IID_IAudioEndpointVolume;
                if (dev.Activate(ref iid, AudioConstants.CLSCTX_ALL, IntPtr.Zero, out obj) >= 0 && obj != null)
                {
                    vol = (IAudioEndpointVolume)obj;
                    if (onlyIfChanged)
                    {
                        bool current = false;
                        if (vol.GetMute(out current) >= 0 && current == mute) return;
                    }
                    vol.SetMute(mute, IntPtr.Zero);
                    Logger.Write(string.Format("SetMute({0}) -> {1}", deviceId, mute));
                }
            }
            catch (Exception ex)
            {
                Logger.Write("SetMute error: " + ex.Message);
            }
            finally
            {
                SafeRelease(vol);
                SafeRelease(dev);
                SafeRelease(en);
            }
        }

        public static AudioDeviceInfo FindVirtualBusDevice(List<AudioDeviceInfo> devices)
        {
            AudioDeviceInfo fallback = null;
            for (int i = 0; i < devices.Count; i++)
            {
                string n = devices[i].Name;
                if (string.Equals(n, "CABLE Input (VB-Audio Virtual Cable)", StringComparison.OrdinalIgnoreCase))
                {
                    return devices[i];
                }
                if (fallback == null && n.IndexOf("CABLE Input", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    fallback = devices[i];
                }
            }
            return fallback;
        }
    }

    class TargetWorker
    {
        public readonly string DeviceId;
        public readonly string DeviceName;
        private readonly bool _preferExclusive;

        private Thread _thread;
        private int _stopFlag = 0;

        public const int MAX_DELAY_MS = 2500;
        private const int DELAY_CAP_SAMPLES = (int)((AudioConstants.BUS_SAMPLE_RATE * 2550u) / 1000u) * 2;

        // Per-target real-time delay line (always fed so live slider increases have instant audio)
        private readonly object _delayLock = new object();
        private float[] _delayLine;
        private int _delayWritePos = 0;
        private float[] _delayOutScratch = new float[8192];
        private int _delayMs = 0;

        // Circular float32 stereo ring buffer (44.1 kHz bus)
        private readonly object _ringLock = new object();
        private float[] _ring;
        private int _ringCapSamples;
        private int _ringRead = 0;
        private int _ringWrite = 0;
        private int _ringCount = 0;

        private volatile string _status = "Starting...";
        private volatile bool _isActive = false;

        public string Status { get { return _status; } }
        public bool IsActive { get { return _isActive; } }
        public bool PreferExclusive { get { return _preferExclusive; } }
        public int DelayMs { get { return Interlocked.CompareExchange(ref _delayMs, 0, 0); } }

        public TargetWorker(string deviceId, string deviceName, bool preferExclusive, int initialDelayMs)
        {
            DeviceId = deviceId;
            DeviceName = deviceName;
            _preferExclusive = preferExclusive;
            if (initialDelayMs < 0) initialDelayMs = 0;
            if (initialDelayMs > MAX_DELAY_MS) initialDelayMs = MAX_DELAY_MS;
            _delayMs = initialDelayMs;
            _delayLine = new float[DELAY_CAP_SAMPLES];
            // Default cap: ~25 ms @ 44.1 kHz stereo
            _ringCapSamples = (int)((AudioConstants.BUS_SAMPLE_RATE * 25u) / 1000u) * 2;
            _ring = new float[_ringCapSamples];
        }

        public void SetDelayMs(int ms)
        {
            if (ms < 0) ms = 0;
            if (ms > MAX_DELAY_MS) ms = MAX_DELAY_MS;
            int prev = Interlocked.Exchange(ref _delayMs, ms);
            if (prev != ms)
            {
                Logger.Write(string.Format("[Target:{0}] Delay set to {1}ms", DeviceName, ms));
            }
        }

        public void Start()
        {
            if (_thread != null) return;
            _thread = new Thread(RunLoop);
            _thread.IsBackground = true;
            _thread.SetApartmentState(ApartmentState.MTA);
            _thread.Name = "Target_" + DeviceName;
            _thread.Start();
        }

        public void RequestStop()
        {
            Interlocked.Exchange(ref _stopFlag, 1);
            _isActive = false;
            _status = "Stopping...";
        }

        public void Join(int timeoutMs)
        {
            if (_thread != null && _thread.IsAlive)
            {
                try { _thread.Join(timeoutMs); } catch { }
            }
            _status = "Idle";
        }

        public void PushFloatSamples(float[] samples, int count)
        {
            if (count <= 0 || Interlocked.CompareExchange(ref _stopFlag, 0, 0) != 0) return;

            int dMs = Interlocked.CompareExchange(ref _delayMs, 0, 0);
            float[] toPush = samples;

            // Always keep the delay line fed so dragging the slider up has instant audio history
            lock (_delayLock)
            {
                int srcOff = 0;
                int remWrite = count;
                if (remWrite >= DELAY_CAP_SAMPLES)
                {
                    srcOff = remWrite - DELAY_CAP_SAMPLES;
                    remWrite = DELAY_CAP_SAMPLES;
                }

                int writeStart = _delayWritePos;
                int firstW = Math.Min(remWrite, DELAY_CAP_SAMPLES - writeStart);
                Buffer.BlockCopy(samples, srcOff * 4, _delayLine, writeStart * 4, firstW * 4);
                int secondW = remWrite - firstW;
                if (secondW > 0)
                {
                    Buffer.BlockCopy(samples, (srcOff + firstW) * 4, _delayLine, 0, secondW * 4);
                }

                int newWritePos = (writeStart + remWrite) % DELAY_CAP_SAMPLES;

                if (dMs > 0)
                {
                    int delaySamples = (int)(((long)dMs * AudioConstants.BUS_SAMPLE_RATE) / 1000L) * 2;
                    if (delaySamples > DELAY_CAP_SAMPLES - 2) delaySamples = DELAY_CAP_SAMPLES - 2;
                    if (_delayOutScratch.Length < count)
                    {
                        _delayOutScratch = new float[count];
                    }

                    int readPos = (writeStart - delaySamples) % DELAY_CAP_SAMPLES;
                    if (readPos < 0) readPos += DELAY_CAP_SAMPLES;

                    int firstR = Math.Min(count, DELAY_CAP_SAMPLES - readPos);
                    Buffer.BlockCopy(_delayLine, readPos * 4, _delayOutScratch, 0, firstR * 4);
                    int secondR = count - firstR;
                    if (secondR > 0)
                    {
                        Buffer.BlockCopy(_delayLine, 0, _delayOutScratch, firstR * 4, secondR * 4);
                    }
                    toPush = _delayOutScratch;
                }

                _delayWritePos = newWritePos;
            }

            lock (_ringLock)
            {
                if (count >= _ringCapSamples)
                {
                    int offset = count - _ringCapSamples;
                    Buffer.BlockCopy(toPush, offset * 4, _ring, 0, _ringCapSamples * 4);
                    _ringRead = 0;
                    _ringWrite = 0;
                    _ringCount = _ringCapSamples;
                    return;
                }

                int free = _ringCapSamples - _ringCount;
                if (count > free)
                {
                    int drop = count - free;
                    _ringRead = (_ringRead + drop) % _ringCapSamples;
                    _ringCount -= drop;
                }

                int first = Math.Min(count, _ringCapSamples - _ringWrite);
                Buffer.BlockCopy(toPush, 0, _ring, _ringWrite * 4, first * 4);
                int rem = count - first;
                if (rem > 0)
                {
                    Buffer.BlockCopy(toPush, first * 4, _ring, 0, rem * 4);
                }
                _ringWrite = (_ringWrite + count) % _ringCapSamples;
                _ringCount += count;
            }
        }

        private int PopFloatSamples(float[] dst, int maxSamples)
        {
            lock (_ringLock)
            {
                int take = _ringCount < maxSamples ? _ringCount : maxSamples;
                if (take > 0)
                {
                    int first = Math.Min(take, _ringCapSamples - _ringRead);
                    Buffer.BlockCopy(_ring, _ringRead * 4, dst, 0, first * 4);
                    int rem = take - first;
                    if (rem > 0)
                    {
                        Buffer.BlockCopy(_ring, 0, dst, first * 4, rem * 4);
                    }
                    _ringRead = (_ringRead + take) % _ringCapSamples;
                    _ringCount -= take;
                }
                return take;
            }
        }

        private int PeekFrames()
        {
            lock (_ringLock) { return _ringCount / 2; }
        }

        private void ClearRing()
        {
            lock (_ringLock) { _ringRead = 0; _ringWrite = 0; _ringCount = 0; }
        }

        private void ResizeRing(int maxFrames)
        {
            if (maxFrames < 520) maxFrames = 520; // min ~11.8ms
            int newCap = maxFrames * 2;
            lock (_ringLock)
            {
                if (newCap != _ringCapSamples)
                {
                    _ringCapSamples = newCap;
                    _ring = new float[_ringCapSamples];
                    _ringRead = 0;
                    _ringWrite = 0;
                    _ringCount = 0;
                }
            }
        }

        private bool IsStopped()
        {
            return Interlocked.CompareExchange(ref _stopFlag, 0, 0) != 0;
        }

        private void RunLoop()
        {
            uint taskIdx = 0;
            IntPtr avrt = NativeMethods.AvSetMmThreadCharacteristics("Pro Audio", ref taskIdx);
            try { Thread.CurrentThread.Priority = ThreadPriority.Highest; } catch { }

            try
            {
                while (!IsStopped())
                {
                    try
                    {
                        RunSession();
                    }
                    catch (Exception ex)
                    {
                        _isActive = false;
                        if (!IsStopped())
                        {
                            _status = "Reconnecting...";
                            Logger.Write(string.Format("[Target:{0}] Error: {1}", DeviceName, ex.Message));
                        }
                    }

                    if (IsStopped()) break;
                    _status = "Reconnecting...";
                    for (int i = 0; i < 20 && !IsStopped(); i++)
                    {
                        Thread.Sleep(100);
                    }
                }
            }
            finally
            {
                _isActive = false;
                _status = "Idle";
                if (avrt != IntPtr.Zero) { try { NativeMethods.AvRevertMmThreadCharacteristics(avrt); } catch { } }
            }
        }

        private void RunSession()
        {
            IMMDeviceEnumerator enumerator = null;
            IMMDevice dev = null;
            IAudioClient client = null;
            IAudioRenderClient renderClient = null;
            AutoResetEvent renderEvent = null;
            IntPtr pBusFmt = IntPtr.Zero;
            IntPtr pPcm16 = IntPtr.Zero;
            IntPtr pNativeFmt = IntPtr.Zero;

            try
            {
                enumerator = (IMMDeviceEnumerator)(new MMDeviceEnumeratorComObject());
                dev = AudioHelper.GetDeviceById(enumerator, DeviceId);
                if (dev == null)
                {
                    _status = "Unavailable";
                    return;
                }

                // 1. Try Exclusive Mode 16-bit 44.1 kHz PCM if preferred
                uint bufFrames = 0;
                if (_preferExclusive)
                {
                    pPcm16 = AudioHelper.AllocPcm16Format(AudioConstants.BUS_SAMPLE_RATE);
                    if (TryInitExclusive(dev, pPcm16, out client, out bufFrames, out renderEvent))
                    {
                        double bufMs = (bufFrames * 1000.0) / AudioConstants.BUS_SAMPLE_RATE;
                        ResizeRing((int)Math.Max(bufFrames * 2u, 580u));
                        ClearRing();

                        object renObj;
                        Guid iidRen = AudioConstants.IID_IAudioRenderClient;
                        int hrRen = client.GetService(ref iidRen, out renObj);
                        if (hrRen < 0 || renObj == null) throw new COMException("Ex GetService failed", hrRen);
                        renderClient = (IAudioRenderClient)renObj;

                        IntPtr pInit;
                        int hrPg = renderClient.GetBuffer(bufFrames, out pInit);
                        if (hrPg < 0) throw new COMException("Ex pre-fill GetBuffer failed", hrPg);
                        int hrPr = renderClient.ReleaseBuffer(bufFrames, AudioConstants.AUDCLNT_BUFFERFLAGS_SILENT);
                        if (hrPr < 0) throw new COMException("Ex pre-fill ReleaseBuffer failed", hrPr);

                        int hrSt = client.Start();
                        if (hrSt < 0) throw new COMException("Ex Start failed", hrSt);

                        _status = string.Format("Exclusive {0:F1}ms", bufMs);
                        _isActive = true;
                        Logger.Write(string.Format("[Target:{0}] Started Exclusive 16-bit 44.1kHz ({1} frames, {2:F2}ms)", DeviceName, bufFrames, bufMs));

                        PumpExclusive(renderClient, renderEvent, bufFrames);
                        return;
                    }
                }

                // 2. Fallback: Shared RAW Mode (native 44.1 kHz float32 first with NO AutoConvert MFT)
                pBusFmt = AudioHelper.AllocBusFloat32Format();
                bool needSoftwareResample = false;
                bool usedNativeDirect = false;
                uint dstSampleRate = AudioConstants.BUS_SAMPLE_RATE;
                ushort dstChannels = AudioConstants.BUS_CHANNELS;
                int hrShared = -1;

                IAudioClient probe = AudioHelper.ActivateAudioClient(dev);
                try
                {
                    int hrFmt = probe.GetMixFormat(out pNativeFmt);
                    if (hrFmt < 0) pNativeFmt = IntPtr.Zero;
                }
                finally
                {
                    AudioHelper.SafeRelease(probe);
                }

                bool nativeMatchesBus = false;
                if (pNativeFmt != IntPtr.Zero)
                {
                    WAVEFORMATEX natProbe = (WAVEFORMATEX)Marshal.PtrToStructure(pNativeFmt, typeof(WAVEFORMATEX));
                    bool isFloat = (natProbe.wFormatTag == 3);
                    if (!isFloat && natProbe.wFormatTag == 0xFFFE && natProbe.cbSize >= 22)
                    {
                        WAVEFORMATEXTENSIBLE natExt = (WAVEFORMATEXTENSIBLE)Marshal.PtrToStructure(pNativeFmt, typeof(WAVEFORMATEXTENSIBLE));
                        isFloat = (natExt.SubFormat == AudioConstants.KSDATAFORMAT_SUBTYPE_IEEE_FLOAT);
                    }
                    nativeMatchesBus = isFloat
                        && natProbe.nSamplesPerSec == AudioConstants.BUS_SAMPLE_RATE
                        && natProbe.nChannels == AudioConstants.BUS_CHANNELS
                        && natProbe.wBitsPerSample == 32;
                }

                if (nativeMatchesBus)
                {
                    hrShared = TryInitSharedNativeLowLatency(dev, pNativeFmt, out client);
                    if (hrShared >= 0)
                    {
                        usedNativeDirect = true;
                    }
                    else
                    {
                        AudioHelper.SafeRelease(client);
                        client = null;
                    }
                }

                if (hrShared < 0)
                {
                    hrShared = TryInitSharedRaw(dev, pBusFmt, true, 250000L, out client);
                }

                if (hrShared < 0)
                {
                    // 3. Final fallback: Shared RAW Mode at target's native MixFormat + software resample
                    Logger.Write(string.Format("[Target:{0}] Shared AutoConvert failed (hr=0x{1:X8}); trying native MixFormat resample.", DeviceName, hrShared));
                    AudioHelper.SafeRelease(client);
                    client = null;

                    if (pNativeFmt == IntPtr.Zero)
                    {
                        throw new COMException("GetMixFormat failed", hrShared);
                    }

                    WAVEFORMATEX natFmt = (WAVEFORMATEX)Marshal.PtrToStructure(pNativeFmt, typeof(WAVEFORMATEX));
                    dstSampleRate = natFmt.nSamplesPerSec;
                    dstChannels = natFmt.nChannels;
                    needSoftwareResample = true;

                    hrShared = TryInitSharedRaw(dev, pNativeFmt, false, 250000L, out client);
                    if (hrShared < 0)
                    {
                        throw new COMException("Target Shared init failed", hrShared);
                    }
                }

                int hrBs = client.GetBufferSize(out bufFrames);
                if (hrBs < 0 || bufFrames == 0) throw new COMException("Shared GetBufferSize failed", hrBs);

                object sRenObj;
                Guid sIidRen = AudioConstants.IID_IAudioRenderClient;
                int sHrRen = client.GetService(ref sIidRen, out sRenObj);
                if (sHrRen < 0 || sRenObj == null) throw new COMException("Shared GetService failed", sHrRen);
                renderClient = (IAudioRenderClient)sRenObj;

                ResizeRing((int)((AudioConstants.BUS_SAMPLE_RATE * 18u) / 1000u));
                ClearRing();

                int sHrStart = client.Start();
                if (sHrStart < 0) throw new COMException("Shared Start failed", sHrStart);

                if (needSoftwareResample)
                {
                    _status = string.Format("Shared {0:F1}kHz", dstSampleRate / 1000.0);
                    Logger.Write(string.Format("[Target:{0}] Started Shared RAW (resampled 44.1kHz -> {1}Hz, {2}ch, buf={3} frames)",
                        DeviceName, dstSampleRate, dstChannels, bufFrames));
                }
                else if (usedNativeDirect)
                {
                    _status = "Shared RAW";
                    Logger.Write(string.Format("[Target:{0}] Started Shared RAW (native 44.1kHz float32, no AutoConvert, buf={1} frames)",
                        DeviceName, bufFrames));
                }
                else
                {
                    _status = "Shared RAW";
                    Logger.Write(string.Format("[Target:{0}] Started Shared RAW (AutoConvert 44.1kHz float32, buf={1} frames)",
                        DeviceName, bufFrames));
                }
                _isActive = true;

                PumpShared(client, renderClient, bufFrames, dstSampleRate, dstChannels, needSoftwareResample);
            }
            finally
            {
                _isActive = false;
                if (client != null) { try { client.Stop(); } catch { } }
                if (renderEvent != null) { try { renderEvent.Close(); } catch { } }
                if (pBusFmt != IntPtr.Zero) Marshal.FreeHGlobal(pBusFmt);
                if (pPcm16 != IntPtr.Zero) Marshal.FreeHGlobal(pPcm16);
                if (pNativeFmt != IntPtr.Zero) Marshal.FreeCoTaskMem(pNativeFmt);
                AudioHelper.SafeRelease(renderClient);
                AudioHelper.SafeRelease(client);
                AudioHelper.SafeRelease(dev);
                AudioHelper.SafeRelease(enumerator);
            }
        }

        private bool TryInitExclusive(IMMDevice dev, IntPtr pPcm16, out IAudioClient outClient, out uint outBufFrames, out AutoResetEvent outEvent)
        {
            outClient = null;
            outBufFrames = 0;
            outEvent = null;

            long defPeriod = 100000L;
            long minPeriod = 30000L;
            IAudioClient probe = AudioHelper.ActivateAudioClient(dev);
            try
            {
                probe.GetDevicePeriod(out defPeriod, out minPeriod);
                if (minPeriod <= 0) minPeriod = 30000L;
                if (defPeriod <= 0) defPeriod = 100000L;
                IntPtr pClose;
                if (probe.IsFormatSupported(AudioConstants.AUDCLNT_SHAREMODE_EXCLUSIVE, pPcm16, out pClose) != 0)
                {
                    return false;
                }
            }
            finally
            {
                AudioHelper.SafeRelease(probe);
            }

            long[] periods = (minPeriod == defPeriod) ? new long[] { minPeriod } : new long[] { minPeriod, defPeriod };
            for (int i = 0; i < periods.Length; i++)
            {
                long p = periods[i];
                IAudioClient c = AudioHelper.ActivateAudioClient(dev);
                int hr = c.Initialize(AudioConstants.AUDCLNT_SHAREMODE_EXCLUSIVE, AudioConstants.AUDCLNT_STREAMFLAGS_EVENTCALLBACK, p, p, pPcm16, IntPtr.Zero);

                if (hr == AudioConstants.AUDCLNT_E_BUFFER_SIZE_NOT_ALIGNED)
                {
                    uint alignedFrames = 0;
                    int hrB = c.GetBufferSize(out alignedFrames);
                    AudioHelper.SafeRelease(c);
                    if (hrB >= 0 && alignedFrames > 0)
                    {
                        long alignedHns = (long)((10000000.0 * alignedFrames) / AudioConstants.BUS_SAMPLE_RATE + 0.5);
                        c = AudioHelper.ActivateAudioClient(dev);
                        hr = c.Initialize(AudioConstants.AUDCLNT_SHAREMODE_EXCLUSIVE, AudioConstants.AUDCLNT_STREAMFLAGS_EVENTCALLBACK, alignedHns, alignedHns, pPcm16, IntPtr.Zero);
                    }
                }

                if (hr >= 0)
                {
                    if (c.GetBufferSize(out outBufFrames) >= 0 && outBufFrames > 0)
                    {
                        AutoResetEvent evt = new AutoResetEvent(false);
                        if (c.SetEventHandle(evt.SafeWaitHandle.DangerousGetHandle()) >= 0)
                        {
                            outClient = c;
                            outEvent = evt;
                            return true;
                        }
                        evt.Close();
                    }
                }
                AudioHelper.SafeRelease(c);
            }
            return false;
        }

        private int TryInitSharedNativeLowLatency(IMMDevice dev, IntPtr pFmt, out IAudioClient outClient)
        {
            outClient = null;
            IAudioClient3 c3 = AudioHelper.TryActivateAudioClient3(dev);
            if (c3 != null)
            {
                AudioHelper.TrySetRawMode(c3);
                uint defF = 0, fundF = 0, minF = 0, maxF = 0;
                if (c3.GetSharedModeEnginePeriod(pFmt, out defF, out fundF, out minF, out maxF) >= 0 && minF > 0)
                {
                    int hr3 = c3.InitializeSharedAudioStream(0u, minF, pFmt, IntPtr.Zero);
                    if (hr3 >= 0)
                    {
                        outClient = (IAudioClient)(object)c3;
                        return hr3;
                    }
                }
                AudioHelper.SafeRelease(c3);
            }
            return TryInitSharedRaw(dev, pFmt, false, 200000L, out outClient);
        }

        private int TryInitSharedRaw(IMMDevice dev, IntPtr pFmt, bool allowAutoConvert, long bufferHns, out IAudioClient outClient)
        {
            outClient = null;
            uint flags = allowAutoConvert ? (AudioConstants.AUDCLNT_STREAMFLAGS_AUTOCONVERTPCM | AudioConstants.AUDCLNT_STREAMFLAGS_SRC_DEFAULT_QUALITY) : 0u;
            IAudioClient3 c3 = AudioHelper.TryActivateAudioClient3(dev);
            if (c3 != null)
            {
                AudioHelper.TrySetRawMode(c3);
                int hr = c3.Initialize(AudioConstants.AUDCLNT_SHAREMODE_SHARED, flags, bufferHns, 0L, pFmt, IntPtr.Zero);
                if (hr >= 0)
                {
                    outClient = (IAudioClient)(object)c3;
                    return hr;
                }
                AudioHelper.SafeRelease(c3);
            }

            IAudioClient c = AudioHelper.ActivateAudioClient(dev);
            int hr2 = c.Initialize(AudioConstants.AUDCLNT_SHAREMODE_SHARED, flags, bufferHns, 0L, pFmt, IntPtr.Zero);
            if (hr2 >= 0)
            {
                outClient = c;
                return hr2;
            }
            AudioHelper.SafeRelease(c);
            return hr2;
        }

        private void PumpExclusive(IAudioRenderClient renderClient, AutoResetEvent renderEvent, uint bufFrames)
        {
            int needSamples = (int)bufFrames * 2;
            float[] floatBuf = new float[needSamples];
            short[] shortBuf = new short[needSamples];

            while (!IsStopped())
            {
                if (!renderEvent.WaitOne(20)) continue;
                if (IsStopped()) break;

                IntPtr pDst;
                int hr = renderClient.GetBuffer(bufFrames, out pDst);
                if (hr < 0) throw new COMException("Ex Render GetBuffer failed", hr);

                int got = PopFloatSamples(floatBuf, needSamples);
                if (got == 0)
                {
                    hr = renderClient.ReleaseBuffer(bufFrames, AudioConstants.AUDCLNT_BUFFERFLAGS_SILENT);
                }
                else
                {
                    for (int i = 0; i < got; i++)
                    {
                        float v = floatBuf[i];
                        if (v > 1.0f) v = 1.0f;
                        else if (v < -1.0f) v = -1.0f;
                        shortBuf[i] = (short)(v * 32767.0f);
                    }
                    if (got < needSamples)
                    {
                        Array.Clear(shortBuf, got, needSamples - got);
                    }
                    Marshal.Copy(shortBuf, 0, pDst, needSamples);
                    hr = renderClient.ReleaseBuffer(bufFrames, 0u);
                }
                if (hr < 0) throw new COMException("Ex Render ReleaseBuffer failed", hr);
            }
        }

        private void PumpShared(IAudioClient client, IAudioRenderClient renderClient, uint bufFrames, uint dstSampleRate, ushort dstChannels, bool resample)
        {
            uint maxPad = (dstSampleRate * 18u) / 1000u;
            if (maxPad > (bufFrames * 3u) / 4u) maxPad = (bufFrames * 3u) / 4u;

            float[] srcBuf = new float[8192];
            float[] dstBuf = new float[16384];
            double step = (double)AudioConstants.BUS_SAMPLE_RATE / (double)dstSampleRate;
            double phase = 0.0;

            while (!IsStopped())
            {
                uint availRingFrames = (uint)PeekFrames();
                if (availRingFrames == 0)
                {
                    Thread.Sleep(1);
                    continue;
                }

                uint padding;
                int hr = client.GetCurrentPadding(out padding);
                if (hr < 0) throw new COMException("Shared GetCurrentPadding failed", hr);

                if (padding >= maxPad || bufFrames <= padding)
                {
                    Thread.Sleep(1);
                    continue;
                }

                uint spaceFrames = bufFrames - padding;
                if (!resample)
                {
                    uint writeFrames = availRingFrames < spaceFrames ? availRingFrames : spaceFrames;
                    int needFloats = (int)writeFrames * 2;
                    if (srcBuf.Length < needFloats) srcBuf = new float[needFloats];
                    int gotFloats = PopFloatSamples(srcBuf, needFloats);
                    uint actualFrames = (uint)(gotFloats / 2);
                    if (actualFrames > 0)
                    {
                        IntPtr pDst;
                        hr = renderClient.GetBuffer(actualFrames, out pDst);
                        if (hr < 0) throw new COMException("Shared GetBuffer failed", hr);
                        Marshal.Copy(srcBuf, 0, pDst, (int)actualFrames * 2);
                        hr = renderClient.ReleaseBuffer(actualFrames, 0u);
                        if (hr < 0) throw new COMException("Shared ReleaseBuffer failed", hr);
                    }
                }
                else
                {
                    if (availRingFrames < 4)
                    {
                        Thread.Sleep(1);
                        continue;
                    }
                    uint srcReqFrames = (uint)Math.Min((double)availRingFrames, Math.Ceiling(spaceFrames * step) + 2);
                    if (srcReqFrames < 2) srcReqFrames = 2;
                    int srcReqFloats = (int)srcReqFrames * 2;
                    if (srcBuf.Length < srcReqFloats) srcBuf = new float[srcReqFloats];
                    int gotFloats = PopFloatSamples(srcBuf, srcReqFloats);
                    int gotFrames = gotFloats / 2;
                    if (gotFrames <= 1) continue;

                    int maxDstFloats = (int)spaceFrames * dstChannels;
                    if (dstBuf.Length < maxDstFloats) dstBuf = new float[maxDstFloats];

                    uint outFrames = 0;
                    double pos = phase;
                    while (pos < gotFrames - 1 && outFrames < spaceFrames)
                    {
                        int idx0 = (int)pos;
                        double frac = pos - idx0;
                        int idx1 = idx0 + 1;
                        for (int ch = 0; ch < dstChannels; ch++)
                        {
                            int sCh = ch < 2 ? ch : 1;
                            float s0 = srcBuf[idx0 * 2 + sCh];
                            float s1 = srcBuf[idx1 * 2 + sCh];
                            dstBuf[(int)outFrames * dstChannels + ch] = (float)(s0 + (s1 - s0) * frac);
                        }
                        outFrames++;
                        pos += step;
                    }
                    phase = pos - (double)(gotFrames - 1);
                    if (phase < 0.0) phase = 0.0;

                    if (outFrames > 0)
                    {
                        IntPtr pDst;
                        hr = renderClient.GetBuffer(outFrames, out pDst);
                        if (hr < 0) throw new COMException("Shared GetBuffer failed", hr);
                        Marshal.Copy(dstBuf, 0, pDst, (int)outFrames * dstChannels);
                        hr = renderClient.ReleaseBuffer(outFrames, 0u);
                        if (hr < 0) throw new COMException("Shared ReleaseBuffer failed", hr);
                    }
                }
            }
        }
    }

    class MainDelayWorker
    {
        public readonly string VirtualBusId;
        public readonly string VirtualBusName;
        public readonly string MainDeviceId;
        public readonly string MainDeviceName;

        private Thread _thread;
        private int _stopFlag = 0;
        private int _delayMs = 0;
        private volatile bool _isActive = false;
        private volatile string _status = "Starting...";

        public bool IsActive { get { return _isActive; } }
        public string Status { get { return _status; } }
        public int DelayMs { get { return Interlocked.CompareExchange(ref _delayMs, 0, 0); } }

        public MainDelayWorker(string virtualBusId, string virtualBusName, string mainDeviceId, string mainDeviceName, int initialDelayMs)
        {
            VirtualBusId = virtualBusId;
            VirtualBusName = virtualBusName;
            MainDeviceId = mainDeviceId;
            MainDeviceName = mainDeviceName;
            if (initialDelayMs < 0) initialDelayMs = 0;
            if (initialDelayMs > TargetWorker.MAX_DELAY_MS) initialDelayMs = TargetWorker.MAX_DELAY_MS;
            _delayMs = initialDelayMs;
        }

        public void SetDelayMs(int ms)
        {
            if (ms < 0) ms = 0;
            if (ms > TargetWorker.MAX_DELAY_MS) ms = TargetWorker.MAX_DELAY_MS;
            int prev = Interlocked.Exchange(ref _delayMs, ms);
            if (prev != ms)
            {
                Logger.Write(string.Format("[MainDelay] {0} delay set to {1}ms", MainDeviceName, ms));
            }
        }

        public void Start()
        {
            if (_thread != null) return;
            _thread = new Thread(RunLoop);
            _thread.IsBackground = true;
            _thread.SetApartmentState(ApartmentState.MTA);
            _thread.Name = "MainDelayWorker";
            _thread.Start();
        }

        public void RequestStop()
        {
            Interlocked.Exchange(ref _stopFlag, 1);
            _isActive = false;
            _status = "Stopping...";
        }

        public void Join(int timeoutMs)
        {
            if (_thread != null && _thread.IsAlive)
            {
                try { _thread.Join(timeoutMs); } catch { }
            }
            _status = "Idle";
        }

        private bool IsStopped()
        {
            return Interlocked.CompareExchange(ref _stopFlag, 0, 0) != 0;
        }

        private void RunLoop()
        {
            uint taskIdx = 0;
            IntPtr avrt = NativeMethods.AvSetMmThreadCharacteristics("Pro Audio", ref taskIdx);
            try { Thread.CurrentThread.Priority = ThreadPriority.Highest; } catch { }

            try
            {
                while (!IsStopped())
                {
                    try
                    {
                        RunSession();
                    }
                    catch (Exception ex)
                    {
                        _isActive = false;
                        if (!IsStopped())
                        {
                            _status = "Reconnecting...";
                            Logger.Write("[MainDelay] Error: " + ex.Message);
                        }
                    }

                    if (IsStopped()) break;
                    for (int i = 0; i < 20 && !IsStopped(); i++)
                    {
                        Thread.Sleep(100);
                    }
                }
            }
            finally
            {
                _isActive = false;
                _status = "Idle";
                if (avrt != IntPtr.Zero) { try { NativeMethods.AvRevertMmThreadCharacteristics(avrt); } catch { } }
            }
        }

        private void RunSession()
        {
            IMMDeviceEnumerator enumerator = null;
            IMMDevice busDev = null;
            IMMDevice mainDev = null;
            IAudioClient capClient = null;
            IAudioClient renClient = null;
            IAudioCaptureClient captureSvc = null;
            IAudioRenderClient renderSvc = null;
            AutoResetEvent capEvent = null;
            IntPtr pMainFmt = IntPtr.Zero;
            IntPtr pBusFmt = IntPtr.Zero;

            try
            {
                enumerator = (IMMDeviceEnumerator)(new MMDeviceEnumeratorComObject());
                busDev = AudioHelper.GetDeviceById(enumerator, VirtualBusId);
                mainDev = AudioHelper.GetDeviceById(enumerator, MainDeviceId);
                if (busDev == null || mainDev == null)
                {
                    _status = "Unavailable";
                    Logger.Write("[MainDelay] Virtual bus or main speaker unavailable.");
                    return;
                }

                IAudioClient probeMain = AudioHelper.ActivateAudioClient(mainDev);
                try
                {
                    int hrM = probeMain.GetMixFormat(out pMainFmt);
                    if (hrM < 0 || pMainFmt == IntPtr.Zero) throw new COMException("Main GetMixFormat failed", hrM);
                }
                finally { AudioHelper.SafeRelease(probeMain); }

                IAudioClient probeBus = AudioHelper.ActivateAudioClient(busDev);
                try
                {
                    int hrB = probeBus.GetMixFormat(out pBusFmt);
                    if (hrB < 0 || pBusFmt == IntPtr.Zero) throw new COMException("Bus GetMixFormat failed", hrB);
                }
                finally { AudioHelper.SafeRelease(probeBus); }

                WAVEFORMATEX mainFmt = (WAVEFORMATEX)Marshal.PtrToStructure(pMainFmt, typeof(WAVEFORMATEX));
                WAVEFORMATEX busFmt = (WAVEFORMATEX)Marshal.PtrToStructure(pBusFmt, typeof(WAVEFORMATEX));

                bool exactMatch = (mainFmt.nSamplesPerSec == busFmt.nSamplesPerSec)
                               && (mainFmt.nChannels == busFmt.nChannels)
                               && (mainFmt.wBitsPerSample == busFmt.wBitsPerSample);

                uint capFlags = AudioConstants.AUDCLNT_STREAMFLAGS_LOOPBACK;
                if (!exactMatch)
                {
                    capFlags |= (AudioConstants.AUDCLNT_STREAMFLAGS_AUTOCONVERTPCM | AudioConstants.AUDCLNT_STREAMFLAGS_SRC_DEFAULT_QUALITY);
                }

                bool eventDriven = false;
                capClient = AudioHelper.ActivateAudioClient(busDev);
                int hrCapInit = capClient.Initialize(
                    AudioConstants.AUDCLNT_SHAREMODE_SHARED,
                    capFlags | AudioConstants.AUDCLNT_STREAMFLAGS_EVENTCALLBACK,
                    200000L, 0L, pMainFmt, IntPtr.Zero);

                if (hrCapInit >= 0)
                {
                    eventDriven = true;
                }
                else
                {
                    AudioHelper.SafeRelease(capClient);
                    capClient = AudioHelper.ActivateAudioClient(busDev);
                    hrCapInit = capClient.Initialize(
                        AudioConstants.AUDCLNT_SHAREMODE_SHARED,
                        capFlags,
                        200000L, 0L, pMainFmt, IntPtr.Zero);
                    if (hrCapInit < 0) throw new COMException("MainDelay capture init failed", hrCapInit);
                }

                if (eventDriven)
                {
                    capEvent = new AutoResetEvent(false);
                    int hrE = capClient.SetEventHandle(capEvent.SafeWaitHandle.DangerousGetHandle());
                    if (hrE < 0) throw new COMException("MainDelay SetEventHandle failed", hrE);
                }

                // Initialize Main Speaker render in normal Shared Mode (NO RAW mode)
                // so 100% of Realtek APO / EQ / Windows Audio Enhancements remain active!
                renClient = AudioHelper.ActivateAudioClient(mainDev);
                int hrR = renClient.Initialize(AudioConstants.AUDCLNT_SHAREMODE_SHARED, 0u, 800000L, 0L, pMainFmt, IntPtr.Zero);
                if (hrR < 0) throw new COMException("MainDelay render init failed", hrR);

                uint renBufFrames = 0;
                int hrBs = renClient.GetBufferSize(out renBufFrames);
                if (hrBs < 0 || renBufFrames == 0) throw new COMException("MainDelay GetBufferSize failed", hrBs);

                object capObj;
                Guid iidCap = AudioConstants.IID_IAudioCaptureClient;
                int hrCs = capClient.GetService(ref iidCap, out capObj);
                if (hrCs < 0 || capObj == null) throw new COMException("MainDelay GetService(Capture) failed", hrCs);
                captureSvc = (IAudioCaptureClient)capObj;

                object renObj;
                Guid iidRen = AudioConstants.IID_IAudioRenderClient;
                int hrRs = renClient.GetService(ref iidRen, out renObj);
                if (hrRs < 0 || renObj == null) throw new COMException("MainDelay GetService(Render) failed", hrRs);
                renderSvc = (IAudioRenderClient)renObj;

                uint sr = mainFmt.nSamplesPerSec;
                int ch = mainFmt.nChannels;
                int blockAlign = mainFmt.nBlockAlign;
                if (blockAlign <= 0) blockAlign = ch * (mainFmt.wBitsPerSample / 8);

                // Pre-fill 20ms silence cushion before Start() to prevent 192 kHz underruns
                uint preFrames = (sr * 20u) / 1000u;
                if (preFrames > renBufFrames / 2u) preFrames = renBufFrames / 2u;
                if (preFrames > 0)
                {
                    IntPtr pPre;
                    int hrPg = renderSvc.GetBuffer(preFrames, out pPre);
                    if (hrPg >= 0)
                    {
                        renderSvc.ReleaseBuffer(preFrames, AudioConstants.AUDCLNT_BUFFERFLAGS_SILENT);
                    }
                }

                int hrSc = capClient.Start();
                if (hrSc < 0) throw new COMException("MainDelay capture Start failed", hrSc);
                int hrSr = renClient.Start();
                if (hrSr < 0) throw new COMException("MainDelay render Start failed", hrSr);

                // Byte-based circular delay line (lossless for any bit depth/float format)
                int delayCapBytes = (int)(((long)sr * 2550L) / 1000L) * blockAlign;
                byte[] delayLine = new byte[delayCapBytes];
                int delayWritePos = 0;
                byte[] incomingBuf = new byte[65536];
                byte[] outScratch = new byte[65536];

                uint maxPadFrames = (sr * 60u) / 1000u;
                if (maxPadFrames > (renBufFrames * 3u) / 4u) maxPadFrames = (renBufFrames * 3u) / 4u;

                _isActive = true;
                _status = exactMatch
                    ? string.Format("Lossless {0}kHz", sr / 1000.0)
                    : string.Format("Synced {0}kHz", sr / 1000.0);

                Logger.Write(string.Format("[MainDelay] Started (Non-RAW, native enhancements preserved): '{0}' -> '{1}' @ {2}Hz / {3}-bit / {4}ch (exactMatch={5}, eventDriven={6}, renBuf={7} frames, preFill={8} frames, maxPad={9} frames, delay={10}ms)",
                    VirtualBusName, MainDeviceName, sr, mainFmt.wBitsPerSample, ch, exactMatch, eventDriven, renBufFrames, preFrames, maxPadFrames, DelayMs));

                while (!IsStopped())
                {
                    uint pktFrames = 0;
                    int hr = captureSvc.GetNextPacketSize(out pktFrames);
                    if (hr < 0) throw new COMException("MainDelay GetNextPacketSize failed", hr);

                    if (pktFrames == 0)
                    {
                        if (eventDriven && capEvent != null) capEvent.WaitOne(10);
                        else Thread.Sleep(1);
                        continue;
                    }

                    while (pktFrames > 0 && !IsStopped())
                    {
                        IntPtr pData;
                        uint numFrames, flags;
                        ulong devPos, qpcPos;
                        hr = captureSvc.GetBuffer(out pData, out numFrames, out flags, out devPos, out qpcPos);
                        if (hr < 0) throw new COMException("MainDelay GetBuffer failed", hr);

                        try
                        {
                            int byteCount = (int)numFrames * blockAlign;
                            if (byteCount > 0)
                            {
                                if (incomingBuf.Length < byteCount) incomingBuf = new byte[byteCount];
                                if ((flags & AudioConstants.AUDCLNT_BUFFERFLAGS_SILENT) != 0)
                                {
                                    Array.Clear(incomingBuf, 0, byteCount);
                                }
                                else
                                {
                                    Marshal.Copy(pData, incomingBuf, 0, byteCount);
                                }

                                // Write incoming bytes into delay line
                                int srcOff = 0;
                                int remW = byteCount;
                                if (remW >= delayCapBytes)
                                {
                                    srcOff = remW - delayCapBytes;
                                    remW = delayCapBytes;
                                }
                                int writeStart = delayWritePos;
                                int firstW = Math.Min(remW, delayCapBytes - writeStart);
                                Buffer.BlockCopy(incomingBuf, srcOff, delayLine, writeStart, firstW);
                                int secondW = remW - firstW;
                                if (secondW > 0)
                                {
                                    Buffer.BlockCopy(incomingBuf, srcOff + firstW, delayLine, 0, secondW);
                                }
                                delayWritePos = (writeStart + remW) % delayCapBytes;

                                // Read delayed bytes
                                int dMs = Interlocked.CompareExchange(ref _delayMs, 0, 0);
                                byte[] renderSrc = incomingBuf;
                                if (dMs > 0)
                                {
                                    int delayBytes = (int)(((long)dMs * sr) / 1000L) * blockAlign;
                                    if (delayBytes > delayCapBytes - blockAlign) delayBytes = delayCapBytes - blockAlign;
                                    if (outScratch.Length < byteCount) outScratch = new byte[byteCount];

                                    int readPos = (writeStart - delayBytes) % delayCapBytes;
                                    if (readPos < 0) readPos += delayCapBytes;

                                    int firstR = Math.Min(byteCount, delayCapBytes - readPos);
                                    Buffer.BlockCopy(delayLine, readPos, outScratch, 0, firstR);
                                    int secondR = byteCount - firstR;
                                    if (secondR > 0)
                                    {
                                        Buffer.BlockCopy(delayLine, 0, outScratch, firstR, secondR);
                                    }
                                    renderSrc = outScratch;
                                }

                                // Push to main speaker with bounded padding to prevent drift
                                uint pad = 0;
                                hr = renClient.GetCurrentPadding(out pad);
                                if (hr < 0) throw new COMException("MainDelay GetCurrentPadding failed", hr);

                                if (pad <= maxPadFrames && renBufFrames > pad)
                                {
                                    uint writeFrames = numFrames < (renBufFrames - pad) ? numFrames : (renBufFrames - pad);
                                    if (writeFrames > 0)
                                    {
                                        IntPtr pDst;
                                        hr = renderSvc.GetBuffer(writeFrames, out pDst);
                                        if (hr < 0) throw new COMException("MainDelay Render GetBuffer failed", hr);
                                        Marshal.Copy(renderSrc, 0, pDst, (int)writeFrames * blockAlign);
                                        hr = renderSvc.ReleaseBuffer(writeFrames, 0u);
                                        if (hr < 0) throw new COMException("MainDelay Render ReleaseBuffer failed", hr);
                                    }
                                }
                            }
                        }
                        finally
                        {
                            int hrRel = captureSvc.ReleaseBuffer(numFrames);
                            if (hrRel < 0) throw new COMException("MainDelay ReleaseBuffer failed", hrRel);
                        }

                        hr = captureSvc.GetNextPacketSize(out pktFrames);
                        if (hr < 0) throw new COMException("MainDelay GetNextPacketSize failed", hr);
                    }
                }
            }
            finally
            {
                _isActive = false;
                if (capClient != null) { try { capClient.Stop(); } catch { } }
                if (renClient != null) { try { renClient.Stop(); } catch { } }
                if (capEvent != null) { try { capEvent.Close(); } catch { } }
                if (pMainFmt != IntPtr.Zero) Marshal.FreeCoTaskMem(pMainFmt);
                if (pBusFmt != IntPtr.Zero) Marshal.FreeCoTaskMem(pBusFmt);
                AudioHelper.SafeRelease(captureSvc);
                AudioHelper.SafeRelease(renderSvc);
                AudioHelper.SafeRelease(capClient);
                AudioHelper.SafeRelease(renClient);
                AudioHelper.SafeRelease(busDev);
                AudioHelper.SafeRelease(mainDev);
                AudioHelper.SafeRelease(enumerator);
            }
        }
    }

    class AudioMirrorEngine
    {
        private readonly object _lock = new object();
        private readonly Dictionary<string, TargetWorker> _workers = new Dictionary<string, TargetWorker>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, int> _targetDelays = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        private Thread _captureThread;
        private MainDelayWorker _mainDelayWorker;
        private int _stopFlag = 0;
        private volatile bool _isRunning = false;
        private volatile string _sourceId = "";
        private volatile string _sourceName = "";
        private volatile string _captureSourceId = "";
        private volatile string _captureSourceName = "";
        private volatile string _virtualBusId = "";
        private volatile string _restorableDefaultId = "";
        private volatile bool _virtualDelayActive = false;
        private volatile int _mainDelayMs = 0;
        private volatile string _sourceFormatSummary = "";
        private volatile bool _exclusiveMode = true;
        private List<AudioDeviceInfo> _desiredTargets = new List<AudioDeviceInfo>();
        private bool _timerBegun = false;

        public bool IsRunning { get { return _isRunning; } }
        public string SourceId { get { return _sourceId; } }
        public string SourceFormatSummary { get { return _sourceFormatSummary; } }
        public bool IsVirtualDelayActive { get { return _virtualDelayActive; } }
        public int MainDelayMs { get { return _mainDelayMs; } }
        public string MainDelayStatus
        {
            get
            {
                MainDelayWorker mdw = _mainDelayWorker;
                if (_virtualDelayActive && mdw != null) return mdw.Status;
                return "Direct 0ms";
            }
        }

        public int ActiveTargetCount
        {
            get
            {
                lock (_lock)
                {
                    int n = 0;
                    foreach (TargetWorker w in _workers.Values)
                    {
                        if (w.IsActive) n++;
                    }
                    return n;
                }
            }
        }

        public int SelectedTargetCount
        {
            get
            {
                lock (_lock) { return _desiredTargets.Count; }
            }
        }

        public Dictionary<string, string> GetTargetStatuses()
        {
            Dictionary<string, string> map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            lock (_lock)
            {
                foreach (KeyValuePair<string, TargetWorker> kv in _workers)
                {
                    map[kv.Key] = kv.Value.Status;
                }
            }
            return map;
        }

        public void Start(string sourceId, string sourceName, List<AudioDeviceInfo> targets, bool exclusiveMode, int mainDelayMs, string virtualBusId, string virtualBusName)
        {
            Stop();

            if (mainDelayMs < 0) mainDelayMs = 0;
            if (mainDelayMs > TargetWorker.MAX_DELAY_MS) mainDelayMs = TargetWorker.MAX_DELAY_MS;

            bool useVirtualDelay = (mainDelayMs > 0)
                                && !string.IsNullOrEmpty(virtualBusId)
                                && !string.Equals(sourceId, virtualBusId, StringComparison.OrdinalIgnoreCase);

            lock (_lock)
            {
                _sourceId = sourceId ?? "";
                _sourceName = sourceName ?? "";
                _exclusiveMode = exclusiveMode;
                _mainDelayMs = mainDelayMs;
                _virtualBusId = virtualBusId ?? "";
                _virtualDelayActive = useVirtualDelay;

                if (useVirtualDelay)
                {
                    _captureSourceId = virtualBusId;
                    _captureSourceName = string.IsNullOrEmpty(virtualBusName) ? virtualBusId : virtualBusName;
                    _restorableDefaultId = _sourceId;
                }
                else
                {
                    _captureSourceId = _sourceId;
                    _captureSourceName = _sourceName;
                    _restorableDefaultId = "";
                }

                _desiredTargets = new List<AudioDeviceInfo>();
                for (int i = 0; i < targets.Count; i++)
                {
                    string tid = targets[i].Id;
                    if (string.Equals(tid, _sourceId, StringComparison.OrdinalIgnoreCase)) continue;
                    if (useVirtualDelay && string.Equals(tid, _virtualBusId, StringComparison.OrdinalIgnoreCase)) continue;
                    _desiredTargets.Add(targets[i]);
                }
                Interlocked.Exchange(ref _stopFlag, 0);
                _isRunning = true;
            }

            if (NativeMethods.TimeBeginPeriod(1u) == 0u)
            {
                _timerBegun = true;
            }

            if (useVirtualDelay)
            {
                AudioHelper.EnsureUnmuted(_virtualBusId);
                bool switched = AudioHelper.SetDefaultPlaybackDevice(_virtualBusId);
                if (!switched)
                {
                    Logger.Write("WARNING: Failed to switch default playback device to virtual bus; falling back to Direct Mode.");
                    lock (_lock)
                    {
                        _virtualDelayActive = false;
                        _captureSourceId = _sourceId;
                        _captureSourceName = _sourceName;
                        _restorableDefaultId = "";
                    }
                }
                else
                {
                    _mainDelayWorker = new MainDelayWorker(_virtualBusId, _captureSourceName, _sourceId, _sourceName, mainDelayMs);
                    _mainDelayWorker.Start();
                }
            }

            Logger.Write(string.Format("Engine START: source='{0}', capture='{1}', targets={2}, exclusive={3}, mainDelay={4}ms, virtualDelay={5}",
                _sourceName, _captureSourceName, _desiredTargets.Count, _exclusiveMode, _mainDelayMs, _virtualDelayActive));

            SyncWorkers();

            _captureThread = new Thread(CaptureLoop);
            _captureThread.IsBackground = true;
            _captureThread.SetApartmentState(ApartmentState.MTA);
            _captureThread.Name = "AudioMirror_Capture";
            _captureThread.Start();
        }

        public void Stop()
        {
            Interlocked.Exchange(ref _stopFlag, 1);
            _isRunning = false;

            MainDelayWorker mdw = _mainDelayWorker;
            _mainDelayWorker = null;
            if (mdw != null) mdw.RequestStop();

            List<TargetWorker> toStop = new List<TargetWorker>();
            lock (_lock)
            {
                foreach (TargetWorker w in _workers.Values)
                {
                    w.RequestStop();
                    toStop.Add(w);
                }
                _workers.Clear();
            }

            if (_captureThread != null && _captureThread.IsAlive)
            {
                try { _captureThread.Join(1200); } catch { }
            }
            _captureThread = null;

            if (mdw != null)
            {
                mdw.Join(1000);
            }

            for (int i = 0; i < toStop.Count; i++)
            {
                toStop[i].Join(800);
            }

            RestoreDefaultEndpointIfNeeded();
            _virtualDelayActive = false;

            if (_timerBegun)
            {
                try { NativeMethods.TimeEndPeriod(1u); } catch { }
                _timerBegun = false;
            }

            Logger.Write("Engine STOP.");
        }

        public void RestoreDefaultEndpointIfNeeded()
        {
            string restoreId = "";
            lock (_lock)
            {
                if (!string.IsNullOrEmpty(_restorableDefaultId))
                {
                    restoreId = _restorableDefaultId;
                    _restorableDefaultId = "";
                }
            }
            if (!string.IsNullOrEmpty(restoreId))
            {
                Logger.Write("Restoring Windows default playback device to: " + restoreId);
                AudioHelper.SetDefaultPlaybackDevice(restoreId);
            }
        }

        public bool SetMainDelayLive(int delayMs)
        {
            if (delayMs < 0) delayMs = 0;
            if (delayMs > TargetWorker.MAX_DELAY_MS) delayMs = TargetWorker.MAX_DELAY_MS;
            _mainDelayMs = delayMs;
            MainDelayWorker mdw = _mainDelayWorker;
            if (_virtualDelayActive && delayMs > 0 && mdw != null)
            {
                mdw.SetDelayMs(delayMs);
                return true;
            }
            return false;
        }

        public void UpdateTargets(List<AudioDeviceInfo> targets)
        {
            lock (_lock)
            {
                _desiredTargets = new List<AudioDeviceInfo>();
                for (int i = 0; i < targets.Count; i++)
                {
                    string tid = targets[i].Id;
                    if (string.Equals(tid, _sourceId, StringComparison.OrdinalIgnoreCase)) continue;
                    if (_virtualDelayActive && string.Equals(tid, _virtualBusId, StringComparison.OrdinalIgnoreCase)) continue;
                    _desiredTargets.Add(targets[i]);
                }
            }
            if (_isRunning)
            {
                SyncWorkers();
            }
        }

        public void UpdateExclusiveMode(bool exclusiveMode)
        {
            bool changed;
            lock (_lock)
            {
                changed = (_exclusiveMode != exclusiveMode);
                _exclusiveMode = exclusiveMode;
            }
            if (changed && _isRunning)
            {
                Logger.Write("Exclusive mode toggled -> " + exclusiveMode + "; restarting target workers.");
                List<TargetWorker> oldWorkers = new List<TargetWorker>();
                lock (_lock)
                {
                    foreach (TargetWorker w in _workers.Values)
                    {
                        w.RequestStop();
                        oldWorkers.Add(w);
                    }
                    _workers.Clear();
                }
                for (int i = 0; i < oldWorkers.Count; i++)
                {
                    oldWorkers[i].Join(600);
                }
                SyncWorkers();
            }
        }

        public void SetTargetDelay(string deviceId, int delayMs)
        {
            if (delayMs < 0) delayMs = 0;
            if (delayMs > TargetWorker.MAX_DELAY_MS) delayMs = TargetWorker.MAX_DELAY_MS;
            TargetWorker w = null;
            lock (_lock)
            {
                _targetDelays[deviceId] = delayMs;
                _workers.TryGetValue(deviceId, out w);
            }
            if (w != null)
            {
                w.SetDelayMs(delayMs);
            }
        }

        public void ResetAllDelays()
        {
            List<TargetWorker> active = new List<TargetWorker>();
            lock (_lock)
            {
                _targetDelays.Clear();
                foreach (TargetWorker w in _workers.Values)
                {
                    active.Add(w);
                }
            }
            for (int i = 0; i < active.Count; i++)
            {
                active[i].SetDelayMs(0);
            }
            Logger.Write("All target delays reset to 0ms.");
        }

        private void SyncWorkers()
        {
            List<TargetWorker> toStop = new List<TargetWorker>();
            lock (_lock)
            {
                HashSet<string> keep = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                for (int i = 0; i < _desiredTargets.Count; i++)
                {
                    keep.Add(_desiredTargets[i].Id);
                }

                List<string> removeKeys = new List<string>();
                foreach (KeyValuePair<string, TargetWorker> kv in _workers)
                {
                    if (!keep.Contains(kv.Key))
                    {
                        kv.Value.RequestStop();
                        toStop.Add(kv.Value);
                        removeKeys.Add(kv.Key);
                    }
                }
                for (int i = 0; i < removeKeys.Count; i++)
                {
                    _workers.Remove(removeKeys[i]);
                }

                for (int i = 0; i < _desiredTargets.Count; i++)
                {
                    AudioDeviceInfo t = _desiredTargets[i];
                    if (!_workers.ContainsKey(t.Id))
                    {
                        int initDelay = 0;
                        _targetDelays.TryGetValue(t.Id, out initDelay);
                        TargetWorker w = new TargetWorker(t.Id, t.Name, _exclusiveMode, initDelay);
                        _workers[t.Id] = w;
                        w.Start();
                    }
                }
            }

            if (toStop.Count > 0)
            {
                Thread cleanup = new Thread(delegate()
                {
                    for (int i = 0; i < toStop.Count; i++)
                    {
                        toStop[i].Join(800);
                    }
                });
                cleanup.IsBackground = true;
                cleanup.Start();
            }
        }

        private bool IsStopped()
        {
            return Interlocked.CompareExchange(ref _stopFlag, 0, 0) != 0;
        }

        private void CaptureLoop()
        {
            uint taskIdx = 0;
            IntPtr avrt = NativeMethods.AvSetMmThreadCharacteristics("Pro Audio", ref taskIdx);
            try { Thread.CurrentThread.Priority = ThreadPriority.Highest; } catch { }

            try
            {
                while (!IsStopped())
                {
                    try
                    {
                        RunCaptureSession();
                    }
                    catch (Exception ex)
                    {
                        if (!IsStopped())
                        {
                            Logger.Write("Capture session error: " + ex.Message);
                        }
                    }

                    if (IsStopped()) break;
                    for (int i = 0; i < 20 && !IsStopped(); i++)
                    {
                        Thread.Sleep(100);
                    }
                }
            }
            finally
            {
                if (avrt != IntPtr.Zero) { try { NativeMethods.AvRevertMmThreadCharacteristics(avrt); } catch { } }
            }
        }

        private void RunCaptureSession()
        {
            IMMDeviceEnumerator enumerator = null;
            IMMDevice srcDev = null;
            IAudioClient srcClient = null;
            IAudioCaptureClient capClient = null;
            AutoResetEvent capEvent = null;
            IntPtr pBusFmt = IntPtr.Zero;

            try
            {
                enumerator = (IMMDeviceEnumerator)(new MMDeviceEnumeratorComObject());
                srcDev = AudioHelper.GetDeviceById(enumerator, _captureSourceId);
                if (srcDev == null)
                {
                    Logger.Write("Capture source device unavailable: " + _captureSourceName);
                    return;
                }

                string natFmt = AudioHelper.GetMixFormatSummary(srcDev);
                _sourceFormatSummary = natFmt;
                Logger.Write(string.Format("Source Loopback attached: {0} ({1} - Native untouched)", _captureSourceName, natFmt));

                pBusFmt = AudioHelper.AllocBusFloat32Format();
                uint baseFlags = AudioConstants.AUDCLNT_STREAMFLAGS_LOOPBACK
                               | AudioConstants.AUDCLNT_STREAMFLAGS_AUTOCONVERTPCM
                               | AudioConstants.AUDCLNT_STREAMFLAGS_SRC_DEFAULT_QUALITY;

                bool eventDriven = false;
                srcClient = AudioHelper.ActivateAudioClient(srcDev);
                int hr = srcClient.Initialize(
                    AudioConstants.AUDCLNT_SHAREMODE_SHARED,
                    baseFlags | AudioConstants.AUDCLNT_STREAMFLAGS_EVENTCALLBACK,
                    200000L, 0L, pBusFmt, IntPtr.Zero);

                if (hr >= 0)
                {
                    eventDriven = true;
                }
                else
                {
                    Logger.Write(string.Format("Source EVENTCALLBACK failed (hr=0x{0:X8}); using 1ms polling.", hr));
                    AudioHelper.SafeRelease(srcClient);
                    srcClient = AudioHelper.ActivateAudioClient(srcDev);
                    hr = srcClient.Initialize(
                        AudioConstants.AUDCLNT_SHAREMODE_SHARED,
                        baseFlags,
                        200000L, 0L, pBusFmt, IntPtr.Zero);
                    if (hr < 0) throw new COMException("Source Loopback Initialize failed", hr);
                }

                if (eventDriven)
                {
                    capEvent = new AutoResetEvent(false);
                    int hrE = srcClient.SetEventHandle(capEvent.SafeWaitHandle.DangerousGetHandle());
                    if (hrE < 0) throw new COMException("Source SetEventHandle failed", hrE);
                }

                object capObj;
                Guid iidCap = AudioConstants.IID_IAudioCaptureClient;
                int hrC = srcClient.GetService(ref iidCap, out capObj);
                if (hrC < 0 || capObj == null) throw new COMException("GetService(IAudioCaptureClient) failed", hrC);
                capClient = (IAudioCaptureClient)capObj;

                int hrS = srcClient.Start();
                if (hrS < 0) throw new COMException("Source Start failed", hrS);

                float[] floatBuf = new float[8192];
                List<TargetWorker> snapshot = new List<TargetWorker>();

                while (!IsStopped())
                {
                    uint pktFrames = 0;
                    hr = capClient.GetNextPacketSize(out pktFrames);
                    if (hr < 0) throw new COMException("Capture GetNextPacketSize failed", hr);

                    if (pktFrames == 0)
                    {
                        if (eventDriven && capEvent != null) capEvent.WaitOne(10);
                        else Thread.Sleep(1);
                        continue;
                    }

                    while (pktFrames > 0 && !IsStopped())
                    {
                        IntPtr pData;
                        uint numFrames, flags;
                        ulong devPos, qpcPos;
                        hr = capClient.GetBuffer(out pData, out numFrames, out flags, out devPos, out qpcPos);
                        if (hr < 0) throw new COMException("Capture GetBuffer failed", hr);

                        try
                        {
                            int floatCount = (int)numFrames * AudioConstants.BUS_CHANNELS;
                            if (floatCount > 0)
                            {
                                if (floatBuf.Length < floatCount) floatBuf = new float[floatCount];
                                if ((flags & AudioConstants.AUDCLNT_BUFFERFLAGS_SILENT) != 0)
                                {
                                    Array.Clear(floatBuf, 0, floatCount);
                                }
                                else
                                {
                                    Marshal.Copy(pData, floatBuf, 0, floatCount);
                                }

                                snapshot.Clear();
                                lock (_lock)
                                {
                                    foreach (TargetWorker w in _workers.Values)
                                    {
                                        snapshot.Add(w);
                                    }
                                }
                                for (int i = 0; i < snapshot.Count; i++)
                                {
                                    snapshot[i].PushFloatSamples(floatBuf, floatCount);
                                }
                            }
                        }
                        finally
                        {
                            int hrRel = capClient.ReleaseBuffer(numFrames);
                            if (hrRel < 0) throw new COMException("Capture ReleaseBuffer failed", hrRel);
                        }

                        hr = capClient.GetNextPacketSize(out pktFrames);
                        if (hr < 0) throw new COMException("Capture GetNextPacketSize failed", hr);
                    }
                }
            }
            finally
            {
                if (srcClient != null) { try { srcClient.Stop(); } catch { } }
                if (capEvent != null) { try { capEvent.Close(); } catch { } }
                if (pBusFmt != IntPtr.Zero) Marshal.FreeHGlobal(pBusFmt);
                AudioHelper.SafeRelease(capClient);
                AudioHelper.SafeRelease(srcClient);
                AudioHelper.SafeRelease(srcDev);
                AudioHelper.SafeRelease(enumerator);
            }
        }
    }

    #endregion

    #region Modern Dark-Mode UI & System Tray

    static class IconHelper
    {
        public static Icon CreateAppIcon(bool streaming)
        {
            Bitmap bmp = new Bitmap(32, 32);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                Color bg = streaming ? Color.FromArgb(22, 163, 74) : Color.FromArgb(59, 130, 246);
                using (SolidBrush b = new SolidBrush(bg))
                {
                    g.FillEllipse(b, 1, 1, 30, 30);
                }
                using (Pen p = new Pen(Color.White, 2.2f))
                {
                    p.StartCap = LineCap.Round;
                    p.EndCap = LineCap.Round;
                    // Speaker cone
                    Point[] speaker = new Point[] {
                        new Point(8, 13), new Point(12, 13), new Point(17, 9),
                        new Point(17, 23), new Point(12, 19), new Point(8, 19)
                    };
                    using (SolidBrush wb = new SolidBrush(Color.White))
                    {
                        g.FillPolygon(wb, speaker);
                    }
                    // Dual broadcast waves
                    g.DrawArc(p, 15, 11, 8, 10, -50, 100);
                    g.DrawArc(p, 17, 7, 11, 18, -50, 100);
                }
            }
            IntPtr hIcon = bmp.GetHicon();
            Icon cloned = (Icon)Icon.FromHandle(hIcon).Clone();
            NativeMethods.DestroyIcon(hIcon);
            bmp.Dispose();
            return cloned;
        }
    }

    static class DrawUtil
    {
        public static GraphicsPath RoundedRect(int x, int y, int w, int h, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int d = radius * 2;
            if (w < d) w = d;
            if (h < d) h = d;
            path.AddArc(x, y, d, d, 180, 90);
            path.AddArc(x + w - d, y, d, d, 270, 90);
            path.AddArc(x + w - d, y + h - d, d, d, 0, 90);
            path.AddArc(x, y + h - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static void ApplyRoundedRegion(Control c, int radius)
        {
            if (c.Width <= 0 || c.Height <= 0) return;
            using (GraphicsPath p = RoundedRect(0, 0, c.Width, c.Height, radius))
            {
                Region old = c.Region;
                c.Region = new Region(p);
                if (old != null) old.Dispose();
            }
        }
    }

    class WindowsTheme
    {
        public bool IsLight;
        public bool EnableTransparency;
        public Color Accent;
        public Color AccentTextOnFill;

        public Color SurfaceBg;
        public Color SubtleBg;
        public Color HoverBg;
        public Color Divider;
        public Color Border;
        public Color InputBg;
        public Color TextPrimary;
        public Color TextMuted;
        public Color SliderTrackBg;
        public Color SliderThumbOuter;
        public Color SliderThumbBorder;
        public Color ToggleOffBg;
        public Color ToggleOffBorder;
        public Color ToggleOffKnob;
        public Color MenuBg;
        public Color MenuHover;
        public Color DangerColor;
        public Color SuccessColor;

        public static WindowsTheme ReadCurrent()
        {
            WindowsTheme t = new WindowsTheme();
            t.IsLight = false;
            t.EnableTransparency = true;

            try
            {
                using (Microsoft.Win32.RegistryKey rk = Microsoft.Win32.Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Themes\\Personalize", false))
                {
                    if (rk != null)
                    {
                        object sysLight = rk.GetValue("SystemUsesLightTheme");
                        if (sysLight == null) sysLight = rk.GetValue("AppsUseLightTheme");
                        if (sysLight != null) t.IsLight = (Convert.ToInt32(sysLight) != 0);

                        object transp = rk.GetValue("EnableTransparency");
                        if (transp != null) t.EnableTransparency = (Convert.ToInt32(transp) != 0);
                    }
                }
            }
            catch { }

            Color accent = t.IsLight ? Color.FromArgb(0, 103, 192) : Color.FromArgb(96, 205, 255);
            bool gotAccent = false;
            try
            {
                using (Microsoft.Win32.RegistryKey rk = Microsoft.Win32.Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Accent", false))
                {
                    if (rk != null)
                    {
                        byte[] pal = rk.GetValue("AccentPalette") as byte[];
                        if (pal != null && pal.Length >= 20)
                        {
                            // AccentLight2 = index 4 (dark mode), AccentDark1 = index 16 (light mode)
                            int off = t.IsLight ? 16 : 4;
                            accent = Color.FromArgb(255, pal[off], pal[off + 1], pal[off + 2]);
                            gotAccent = true;
                        }
                    }
                }
            }
            catch { }

            if (!gotAccent)
            {
                try
                {
                    using (Microsoft.Win32.RegistryKey rk = Microsoft.Win32.Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Windows\\DWM", false))
                    {
                        if (rk != null)
                        {
                            object ac = rk.GetValue("AccentColor");
                            if (ac != null)
                            {
                                uint abgr = unchecked((uint)Convert.ToInt64(ac));
                                int r = (int)(abgr & 0xFFu);
                                int g = (int)((abgr >> 8) & 0xFFu);
                                int b = (int)((abgr >> 16) & 0xFFu);
                                accent = Color.FromArgb(255, r, g, b);
                            }
                        }
                    }
                }
                catch { }
            }

            t.Accent = accent;
            double lum = (0.299 * accent.R + 0.587 * accent.G + 0.114 * accent.B) / 255.0;
            t.AccentTextOnFill = (lum > 0.55) ? Color.FromArgb(20, 22, 26) : Color.White;

            if (t.IsLight)
            {
                t.SurfaceBg = Color.FromArgb(243, 243, 243);
                t.SubtleBg = Color.FromArgb(233, 233, 233);
                t.HoverBg = Color.FromArgb(226, 226, 226);
                t.Divider = Color.FromArgb(220, 220, 220);
                t.Border = Color.FromArgb(204, 204, 204);
                t.InputBg = Color.FromArgb(255, 255, 255);
                t.TextPrimary = Color.FromArgb(26, 26, 26);
                t.TextMuted = Color.FromArgb(95, 95, 95);
                t.SliderTrackBg = Color.FromArgb(158, 158, 158);
                t.SliderThumbOuter = Color.FromArgb(255, 255, 255);
                t.SliderThumbBorder = Color.FromArgb(196, 196, 196);
                t.ToggleOffBg = Color.FromArgb(234, 234, 234);
                t.ToggleOffBorder = Color.FromArgb(118, 118, 118);
                t.ToggleOffKnob = Color.FromArgb(92, 92, 92);
                t.MenuBg = Color.FromArgb(249, 249, 249);
                t.MenuHover = Color.FromArgb(234, 234, 234);
                t.DangerColor = Color.FromArgb(196, 43, 28);
                t.SuccessColor = Color.FromArgb(21, 128, 61);
            }
            else
            {
                t.SurfaceBg = Color.FromArgb(28, 28, 28);
                t.SubtleBg = Color.FromArgb(38, 38, 38);
                t.HoverBg = Color.FromArgb(47, 47, 47);
                t.Divider = Color.FromArgb(46, 46, 46);
                t.Border = Color.FromArgb(56, 56, 56);
                t.InputBg = Color.FromArgb(43, 43, 43);
                t.TextPrimary = Color.FromArgb(255, 255, 255);
                t.TextMuted = Color.FromArgb(160, 160, 160);
                t.SliderTrackBg = Color.FromArgb(102, 102, 102);
                t.SliderThumbOuter = Color.FromArgb(59, 59, 59);
                t.SliderThumbBorder = Color.FromArgb(85, 85, 85);
                t.ToggleOffBg = Color.FromArgb(36, 36, 36);
                t.ToggleOffBorder = Color.FromArgb(142, 142, 142);
                t.ToggleOffKnob = Color.FromArgb(204, 204, 204);
                t.MenuBg = Color.FromArgb(36, 36, 36);
                t.MenuHover = Color.FromArgb(52, 52, 52);
                t.DangerColor = Color.FromArgb(224, 82, 82);
                t.SuccessColor = Color.FromArgb(74, 222, 128);
            }
            return t;
        }

        public static void ApplyBackdrop(IntPtr hwnd, WindowsTheme t, Form form)
        {
            if (hwnd == IntPtr.Zero || t == null) return;
            try { NativeMethods.SetPreferredAppMode(t.IsLight ? 3 : 2); } catch { }
            try
            {
                int useDark = t.IsLight ? 0 : 1;
                NativeMethods.DwmSetWindowAttribute(hwnd, 20, ref useDark, 4);
                int cornerPref = 2; // DWMWCP_ROUND
                NativeMethods.DwmSetWindowAttribute(hwnd, 33, ref cornerPref, 4);
                int borderBgr = t.Border.R | (t.Border.G << 8) | (t.Border.B << 16);
                NativeMethods.DwmSetWindowAttribute(hwnd, 34, ref borderBgr, 4);
            }
            catch { }

            try
            {
                NativeMethods.AccentPolicy accent = new NativeMethods.AccentPolicy();
                if (t.EnableTransparency)
                {
                    accent.AccentState = 4; // ACCENT_ENABLE_ACRYLICBLURBEHIND
                    accent.AccentFlags = 2;
                    accent.GradientColor = t.IsLight ? 0xD4F3F3F3u : 0xCC1C1C1Cu;
                }
                else
                {
                    accent.AccentState = 0; // ACCENT_DISABLED
                    accent.AccentFlags = 0;
                    accent.GradientColor = 0u;
                }

                int size = Marshal.SizeOf(typeof(NativeMethods.AccentPolicy));
                IntPtr ptr = Marshal.AllocHGlobal(size);
                try
                {
                    Marshal.StructureToPtr(accent, ptr, false);
                    NativeMethods.WindowCompositionAttributeData data = new NativeMethods.WindowCompositionAttributeData();
                    data.Attribute = 19; // WCA_ACCENT_POLICY
                    data.SizeOfData = size;
                    data.Data = ptr;
                    NativeMethods.SetWindowCompositionAttribute(hwnd, ref data);
                }
                finally
                {
                    Marshal.FreeHGlobal(ptr);
                }
            }
            catch { }

            try
            {
                int backdrop = t.EnableTransparency ? 3 : 1; // 3 = Acrylic, 1 = None
                NativeMethods.DwmSetWindowAttribute(hwnd, 38, ref backdrop, 4);
            }
            catch { }

            try
            {
                form.Opacity = t.EnableTransparency ? 0.94 : 1.0;
            }
            catch { }
        }
    }

    enum VectorIconType
    {
        Speaker,
        Headphones,
        Monitor,
        Cable,
        Link,
        Refresh,
        Pin,
        Gear
    }

    class VectorIconButton : Control
    {
        private bool _hovering = false;
        private bool _pressed = false;
        private VectorIconType _iconType = VectorIconType.Speaker;
        private bool _isMuted = false;
        private bool _isActive = false;
        private int _level = 100;

        public VectorIconType IconType
        {
            get { return _iconType; }
            set { _iconType = value; Invalidate(); }
        }

        public bool IsMuted
        {
            get { return _isMuted; }
            set { if (_isMuted != value) { _isMuted = value; Invalidate(); } }
        }

        public bool IsActive
        {
            get { return _isActive; }
            set { if (_isActive != value) { _isActive = value; Invalidate(); } }
        }

        public int Level
        {
            get { return _level; }
            set { if (_level != value) { _level = value; Invalidate(); } }
        }

        public Color ActiveBgColor = Color.FromArgb(46, 56, 68);
        public Color ActiveGlyphColor = Color.FromArgb(177, 197, 210);
        public Color HoverBgColor = Color.FromArgb(47, 47, 47);
        public Color GlyphColor = Color.FromArgb(240, 240, 240);
        public Color MutedGlyphColor = Color.FromArgb(224, 82, 82);

        public VectorIconButton()
        {
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            this.Cursor = Cursors.Hand;
            this.Size = new Size(28, 26);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            _hovering = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _hovering = false;
            _pressed = false;
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left)
            {
                _pressed = true;
                Invalidate();
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            _pressed = false;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(this.BackColor);

            Color bg = Color.Transparent;
            if (_isActive)
            {
                bg = _hovering ? HoverBgColor : ActiveBgColor;
            }
            else if (_pressed || _hovering)
            {
                bg = HoverBgColor;
            }

            if (bg.A > 0)
            {
                using (GraphicsPath bp = DrawUtil.RoundedRect(0, 0, this.Width - 1, this.Height - 1, 5))
                using (SolidBrush br = new SolidBrush(bg))
                {
                    g.FillPath(br, bp);
                }
            }

            Color fg = this.Enabled
                ? (_isMuted ? MutedGlyphColor : (_isActive ? ActiveGlyphColor : GlyphColor))
                : Color.FromArgb(120, 120, 120);

            DrawGlyph(g, _iconType, this.Width / 2f, this.Height / 2f, fg, _isMuted, _level, _isActive);
        }

        private static void DrawGlyph(Graphics g, VectorIconType type, float cx, float cy, Color fg, bool muted, int level, bool active)
        {
            using (Pen pen = new Pen(fg, 1.5f))
            using (SolidBrush br = new SolidBrush(fg))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                pen.LineJoin = LineJoin.Round;

                if (type == VectorIconType.Speaker)
                {
                    PointF[] cone = new PointF[] {
                        new PointF(cx - 6.5f, cy - 2.3f),
                        new PointF(cx - 3.6f, cy - 2.3f),
                        new PointF(cx - 0.5f, cy - 5.2f),
                        new PointF(cx - 0.5f, cy + 5.2f),
                        new PointF(cx - 3.6f, cy + 2.3f),
                        new PointF(cx - 6.5f, cy + 2.3f)
                    };
                    g.FillPolygon(br, cone);

                    if (muted)
                    {
                        using (Pen xp = new Pen(fg, 1.65f))
                        {
                            xp.StartCap = LineCap.Round;
                            xp.EndCap = LineCap.Round;
                            g.DrawLine(xp, cx + 2.0f, cy - 2.8f, cx + 6.8f, cy + 2.8f);
                            g.DrawLine(xp, cx + 6.8f, cy - 2.8f, cx + 2.0f, cy + 2.8f);
                        }
                    }
                    else
                    {
                        if (level > 0) g.DrawArc(pen, cx - 1.2f, cy - 2.6f, 4.4f, 5.2f, -55, 110);
                        if (level > 33) g.DrawArc(pen, cx - 0.5f, cy - 4.7f, 6.2f, 9.4f, -55, 110);
                        if (level > 66) g.DrawArc(pen, cx + 0.5f, cy - 6.6f, 7.6f, 13.2f, -52, 104);
                    }
                }
                else if (type == VectorIconType.Headphones)
                {
                    g.DrawArc(pen, cx - 6f, cy - 6.2f, 12f, 11.5f, 180, 180);
                    using (GraphicsPath lCup = DrawUtil.RoundedRect((int)Math.Round(cx - 6.5f), (int)Math.Round(cy - 0.5f), 3, 6, 1))
                    using (GraphicsPath rCup = DrawUtil.RoundedRect((int)Math.Round(cx + 3.5f), (int)Math.Round(cy - 0.5f), 3, 6, 1))
                    {
                        g.FillPath(br, lCup);
                        g.FillPath(br, rCup);
                    }
                    if (muted)
                    {
                        using (Pen sp = new Pen(fg, 1.7f))
                        {
                            sp.StartCap = LineCap.Round;
                            sp.EndCap = LineCap.Round;
                            g.DrawLine(sp, cx - 7f, cy + 6.5f, cx + 7f, cy - 6.5f);
                        }
                    }
                }
                else if (type == VectorIconType.Monitor)
                {
                    using (GraphicsPath scr = DrawUtil.RoundedRect((int)Math.Round(cx - 7f), (int)Math.Round(cy - 5.5f), 14, 9, 2))
                    {
                        g.DrawPath(pen, scr);
                    }
                    g.DrawLine(pen, cx, cy + 4f, cx, cy + 6f);
                    g.DrawLine(pen, cx - 3.5f, cy + 6f, cx + 3.5f, cy + 6f);
                    if (muted)
                    {
                        g.DrawLine(pen, cx - 7f, cy + 6.5f, cx + 7f, cy - 6.5f);
                    }
                }
                else if (type == VectorIconType.Cable)
                {
                    g.DrawLine(pen, cx - 5.5f, cy + 1f, cx - 3.5f, cy - 3.5f);
                    g.DrawLine(pen, cx - 3.5f, cy - 3.5f, cx - 1f, cy + 4f);
                    g.DrawLine(pen, cx - 1f, cy + 4f, cx + 1.5f, cy - 5f);
                    g.DrawLine(pen, cx + 1.5f, cy - 5f, cx + 3.8f, cy + 3f);
                    g.DrawLine(pen, cx + 3.8f, cy + 3f, cx + 5.8f, cy - 1f);
                    if (muted)
                    {
                        g.DrawLine(pen, cx - 6.5f, cy + 6.5f, cx + 6.5f, cy - 6.5f);
                    }
                }
                else if (type == VectorIconType.Link)
                {
                    Matrix old = g.Transform;
                    g.TranslateTransform(cx, cy);
                    g.RotateTransform(-45f);
                    using (GraphicsPath a = DrawUtil.RoundedRect(-7, -3, 8, 6, 2))
                    using (GraphicsPath b = DrawUtil.RoundedRect(-1, -3, 8, 6, 2))
                    {
                        g.DrawPath(pen, a);
                        g.DrawPath(pen, b);
                    }
                    g.Transform = old;
                }
                else if (type == VectorIconType.Refresh)
                {
                    g.DrawArc(pen, cx - 5.0f, cy - 5.0f, 10.0f, 10.0f, -65, 290);
                    PointF[] arr = new PointF[] {
                        new PointF(cx + 1.9f, cy - 6.3f),
                        new PointF(cx + 5.4f, cy - 3.3f),
                        new PointF(cx + 1.2f, cy - 2.3f)
                    };
                    g.FillPolygon(br, arr);
                }
                else if (type == VectorIconType.Pin)
                {
                    Matrix old = g.Transform;
                    g.TranslateTransform(cx, cy);
                    if (!active) g.RotateTransform(40f);
                    PointF[] head = new PointF[] {
                        new PointF(-3.6f, -5.0f),
                        new PointF(3.6f, -5.0f),
                        new PointF(2.3f, -1.0f),
                        new PointF(4.0f, 1.2f),
                        new PointF(-4.0f, 1.2f),
                        new PointF(-2.3f, -1.0f)
                    };
                    if (active) g.FillPolygon(br, head);
                    else g.DrawPolygon(pen, head);
                    g.DrawLine(pen, 0f, 1.2f, 0f, 5.9f);
                    g.Transform = old;
                }
                else if (type == VectorIconType.Gear)
                {
                    using (Pen gp = new Pen(fg, 1.6f))
                    {
                        gp.StartCap = LineCap.Round;
                        gp.EndCap = LineCap.Round;
                        for (int i = 0; i < 8; i++)
                        {
                            double ang = (i * Math.PI) / 4.0;
                            float x1 = cx + (float)(Math.Cos(ang) * 4.5);
                            float y1 = cy + (float)(Math.Sin(ang) * 4.5);
                            float x2 = cx + (float)(Math.Cos(ang) * 6.8);
                            float y2 = cy + (float)(Math.Sin(ang) * 6.8);
                            g.DrawLine(gp, x1, y1, x2, y2);
                        }
                        g.DrawEllipse(gp, cx - 4.4f, cy - 4.4f, 8.8f, 8.8f);
                    }
                    using (Pen holePen = new Pen(fg, 1.1f))
                    {
                        g.DrawEllipse(holePen, cx - 1.9f, cy - 1.9f, 3.8f, 3.8f);
                    }
                }
            }
        }
    }

    class FluentToggleSwitch : Control
    {
        private bool _checked = false;
        private bool _hovering = false;

        public Color OnColor = Color.FromArgb(177, 197, 210);
        public Color OnKnobColor = Color.FromArgb(20, 22, 26);
        public Color OffBgColor = Color.FromArgb(36, 36, 36);
        public Color OffBorderColor = Color.FromArgb(142, 142, 142);
        public Color OffKnobColor = Color.FromArgb(204, 204, 204);

        public event EventHandler CheckedChanged;

        public bool Checked
        {
            get { return _checked; }
            set
            {
                if (_checked != value)
                {
                    _checked = value;
                    Invalidate();
                    if (CheckedChanged != null) CheckedChanged(this, EventArgs.Empty);
                }
            }
        }

        public FluentToggleSwitch()
        {
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            this.Cursor = Cursors.Hand;
            this.Size = new Size(32, 16);
        }

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            if (this.Enabled) Checked = !_checked;
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            _hovering = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _hovering = false;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(this.BackColor);

            int w = this.Width - 1;
            int h = this.Height - 1;
            int r = h / 2;

            using (GraphicsPath track = DrawUtil.RoundedRect(0, 0, w, h, r))
            {
                if (!this.Enabled)
                {
                    using (SolidBrush br = new SolidBrush(OffBgColor)) g.FillPath(br, track);
                    using (Pen pen = new Pen(OffBorderColor, 1f)) g.DrawPath(pen, track);
                    using (SolidBrush kb = new SolidBrush(Color.FromArgb(128, 128, 128)))
                    {
                        int kx = _checked ? (w - 11) : 3;
                        g.FillEllipse(kb, kx, 3, 9, 9);
                    }
                }
                else if (_checked)
                {
                    Color fill = _hovering ? ControlPaint.Light(OnColor, 0.1f) : OnColor;
                    using (SolidBrush br = new SolidBrush(fill)) g.FillPath(br, track);
                    int kd = _hovering ? 11 : 10;
                    int kx = w - kd - 3;
                    int ky = (this.Height - kd) / 2;
                    using (SolidBrush kb = new SolidBrush(OnKnobColor)) g.FillEllipse(kb, kx, ky, kd, kd);
                }
                else
                {
                    Color fill = _hovering ? ControlPaint.Light(OffBgColor, 0.08f) : OffBgColor;
                    using (SolidBrush br = new SolidBrush(fill)) g.FillPath(br, track);
                    using (Pen pen = new Pen(OffBorderColor, 1.1f)) g.DrawPath(pen, track);
                    int kd = _hovering ? 10 : 9;
                    int kx = 3;
                    int ky = (this.Height - kd) / 2;
                    using (SolidBrush kb = new SolidBrush(OffKnobColor)) g.FillEllipse(kb, kx, ky, kd, kd);
                }
            }
        }
    }

    class DarkSlider : Control
    {
        private int _minimum = 0;
        private int _maximum = 2500;
        private int _value = 0;
        private bool _dragging = false;
        private bool _hovering = false;

        public Color AccentColor = Color.FromArgb(177, 197, 210);
        public Color TrackBgColor = Color.FromArgb(102, 102, 102);
        public Color ThumbOuterColor = Color.FromArgb(59, 59, 59);
        public Color ThumbBorderColor = Color.FromArgb(85, 85, 85);
        public int WheelStep = 2;
        public bool IsDragging { get { return _dragging; } }

        public event EventHandler ValueChanged;

        public int Minimum
        {
            get { return _minimum; }
            set { _minimum = value; if (_value < _minimum) Value = _minimum; Invalidate(); }
        }

        public int Maximum
        {
            get { return _maximum; }
            set { _maximum = value; if (_value > _maximum) Value = _maximum; Invalidate(); }
        }

        public int Value
        {
            get { return _value; }
            set
            {
                int clamped = value;
                if (clamped < _minimum) clamped = _minimum;
                if (clamped > _maximum) clamped = _maximum;
                if (_value != clamped)
                {
                    _value = clamped;
                    Invalidate();
                    if (ValueChanged != null) ValueChanged(this, EventArgs.Empty);
                }
            }
        }

        public DarkSlider()
        {
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            this.Cursor = Cursors.Hand;
            this.Size = new Size(200, 22);
        }

        private void SetValueFromX(int x)
        {
            int pad = 9;
            int trackW = this.Width - pad * 2;
            if (trackW <= 0) return;
            double ratio = (double)(x - pad) / (double)trackW;
            if (ratio < 0.0) ratio = 0.0;
            if (ratio > 1.0) ratio = 1.0;
            int newVal = _minimum + (int)Math.Round(ratio * (_maximum - _minimum));
            Value = newVal;
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left && this.Enabled)
            {
                _dragging = true;
                this.Capture = true;
                SetValueFromX(e.X);
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (_dragging) SetValueFromX(e.X);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (_dragging)
            {
                _dragging = false;
                this.Capture = false;
                Invalidate();
            }
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            _hovering = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _hovering = false;
            Invalidate();
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            if (!this.Enabled) return;
            int delta = e.Delta > 0 ? WheelStep : -WheelStep;
            Value = _value + delta;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(this.BackColor);

            int pad = 9;
            int trackH = 4;
            int cy = this.Height / 2;
            int trackY = cy - (trackH / 2);
            int trackW = Math.Max(4, this.Width - pad * 2);

            using (GraphicsPath bgPath = DrawUtil.RoundedRect(pad, trackY, trackW, trackH, 2))
            using (SolidBrush bgBrush = new SolidBrush(TrackBgColor))
            {
                g.FillPath(bgBrush, bgPath);
            }

            Color activeAccent = this.Enabled ? AccentColor : TrackBgColor;
            double ratio = (_maximum > _minimum) ? ((double)(_value - _minimum) / (double)(_maximum - _minimum)) : 0.0;
            int thumbX = pad + (int)Math.Round(ratio * trackW);
            int fillW = thumbX - pad;
            if (fillW > 2)
            {
                using (GraphicsPath fillPath = DrawUtil.RoundedRect(pad, trackY, fillW, trackH, 2))
                using (SolidBrush fillBrush = new SolidBrush(activeAccent))
                {
                    g.FillPath(fillBrush, fillPath);
                }
            }

            int outerR = 8;
            using (SolidBrush ob = new SolidBrush(ThumbOuterColor))
            {
                g.FillEllipse(ob, thumbX - outerR, cy - outerR, outerR * 2, outerR * 2);
            }
            using (Pen op = new Pen(ThumbBorderColor, 1f))
            {
                g.DrawEllipse(op, thumbX - outerR, cy - outerR, outerR * 2, outerR * 2);
            }

            int innerR = _dragging ? 3 : (_hovering ? 5 : 4);
            using (SolidBrush ib = new SolidBrush(activeAccent))
            {
                g.FillEllipse(ib, thumbX - innerR, cy - innerR, innerR * 2, innerR * 2);
            }
        }
    }

    class ThemedMenuColorTable : ProfessionalColorTable
    {
        private readonly WindowsTheme _theme;
        public ThemedMenuColorTable(WindowsTheme theme) { _theme = theme; }
        public override Color ToolStripDropDownBackground { get { return _theme.MenuBg; } }
        public override Color MenuBorder { get { return _theme.Border; } }
        public override Color MenuItemBorder { get { return Color.Transparent; } }
        public override Color MenuItemSelected { get { return _theme.MenuHover; } }
        public override Color MenuItemSelectedGradientBegin { get { return _theme.MenuHover; } }
        public override Color MenuItemSelectedGradientEnd { get { return _theme.MenuHover; } }
        public override Color SeparatorDark { get { return _theme.Divider; } }
        public override Color SeparatorLight { get { return Color.Transparent; } }
        public override Color ImageMarginGradientBegin { get { return _theme.MenuBg; } }
        public override Color ImageMarginGradientMiddle { get { return _theme.MenuBg; } }
        public override Color ImageMarginGradientEnd { get { return _theme.MenuBg; } }
        public override Color CheckBackground { get { return _theme.MenuBg; } }
        public override Color CheckSelectedBackground { get { return _theme.MenuHover; } }
        public override Color CheckPressedBackground { get { return _theme.MenuHover; } }
    }

    class ThemedMenuRenderer : ToolStripProfessionalRenderer
    {
        private readonly WindowsTheme _theme;
        public ThemedMenuRenderer(WindowsTheme theme) : base(new ThemedMenuColorTable(theme))
        {
            _theme = theme;
            this.RoundedEdges = false;
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            e.TextColor = e.Item.Enabled ? _theme.TextPrimary : _theme.TextMuted;
            base.OnRenderItemText(e);
        }

        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            if (e.Item.Selected && e.Item.Enabled)
            {
                Rectangle r = new Rectangle(4, 1, e.Item.Width - 8, e.Item.Height - 2);
                using (GraphicsPath p = DrawUtil.RoundedRect(r.X, r.Y, r.Width, r.Height, 4))
                using (SolidBrush br = new SolidBrush(_theme.MenuHover))
                {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    e.Graphics.FillPath(br, p);
                }
            }
        }

        protected override void OnRenderItemCheck(ToolStripItemImageRenderEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = new Rectangle(e.ImageRectangle.X + 2, e.ImageRectangle.Y + 2, 14, 14);
            using (GraphicsPath p = DrawUtil.RoundedRect(r.X, r.Y, r.Width, r.Height, 3))
            using (SolidBrush br = new SolidBrush(_theme.Accent))
            {
                e.Graphics.FillPath(br, p);
            }
            using (Pen pen = new Pen(_theme.AccentTextOnFill, 1.8f))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                e.Graphics.DrawLine(pen, r.X + 3, r.Y + 7, r.X + 6, r.Y + 10);
                e.Graphics.DrawLine(pen, r.X + 6, r.Y + 10, r.X + 11, r.Y + 4);
            }
        }

        protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
        {
            int y = e.Item.Height / 2;
            using (Pen pen = new Pen(_theme.Divider, 1f))
            {
                e.Graphics.DrawLine(pen, 10, y, e.Item.Width - 10, y);
            }
        }
    }

    class TargetRowControls
    {
        public AudioDeviceInfo Device;
        public Panel RowPanel;
        public FluentToggleSwitch Check;
        public Label NameLabel;
        public VectorIconButton MuteBtn;
        public DarkSlider VolSlider;
        public Label VolLabel;
        public Label StatusLabel;
        public Label DelayLbl;
        public DarkSlider DelaySlider;
        public NumericUpDown DelayNum;
        public Label MsLbl;
        public bool SyncingDelay;
        public bool SyncingVol;
        public bool IsExclusiveActive;
    }

    class MainForm : Form
    {
        private WindowsTheme _theme;

        private readonly AudioMirrorEngine _engine;
        private readonly string _settingsPath;
        private readonly AppSettings _settings;
        private readonly EventWaitHandle _showEvent;
        private readonly string _logPath;

        private NotifyIcon _trayIcon;
        private ContextMenuStrip _trayMenu;
        private ToolStripMenuItem _trayOpenItem;
        private ToolStripMenuItem _trayToggleItem;
        private ToolStripMenuItem _trayLinkItem;
        private ToolStripMenuItem _trayStartupItem;
        private Icon _iconIdle;
        private Icon _iconStreaming;

        private Panel _headerPanel;
        private Panel _statusDot;
        private Label _titleLabel;
        private VectorIconButton _linkBtn;
        private VectorIconButton _refreshBtn;
        private VectorIconButton _pinBtn;

        private Panel _div1;
        private Panel _sourcePanel;
        private ComboBox _sourceCombo;
        private Label _sourceFormatLabel;
        private VectorIconButton _mainMuteBtn;
        private DarkSlider _mainVolSlider;
        private Label _mainVolPctLabel;
        private bool _syncingMainVol = false;
        private bool _mainMuted = false;

        private Panel _div2;
        private Panel _outputsHeaderPanel;
        private Label _outputsTitle;
        private Button _allBtn;
        private Button _noneBtn;
        private Panel _targetsListPanel;

        private Panel _div3;
        private Panel _drawerBody;
        private Label _mainDelayLbl;
        private Label _mainMsLbl;
        private Label _mainDelayStatusBadge;
        private DarkSlider _mainDelaySlider;
        private NumericUpDown _mainDelayNum;
        private bool _syncingMainDelay = false;
        private System.Windows.Forms.Timer _mainDelayModeTimer;
        private Button _syncTestBtn;
        private int _syncTestRunning = 0;
        private Button _resetDelaysBtn;
        private Button _logBtn;
        private CheckBox _exclusiveCheck;

        private Panel _div4;
        private Panel _footerPanel;
        private Button _startStopBtn;
        private VectorIconButton _gearBtn;

        private System.Windows.Forms.Timer _uiTimer;
        private System.Windows.Forms.Timer _volWatchTimer;
        private System.Windows.Forms.Timer _themeDebounceTimer;
        private int _targetPollSubCounter = 0;
        private int _suppressTargetPollTick = 0;
        private int _suppressBusPollTick = 0;
        private ToolTip _toolTip;

        private List<AudioDeviceInfo> _allDevices = new List<AudioDeviceInfo>();
        private AudioDeviceInfo _virtualBus = null;
        private List<TargetRowControls> _targetRows = new List<TargetRowControls>();
        private bool _suppressEvents = false;
        private bool _allowExit = false;
        private bool _lastTrayStreaming = false;
        private Thread _wakeThread;
        private int _closingFlag = 0;

        private bool _linkVolumes = true;
        private int _lastMainVol = -1;
        private bool _lastMainMuted = false;
        private int _lastBusVol = -1;
        private bool _lastBusMuted = false;
        private Dictionary<string, int> _volOffsets = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        private bool _advancedExpanded = false;
        private bool _isPinned = false;
        private bool _isPreviewMode = false;
        private bool _startHidden = false;
        private bool _inModalDialog = false;
        private bool _hasHiddenOnce = false;
        private int _lastHideTick = 0;

        private const int FLYOUT_WIDTH = 396;
        private const int PAD_X = 14;
        private const int CONTENT_W = FLYOUT_WIDTH - PAD_X * 2; // 368

        public MainForm(string baseDir, EventWaitHandle showEvent, string logPath, bool startHidden, bool initialExpanded, bool isPreviewMode)
        {
            _theme = WindowsTheme.ReadCurrent();
            _engine = new AudioMirrorEngine();
            _settingsPath = AppSettings.GetPath(baseDir);
            _settings = AppSettings.Load(_settingsPath);
            _showEvent = showEvent;
            _logPath = logPath;
            _startHidden = startHidden;
            _advancedExpanded = initialExpanded;
            _isPreviewMode = isPreviewMode;
            _linkVolumes = _settings.Exists ? _settings.LinkVolumes : true;

            _iconIdle = IconHelper.CreateAppIcon(false);
            _iconStreaming = IconHelper.CreateAppIcon(true);

            AppDomain.CurrentDomain.ProcessExit += OnProcessExitSafety;
            Microsoft.Win32.SystemEvents.SessionEnding += OnSessionEndingSafety;
            Microsoft.Win32.SystemEvents.UserPreferenceChanged += OnUserPreferenceChanged;

            _mainDelayModeTimer = new System.Windows.Forms.Timer();
            _mainDelayModeTimer.Interval = 250;
            _mainDelayModeTimer.Tick += OnMainDelayModeTimerTick;

            _themeDebounceTimer = new System.Windows.Forms.Timer();
            _themeDebounceTimer.Interval = 120;
            _themeDebounceTimer.Tick += delegate(object s, EventArgs e)
            {
                _themeDebounceTimer.Stop();
                ApplyTheme(WindowsTheme.ReadCurrent());
            };

            InitializeUI();
            InitializeTray();
            ApplyTheme(_theme);
            StartWakeListener();

            LoadDevices(true);

            if (GetCheckedTargets().Count > 0 || _settings.MainDelayMs > 0)
            {
                StartStreaming();
            }

            _uiTimer = new System.Windows.Forms.Timer();
            _uiTimer.Interval = 500;
            _uiTimer.Tick += OnUiTick;
            _uiTimer.Start();

            _volWatchTimer = new System.Windows.Forms.Timer();
            _volWatchTimer.Interval = 80;
            _volWatchTimer.Tick += OnVolWatchTick;
            _volWatchTimer.Start();

            LayoutFlyoutHeightAndDock(true);
            UpdateStatusUI();

            this.Shown += delegate(object s, EventArgs e)
            {
                WindowsTheme.ApplyBackdrop(this.Handle, _theme, this);
                Logger.Write(string.Format("MainForm Shown: Handle=0x{0:X}, Light={1}, Transparency={2}, Accent=#{3:X2}{4:X2}{5:X2}, Bounds={6}",
                    this.Handle.ToInt64(), _theme.IsLight, _theme.EnableTransparency, _theme.Accent.R, _theme.Accent.G, _theme.Accent.B, this.Bounds));
                if (_startHidden && !_isPreviewMode)
                {
                    HideFlyout();
                }
            };
        }

        private void OnUserPreferenceChanged(object sender, Microsoft.Win32.UserPreferenceChangedEventArgs e)
        {
            if (Interlocked.CompareExchange(ref _closingFlag, 0, 0) != 0) return;
            try
            {
                if (!this.IsDisposed && this.IsHandleCreated)
                {
                    this.BeginInvoke(new MethodInvoker(delegate()
                    {
                        _themeDebounceTimer.Stop();
                        _themeDebounceTimer.Start();
                    }));
                }
            }
            catch { }
        }

        protected override void WndProc(ref Message m)
        {
            const int WM_SETTINGCHANGE = 0x001A;
            const int WM_DWMCOLORIZATIONCOLORCHANGED = 0x0320;
            if (m.Msg == WM_SETTINGCHANGE || m.Msg == WM_DWMCOLORIZATIONCOLORCHANGED)
            {
                if (_themeDebounceTimer != null && Interlocked.CompareExchange(ref _closingFlag, 0, 0) == 0)
                {
                    _themeDebounceTimer.Stop();
                    _themeDebounceTimer.Start();
                }
            }
            base.WndProc(ref m);
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x00000080; // WS_EX_TOOLWINDOW
                cp.ClassStyle |= 0x00020000; // CS_DROPSHADOW
                return cp;
            }
        }

        protected override void SetVisibleCore(bool value)
        {
            if (_startHidden && !_isPreviewMode && !this.IsHandleCreated && value)
            {
                CreateHandle();
                value = false;
            }
            base.SetVisibleCore(value);
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            WindowsTheme.ApplyBackdrop(this.Handle, _theme, this);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using (Pen pen = new Pen(_theme.Border, 1f))
            {
                e.Graphics.DrawRectangle(pen, 0, 0, this.Width - 1, this.Height - 1);
            }
        }

        protected override void OnDeactivate(EventArgs e)
        {
            base.OnDeactivate(e);
            if (!_isPinned && !_isPreviewMode && !_inModalDialog && (_sourceCombo == null || !_sourceCombo.DroppedDown))
            {
                HideFlyout();
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape && !_isPreviewMode)
            {
                HideFlyout();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void OnProcessExitSafety(object sender, EventArgs e)
        {
            try { _engine.RestoreDefaultEndpointIfNeeded(); } catch { }
        }

        private void OnSessionEndingSafety(object sender, Microsoft.Win32.SessionEndingEventArgs e)
        {
            try { _engine.Stop(); } catch { }
        }

        private Panel CreateDivider()
        {
            Panel p = new Panel();
            p.Height = 1;
            p.Width = FLYOUT_WIDTH - 2;
            p.BackColor = _theme.Divider;
            return p;
        }

        private void InitializeUI()
        {
            this.Text = "AudioMirror";
            this.Icon = _iconIdle;
            this.BackColor = _theme.SurfaceBg;
            this.ForeColor = _theme.TextPrimary;
            this.Font = new Font("Segoe UI", 9f, FontStyle.Regular);
            this.FormBorderStyle = FormBorderStyle.None;
            this.ShowInTaskbar = false;
            this.TopMost = true;
            this.StartPosition = FormStartPosition.Manual;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Size = new Size(FLYOUT_WIDTH, 400);
            this.DoubleBuffered = true;

            _toolTip = new ToolTip();
            _toolTip.OwnerDraw = true;
            _toolTip.Popup += delegate(object s, PopupEventArgs e)
            {
                string txt = _toolTip.GetToolTip(e.AssociatedControl);
                using (Font f = new Font("Segoe UI", 8.2f))
                {
                    Size sz = TextRenderer.MeasureText(txt, f);
                    e.ToolTipSize = new Size(sz.Width + 14, sz.Height + 10);
                }
            };
            _toolTip.Draw += delegate(object s, DrawToolTipEventArgs e)
            {
                using (SolidBrush br = new SolidBrush(_theme.MenuBg))
                using (Pen pen = new Pen(_theme.Border, 1f))
                {
                    e.Graphics.FillRectangle(br, e.Bounds);
                    e.Graphics.DrawRectangle(pen, 0, 0, e.Bounds.Width - 1, e.Bounds.Height - 1);
                }
                using (Font f = new Font("Segoe UI", 8.2f))
                {
                    TextRenderer.DrawText(e.Graphics, e.ToolTipText, f, e.Bounds, _theme.TextPrimary, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
                }
            };

            // 1. Header (40px)
            _headerPanel = new Panel();
            _headerPanel.Location = new Point(1, 1);
            _headerPanel.Size = new Size(FLYOUT_WIDTH - 2, 40);

            _statusDot = new Panel();
            _statusDot.Size = new Size(8, 8);
            _statusDot.Location = new Point(PAD_X - 1, 16);
            _statusDot.Paint += delegate(object s, PaintEventArgs e)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.Clear(_theme.SurfaceBg);
                Color dotCol = _engine.IsRunning ? _theme.SuccessColor : _theme.Accent;
                using (SolidBrush br = new SolidBrush(dotCol))
                {
                    e.Graphics.FillEllipse(br, 0, 0, 7, 7);
                }
            };
            _headerPanel.Controls.Add(_statusDot);

            _titleLabel = new Label();
            _titleLabel.Text = "AudioMirror";
            _titleLabel.Font = new Font("Segoe UI Semibold", 10f, FontStyle.Bold);
            _titleLabel.AutoSize = true;
            _titleLabel.Location = new Point(PAD_X + 12, 10);
            _headerPanel.Controls.Add(_titleLabel);

            _linkBtn = new VectorIconButton();
            _linkBtn.IconType = VectorIconType.Link;
            _linkBtn.IsActive = _linkVolumes;
            _linkBtn.Size = new Size(28, 26);
            _linkBtn.Location = new Point(FLYOUT_WIDTH - 2 - PAD_X - 92, 7);
            _linkBtn.Click += delegate(object s, EventArgs e) { ToggleLinkVolumes(); };
            _toolTip.SetToolTip(_linkBtn, "Link Volumes (keep relative balance)");
            _headerPanel.Controls.Add(_linkBtn);

            _refreshBtn = new VectorIconButton();
            _refreshBtn.IconType = VectorIconType.Refresh;
            _refreshBtn.Size = new Size(28, 26);
            _refreshBtn.Location = new Point(FLYOUT_WIDTH - 2 - PAD_X - 60, 7);
            _refreshBtn.Click += delegate(object s, EventArgs e) { LoadDevices(false); };
            _toolTip.SetToolTip(_refreshBtn, "Refresh devices");
            _headerPanel.Controls.Add(_refreshBtn);

            _pinBtn = new VectorIconButton();
            _pinBtn.IconType = VectorIconType.Pin;
            _pinBtn.IsActive = _isPinned;
            _pinBtn.Size = new Size(28, 26);
            _pinBtn.Location = new Point(FLYOUT_WIDTH - 2 - PAD_X - 28, 7);
            _pinBtn.Click += delegate(object s, EventArgs e)
            {
                _isPinned = !_isPinned;
                _pinBtn.IsActive = _isPinned;
                _toolTip.SetToolTip(_pinBtn, _isPinned ? "Unpin flyout" : "Pin flyout");
            };
            _toolTip.SetToolTip(_pinBtn, "Pin flyout");
            _headerPanel.Controls.Add(_pinBtn);
            this.Controls.Add(_headerPanel);

            _div1 = CreateDivider();
            this.Controls.Add(_div1);

            // 2. Main Speaker (flat on flyout surface, 82px)
            _sourcePanel = new Panel();
            _sourcePanel.Size = new Size(FLYOUT_WIDTH - 2, 82);

            _sourceCombo = new ComboBox();
            _sourceCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            _sourceCombo.FlatStyle = FlatStyle.Standard;
            _sourceCombo.DrawMode = DrawMode.OwnerDrawFixed;
            _sourceCombo.ItemHeight = 20;
            _sourceCombo.Font = new Font("Segoe UI", 8.8f);
            _sourceCombo.Location = new Point(PAD_X - 1, 10);
            _sourceCombo.Size = new Size(256, 26);
            _sourceCombo.DrawItem += OnSourceComboDrawItem;
            _sourceCombo.SelectedIndexChanged += OnSourceChanged;
            _sourceCombo.HandleCreated += delegate(object s, EventArgs e)
            {
                try { NativeMethods.SetWindowTheme(_sourceCombo.Handle, _theme.IsLight ? "CFD" : "DarkMode_CFD", null); } catch { }
            };
            _sourcePanel.Controls.Add(_sourceCombo);

            _sourceFormatLabel = new Label();
            _sourceFormatLabel.Text = "192 kHz • 32-bit";
            _sourceFormatLabel.Font = new Font("Segoe UI", 7.6f);
            _sourceFormatLabel.TextAlign = ContentAlignment.MiddleRight;
            _sourceFormatLabel.Location = new Point(PAD_X + 258, 13);
            _sourceFormatLabel.Size = new Size(CONTENT_W - 258, 18);
            _sourcePanel.Controls.Add(_sourceFormatLabel);

            _mainMuteBtn = new VectorIconButton();
            _mainMuteBtn.IconType = VectorIconType.Speaker;
            _mainMuteBtn.Size = new Size(30, 28);
            _mainMuteBtn.Location = new Point(PAD_X - 3, 44);
            _mainMuteBtn.Click += OnMainMuteClick;
            _toolTip.SetToolTip(_mainMuteBtn, "Mute main speaker");
            _sourcePanel.Controls.Add(_mainMuteBtn);

            _mainVolSlider = new DarkSlider();
            _mainVolSlider.WheelStep = 2;
            _mainVolSlider.Minimum = 0;
            _mainVolSlider.Maximum = 100;
            _mainVolSlider.Value = 50;
            _mainVolSlider.Location = new Point(PAD_X + 30, 47);
            _mainVolSlider.Size = new Size(CONTENT_W - 68, 22);
            _mainVolSlider.ValueChanged += OnMainVolSliderChanged;
            _sourcePanel.Controls.Add(_mainVolSlider);

            _mainVolPctLabel = new Label();
            _mainVolPctLabel.Text = "—";
            _mainVolPctLabel.Font = new Font("Segoe UI Semibold", 9.8f, FontStyle.Bold);
            _mainVolPctLabel.TextAlign = ContentAlignment.MiddleRight;
            _mainVolPctLabel.Location = new Point(PAD_X + CONTENT_W - 35, 45);
            _mainVolPctLabel.Size = new Size(34, 26);
            _sourcePanel.Controls.Add(_mainVolPctLabel);
            this.Controls.Add(_sourcePanel);

            _div2 = CreateDivider();
            this.Controls.Add(_div2);

            // 3. Stream Outputs Sub-header (26px)
            _outputsHeaderPanel = new Panel();
            _outputsHeaderPanel.Size = new Size(FLYOUT_WIDTH - 2, 28);

            _outputsTitle = new Label();
            _outputsTitle.Text = "Stream Outputs";
            _outputsTitle.Font = new Font("Segoe UI Semibold", 8.2f, FontStyle.Bold);
            _outputsTitle.AutoSize = true;
            _outputsTitle.Location = new Point(PAD_X - 1, 8);
            _outputsHeaderPanel.Controls.Add(_outputsTitle);

            _allBtn = CreateFlatButton("All", Color.Transparent, _theme.TextMuted, 34, 20);
            _allBtn.Font = new Font("Segoe UI", 8.0f);
            _allBtn.Location = new Point(FLYOUT_WIDTH - 2 - PAD_X - 88, 5);
            DrawUtil.ApplyRoundedRegion(_allBtn, 4);
            _allBtn.Click += delegate(object s, EventArgs e) { SelectAllTargets(true); };
            _outputsHeaderPanel.Controls.Add(_allBtn);

            _noneBtn = CreateFlatButton("None", Color.Transparent, _theme.TextMuted, 50, 20);
            _noneBtn.Font = new Font("Segoe UI", 8.0f);
            _noneBtn.Location = new Point(FLYOUT_WIDTH - 2 - PAD_X - 50, 5);
            DrawUtil.ApplyRoundedRegion(_noneBtn, 4);
            _noneBtn.Click += delegate(object s, EventArgs e) { SelectAllTargets(false); };
            _outputsHeaderPanel.Controls.Add(_noneBtn);
            this.Controls.Add(_outputsHeaderPanel);

            // 4. Target List Scroll Panel
            _targetsListPanel = new Panel();
            _targetsListPanel.AutoScroll = true;
            _targetsListPanel.Size = new Size(FLYOUT_WIDTH - 10, 180);
            _targetsListPanel.HandleCreated += delegate(object s, EventArgs e)
            {
                try { NativeMethods.SetWindowTheme(_targetsListPanel.Handle, _theme.IsLight ? "Explorer" : "DarkMode_Explorer", null); } catch { }
            };
            this.Controls.Add(_targetsListPanel);

            // 5. Collapsible Settings Panel (toggled by bottom-right Gear icon)
            _div3 = CreateDivider();
            this.Controls.Add(_div3);

            _drawerBody = new Panel();
            _drawerBody.Size = new Size(CONTENT_W, 102);
            _drawerBody.Visible = _advancedExpanded;
            _drawerBody.Paint += delegate(object s, PaintEventArgs e)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath gp = DrawUtil.RoundedRect(0, 0, _drawerBody.Width - 1, _drawerBody.Height - 1, 8))
                using (SolidBrush br = new SolidBrush(_theme.SubtleBg))
                {
                    e.Graphics.FillPath(br, gp);
                }
            };

            _mainDelayLbl = new Label();
            _mainDelayLbl.Text = "Main Delay";
            _mainDelayLbl.Font = new Font("Segoe UI", 8.0f);
            _mainDelayLbl.Location = new Point(12, 13);
            _mainDelayLbl.Size = new Size(64, 18);
            _drawerBody.Controls.Add(_mainDelayLbl);

            _mainDelaySlider = new DarkSlider();
            _mainDelaySlider.WheelStep = 10;
            _mainDelaySlider.Minimum = 0;
            _mainDelaySlider.Maximum = TargetWorker.MAX_DELAY_MS;
            _mainDelaySlider.Value = _settings.Exists ? _settings.MainDelayMs : 0;
            _mainDelaySlider.Location = new Point(76, 10);
            _mainDelaySlider.Size = new Size(202, 22);
            _mainDelaySlider.ValueChanged += OnMainDelaySliderChanged;
            _toolTip.SetToolTip(_mainDelaySlider, "Delay main speaker (0–2500 ms) to sync with Bluetooth.");
            _drawerBody.Controls.Add(_mainDelaySlider);

            _mainDelayNum = new NumericUpDown();
            _mainDelayNum.Minimum = 0;
            _mainDelayNum.Maximum = TargetWorker.MAX_DELAY_MS;
            _mainDelayNum.Increment = 10;
            _mainDelayNum.Value = _settings.Exists ? _settings.MainDelayMs : 0;
            _mainDelayNum.BorderStyle = BorderStyle.FixedSingle;
            _mainDelayNum.Font = new Font("Segoe UI", 8.0f);
            _mainDelayNum.TextAlign = HorizontalAlignment.Right;
            _mainDelayNum.Location = new Point(284, 10);
            _mainDelayNum.Size = new Size(54, 22);
            _mainDelayNum.ValueChanged += OnMainDelayNumChanged;
            _drawerBody.Controls.Add(_mainDelayNum);

            _mainMsLbl = new Label();
            _mainMsLbl.Text = "ms";
            _mainMsLbl.Font = new Font("Segoe UI", 7.8f);
            _mainMsLbl.Location = new Point(342, 13);
            _mainMsLbl.Size = new Size(22, 18);
            _drawerBody.Controls.Add(_mainMsLbl);

            _syncTestBtn = CreateFlatButton("Sync Test", _theme.HoverBg, _theme.TextPrimary, 74, 25);
            _syncTestBtn.Font = new Font("Segoe UI Semibold", 8.0f, FontStyle.Bold);
            _syncTestBtn.Location = new Point(12, 41);
            DrawUtil.ApplyRoundedRegion(_syncTestBtn, 5);
            _syncTestBtn.Click += delegate(object s, EventArgs e) { StartSyncTest(); };
            _toolTip.SetToolTip(_syncTestBtn, "Play 10 clicks (500ms apart) to sync by ear.");
            _drawerBody.Controls.Add(_syncTestBtn);

            _resetDelaysBtn = CreateFlatButton("Reset", _theme.HoverBg, _theme.TextPrimary, 54, 25);
            _resetDelaysBtn.Font = new Font("Segoe UI", 8.0f);
            _resetDelaysBtn.Location = new Point(92, 41);
            DrawUtil.ApplyRoundedRegion(_resetDelaysBtn, 5);
            _resetDelaysBtn.Click += delegate(object s, EventArgs e) { ResetAllDelays(); };
            _drawerBody.Controls.Add(_resetDelaysBtn);

            _logBtn = CreateFlatButton("Open Log", _theme.HoverBg, _theme.TextPrimary, 68, 25);
            _logBtn.Font = new Font("Segoe UI", 8.0f);
            _logBtn.Location = new Point(152, 41);
            DrawUtil.ApplyRoundedRegion(_logBtn, 5);
            _logBtn.Click += delegate(object s, EventArgs e) { OpenLogFile(); };
            _drawerBody.Controls.Add(_logBtn);

            _mainDelayStatusBadge = new Label();
            _mainDelayStatusBadge.Text = "Direct 0ms";
            _mainDelayStatusBadge.Font = new Font("Segoe UI", 7.6f);
            _mainDelayStatusBadge.TextAlign = ContentAlignment.MiddleRight;
            _mainDelayStatusBadge.Location = new Point(226, 41);
            _mainDelayStatusBadge.Size = new Size(130, 25);
            _drawerBody.Controls.Add(_mainDelayStatusBadge);

            _exclusiveCheck = new CheckBox();
            _exclusiveCheck.Text = "Low-Latency Exclusive Mode";
            _exclusiveCheck.Font = new Font("Segoe UI", 8.4f);
            _exclusiveCheck.AutoSize = true;
            _exclusiveCheck.Checked = _settings.Exists ? _settings.ExclusiveMode : true;
            _exclusiveCheck.Location = new Point(12, 74);
            _exclusiveCheck.CheckedChanged += OnExclusiveChanged;
            _drawerBody.Controls.Add(_exclusiveCheck);
            this.Controls.Add(_drawerBody);

            // 6. Bottom Action Bar (Windows 11 Quick Settings strip, 48px)
            _div4 = CreateDivider();
            this.Controls.Add(_div4);

            _footerPanel = new Panel();
            _footerPanel.Size = new Size(FLYOUT_WIDTH - 2, 48);

            _startStopBtn = CreateFlatButton("Start Streaming", _theme.Accent, _theme.AccentTextOnFill, CONTENT_W - 42, 32);
            _startStopBtn.Font = new Font("Segoe UI Semibold", 9.0f, FontStyle.Bold);
            _startStopBtn.Location = new Point(PAD_X - 1, 8);
            DrawUtil.ApplyRoundedRegion(_startStopBtn, 6);
            _startStopBtn.Click += OnStartStopClick;
            _footerPanel.Controls.Add(_startStopBtn);

            _gearBtn = new VectorIconButton();
            _gearBtn.IconType = VectorIconType.Gear;
            _gearBtn.IsActive = _advancedExpanded;
            _gearBtn.Size = new Size(34, 32);
            _gearBtn.Location = new Point(PAD_X - 1 + CONTENT_W - 34, 8);
            _gearBtn.Click += delegate(object s, EventArgs e) { ToggleAdvancedDrawer(); };
            _toolTip.SetToolTip(_gearBtn, "Sync Delay & Settings");
            _footerPanel.Controls.Add(_gearBtn);
            this.Controls.Add(_footerPanel);
        }

        private void ApplyTheme(WindowsTheme t)
        {
            _theme = t;
            this.SuspendLayout();

            this.BackColor = t.SurfaceBg;
            this.ForeColor = t.TextPrimary;

            _headerPanel.BackColor = t.SurfaceBg;
            _titleLabel.ForeColor = t.TextPrimary;
            _statusDot.BackColor = t.SurfaceBg;
            _statusDot.Invalidate();

            StyleIconBtn(_linkBtn, t.SurfaceBg);
            StyleIconBtn(_refreshBtn, t.SurfaceBg);
            StyleIconBtn(_pinBtn, t.SurfaceBg);

            _div1.BackColor = t.Divider;
            _div2.BackColor = t.Divider;
            _div3.BackColor = t.Divider;
            _div4.BackColor = t.Divider;

            _sourcePanel.BackColor = t.SurfaceBg;
            _sourceCombo.BackColor = t.InputBg;
            _sourceCombo.ForeColor = t.TextPrimary;
            _sourceFormatLabel.ForeColor = t.TextMuted;
            StyleIconBtn(_mainMuteBtn, t.SurfaceBg);
            StyleSlider(_mainVolSlider, t.SurfaceBg, t.Accent);
            _mainVolPctLabel.ForeColor = _mainMuted ? t.DangerColor : t.TextPrimary;

            _outputsHeaderPanel.BackColor = t.SurfaceBg;
            _outputsTitle.ForeColor = t.TextMuted;
            _allBtn.BackColor = t.SurfaceBg;
            _allBtn.ForeColor = t.TextMuted;
            _noneBtn.BackColor = t.SurfaceBg;
            _noneBtn.ForeColor = t.TextMuted;

            _targetsListPanel.BackColor = t.SurfaceBg;
            if (_targetsListPanel.IsHandleCreated)
            {
                try { NativeMethods.SetWindowTheme(_targetsListPanel.Handle, t.IsLight ? "Explorer" : "DarkMode_Explorer", null); } catch { }
            }
            if (_sourceCombo.IsHandleCreated)
            {
                try { NativeMethods.SetWindowTheme(_sourceCombo.Handle, t.IsLight ? "CFD" : "DarkMode_CFD", null); } catch { }
            }

            _drawerBody.BackColor = t.SurfaceBg;
            _drawerBody.Invalidate();
            _mainDelayLbl.BackColor = t.SubtleBg;
            _mainDelayLbl.ForeColor = t.TextMuted;
            _mainMsLbl.BackColor = t.SubtleBg;
            _mainMsLbl.ForeColor = t.TextMuted;
            StyleSlider(_mainDelaySlider, t.SubtleBg, t.Accent);
            _mainDelayNum.BackColor = t.InputBg;
            _mainDelayNum.ForeColor = t.TextPrimary;
            _syncTestBtn.BackColor = t.HoverBg;
            _syncTestBtn.ForeColor = t.TextPrimary;
            _resetDelaysBtn.BackColor = t.HoverBg;
            _resetDelaysBtn.ForeColor = t.TextPrimary;
            _logBtn.BackColor = t.HoverBg;
            _logBtn.ForeColor = t.TextPrimary;
            _mainDelayStatusBadge.BackColor = t.SubtleBg;
            _exclusiveCheck.BackColor = t.SubtleBg;
            _exclusiveCheck.ForeColor = t.TextPrimary;

            _footerPanel.BackColor = t.SurfaceBg;
            StyleIconBtn(_gearBtn, t.SurfaceBg);
            _gearBtn.IsActive = _advancedExpanded;

            if (_trayMenu != null)
            {
                _trayMenu.Renderer = new ThemedMenuRenderer(t);
                _trayMenu.BackColor = t.MenuBg;
                _trayMenu.ForeColor = t.TextPrimary;
            }

            for (int i = 0; i < _targetRows.Count; i++)
            {
                ApplyThemeToRow(_targetRows[i]);
            }

            if (this.IsHandleCreated)
            {
                WindowsTheme.ApplyBackdrop(this.Handle, t, this);
            }

            UpdateStatusUI();
            this.ResumeLayout(true);
            this.Invalidate(true);
        }

        private void StyleIconBtn(VectorIconButton b, Color bg)
        {
            b.BackColor = bg;
            b.GlyphColor = _theme.TextPrimary;
            b.HoverBgColor = _theme.HoverBg;
            b.ActiveBgColor = Color.FromArgb(
                (_theme.SurfaceBg.R * 3 + _theme.Accent.R) / 4,
                (_theme.SurfaceBg.G * 3 + _theme.Accent.G) / 4,
                (_theme.SurfaceBg.B * 3 + _theme.Accent.B) / 4);
            b.ActiveGlyphColor = _theme.Accent;
            b.MutedGlyphColor = _theme.DangerColor;
            b.Invalidate();
        }

        private void StyleSlider(DarkSlider s, Color bg, Color accent)
        {
            s.BackColor = bg;
            s.AccentColor = accent;
            s.TrackBgColor = _theme.SliderTrackBg;
            s.ThumbOuterColor = _theme.SliderThumbOuter;
            s.ThumbBorderColor = _theme.SliderThumbBorder;
            s.Invalidate();
        }

        private void ApplyThemeToRow(TargetRowControls trc)
        {
            Color rowBg = trc.Check.Checked ? _theme.SubtleBg : _theme.SurfaceBg;
            trc.RowPanel.BackColor = rowBg;

            trc.Check.BackColor = rowBg;
            trc.Check.OnColor = _theme.Accent;
            trc.Check.OnKnobColor = _theme.AccentTextOnFill;
            trc.Check.OffBgColor = _theme.ToggleOffBg;
            trc.Check.OffBorderColor = _theme.ToggleOffBorder;
            trc.Check.OffKnobColor = _theme.ToggleOffKnob;
            trc.Check.Invalidate();

            trc.NameLabel.BackColor = rowBg;
            trc.NameLabel.ForeColor = trc.Check.Checked ? _theme.TextPrimary : _theme.TextMuted;
            trc.NameLabel.Font = new Font("Segoe UI Semibold", 8.8f, trc.Check.Checked ? FontStyle.Bold : FontStyle.Regular);

            trc.StatusLabel.BackColor = rowBg;
            StyleIconBtn(trc.MuteBtn, rowBg);
            StyleSlider(trc.VolSlider, rowBg, trc.Check.Checked ? _theme.Accent : _theme.SliderTrackBg);
            trc.VolLabel.BackColor = rowBg;
            trc.VolLabel.ForeColor = trc.Device.IsMuted ? _theme.DangerColor : (trc.Check.Checked ? _theme.TextPrimary : _theme.TextMuted);

            trc.DelayLbl.BackColor = rowBg;
            trc.DelayLbl.ForeColor = _theme.TextMuted;
            StyleSlider(trc.DelaySlider, rowBg, _theme.Accent);
            trc.DelayNum.BackColor = _theme.InputBg;
            trc.DelayNum.ForeColor = _theme.TextPrimary;
            trc.MsLbl.BackColor = rowBg;
            trc.MsLbl.ForeColor = _theme.TextMuted;
            trc.RowPanel.Invalidate();
        }

        private Button CreateFlatButton(string text, Color back, Color fore, int w, int h)
        {
            Button b = new Button();
            b.Text = text;
            b.BackColor = back;
            b.ForeColor = fore;
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.TextAlign = ContentAlignment.MiddleCenter;
            b.Padding = Padding.Empty;
            b.UseCompatibleTextRendering = false;
            b.Cursor = Cursors.Hand;
            b.Size = new Size(w, h);
            return b;
        }

        private void OnSourceComboDrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= _sourceCombo.Items.Count) return;
            bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            Color bg = selected ? _theme.HoverBg : _theme.InputBg;
            using (SolidBrush br = new SolidBrush(bg))
            {
                e.Graphics.FillRectangle(br, e.Bounds);
            }
            string text = _sourceCombo.Items[e.Index].ToString();
            TextRenderer.DrawText(
                e.Graphics,
                text,
                _sourceCombo.Font,
                new Rectangle(e.Bounds.X + 4, e.Bounds.Y, e.Bounds.Width - 8, e.Bounds.Height),
                _theme.TextPrimary,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }

        private void ToggleAdvancedDrawer()
        {
            _advancedExpanded = !_advancedExpanded;
            _gearBtn.IsActive = _advancedExpanded;
            _drawerBody.Visible = _advancedExpanded;
            LayoutTargetRows();
            LayoutFlyoutHeightAndDock(_isPreviewMode);
        }

        private void LayoutTargetRows()
        {
            int totalH = 2;
            for (int i = 0; i < _targetRows.Count; i++)
            {
                bool showDelay = (_advancedExpanded && _targetRows[i].Check.Checked);
                totalH += (showDelay ? 90 : 60) + 4;
            }
            int maxListH = _advancedExpanded ? 210 : 270;
            bool needsScroll = (totalH > maxListH);
            int rowW = needsScroll ? (CONTENT_W - 14) : CONTENT_W;

            _targetsListPanel.SuspendLayout();
            int y = 2;
            for (int i = 0; i < _targetRows.Count; i++)
            {
                TargetRowControls trc = _targetRows[i];
                bool showDelay = (_advancedExpanded && trc.Check.Checked);
                int rowH = showDelay ? 90 : 60;
                trc.RowPanel.Location = new Point(PAD_X - 5, y);
                trc.RowPanel.Size = new Size(rowW, rowH);
                DrawUtil.ApplyRoundedRegion(trc.RowPanel, 7);

                trc.StatusLabel.Location = new Point(rowW - 54, 7);
                trc.NameLabel.Size = new Size(Math.Max(60, rowW - 108), 19);
                trc.VolSlider.Size = new Size(Math.Max(60, rowW - 84), 22);
                trc.VolLabel.Location = new Point(rowW - 38, 31);

                trc.DelayLbl.Visible = showDelay;
                trc.DelaySlider.Visible = showDelay;
                trc.DelayNum.Visible = showDelay;
                trc.MsLbl.Visible = showDelay;
                if (showDelay)
                {
                    trc.DelaySlider.Size = new Size(Math.Max(60, rowW - 138), 22);
                    trc.DelayNum.Location = new Point(rowW - 84, 61);
                    trc.MsLbl.Location = new Point(rowW - 26, 64);
                }

                ApplyThemeToRow(trc);
                y += rowH + 4;
            }
            _targetsListPanel.ResumeLayout();
        }

        private void LayoutFlyoutHeightAndDock(bool usePrimaryScreen)
        {
            Screen scr = (usePrimaryScreen || _isPreviewMode) ? Screen.PrimaryScreen : Screen.FromPoint(Cursor.Position);
            Rectangle wa = scr.WorkingArea;

            int curY = 1;
            _headerPanel.Location = new Point(1, curY);
            curY += 40;
            _div1.Location = new Point(1, curY);
            curY += 1;
            _sourcePanel.Location = new Point(1, curY);
            curY += 82;
            _div2.Location = new Point(1, curY);
            curY += 1;
            _outputsHeaderPanel.Location = new Point(1, curY);
            curY += 28;

            int contentListH = 2;
            for (int i = 0; i < _targetRows.Count; i++)
            {
                bool showDelay = (_advancedExpanded && _targetRows[i].Check.Checked);
                contentListH += (showDelay ? 90 : 60) + 4;
            }
            if (contentListH < 64) contentListH = 64;

            int maxListH = _advancedExpanded ? 210 : 270;
            int drawerBlockH = _advancedExpanded ? (1 + 8 + 102 + 8) : 0;
            int fixedOverhead = curY + 6 + drawerBlockH + 1 + 48 + 1;
            int availListH = Math.Max(64, Math.Min(maxListH, wa.Height - 24 - fixedOverhead));
            int listH = Math.Min(contentListH, availListH);

            _targetsListPanel.Location = new Point(5, curY);
            _targetsListPanel.Size = new Size(FLYOUT_WIDTH - 10, listH);
            curY += listH + 6;

            if (_advancedExpanded)
            {
                _div3.Visible = true;
                _div3.Location = new Point(1, curY);
                curY += 9;
                _drawerBody.Visible = true;
                _drawerBody.Location = new Point(PAD_X, curY);
                curY += 102 + 8;
            }
            else
            {
                _div3.Visible = false;
                _drawerBody.Visible = false;
            }

            _div4.Location = new Point(1, curY);
            curY += 1;
            _footerPanel.Location = new Point(1, curY);
            curY += 48;

            int totalH = curY + 1;
            int x = wa.Right - FLYOUT_WIDTH - 12;
            int y = wa.Bottom - totalH - 12;
            if (x < wa.Left + 4) x = wa.Left + 4;
            if (y < wa.Top + 4) y = wa.Top + 4;

            this.Bounds = new Rectangle(x, y, FLYOUT_WIDTH, totalH);
            LayoutTargetRows();
            this.Invalidate();
        }

        private void ShowFlyout()
        {
            ApplyTheme(WindowsTheme.ReadCurrent());
            LayoutFlyoutHeightAndDock(false);
            this.Show();
            this.TopMost = true;
            try { NativeMethods.SetForegroundWindow(this.Handle); } catch { }
            this.Activate();
            this.BringToFront();
            UpdateStatusUI();
        }

        private void HideFlyout()
        {
            _hasHiddenOnce = true;
            _lastHideTick = Environment.TickCount;
            this.Hide();
        }

        private void ToggleFlyoutFromTray()
        {
            if (this.Visible)
            {
                HideFlyout();
                return;
            }
            if (_hasHiddenOnce)
            {
                int elapsed = unchecked(Environment.TickCount - _lastHideTick);
                if (elapsed >= 0 && elapsed < 250) return;
            }
            ShowFlyout();
        }

        private static int ClampVol(int v)
        {
            if (v < 0) return 0;
            if (v > 100) return 100;
            return v;
        }

        private static bool IsVirtualAudioDevice(string name)
        {
            if (string.IsNullOrEmpty(name)) return false;
            return name.IndexOf("CABLE", StringComparison.OrdinalIgnoreCase) >= 0
                || name.IndexOf("VB-Audio", StringComparison.OrdinalIgnoreCase) >= 0
                || name.IndexOf("Voicemod", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static VectorIconType PickDeviceIcon(string name)
        {
            if (string.IsNullOrEmpty(name)) return VectorIconType.Speaker;
            if (name.IndexOf("Headphone", StringComparison.OrdinalIgnoreCase) >= 0
                || name.IndexOf("Headset", StringComparison.OrdinalIgnoreCase) >= 0
                || name.IndexOf("Olike", StringComparison.OrdinalIgnoreCase) >= 0
                || name.IndexOf("Earbud", StringComparison.OrdinalIgnoreCase) >= 0
                || name.IndexOf("AirPod", StringComparison.OrdinalIgnoreCase) >= 0
                || name.IndexOf("Bluetooth", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return VectorIconType.Headphones;
            }
            if (name.IndexOf("Monitor", StringComparison.OrdinalIgnoreCase) >= 0
                || name.IndexOf("NVIDIA", StringComparison.OrdinalIgnoreCase) >= 0
                || name.IndexOf("AMD", StringComparison.OrdinalIgnoreCase) >= 0
                || name.IndexOf("HDMI", StringComparison.OrdinalIgnoreCase) >= 0
                || name.IndexOf("Display", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return VectorIconType.Monitor;
            }
            if (IsVirtualAudioDevice(name)) return VectorIconType.Cable;
            return VectorIconType.Speaker;
        }

        private void ToggleLinkVolumes()
        {
            _linkVolumes = !_linkVolumes;
            _settings.LinkVolumes = _linkVolumes;
            _linkBtn.IsActive = _linkVolumes;
            if (_trayLinkItem != null) _trayLinkItem.Checked = _linkVolumes;
            if (_linkVolumes)
            {
                for (int i = 0; i < _targetRows.Count; i++)
                {
                    CaptureOffsetForRow(_targetRows[i]);
                }
            }
            SaveSettings();
        }

        private void CaptureOffsetForRow(TargetRowControls trc)
        {
            if (_lastMainVol >= 0 && trc.Device.VolumePercent >= 0)
            {
                _volOffsets[trc.Device.Id] = trc.Device.VolumePercent - _lastMainVol;
            }
        }

        private void ApplyLinkedVolumesFromMain(int newMainVol)
        {
            if (!_linkVolumes) return;
            _suppressTargetPollTick = Environment.TickCount + 450;

            for (int i = 0; i < _targetRows.Count; i++)
            {
                TargetRowControls trc = _targetRows[i];
                if (!trc.Check.Checked) continue;
                bool isSyncBus = (_virtualBus != null && string.Equals(trc.Device.Id, _virtualBus.Id, StringComparison.OrdinalIgnoreCase));
                if (_engine.IsRunning && _engine.IsVirtualDelayActive && isSyncBus) continue;

                int offset;
                if (!_volOffsets.TryGetValue(trc.Device.Id, out offset))
                {
                    int baseMain = (_lastMainVol >= 0) ? _lastMainVol : newMainVol;
                    int curTgt = trc.Device.VolumePercent >= 0 ? trc.Device.VolumePercent : newMainVol;
                    offset = curTgt - baseMain;
                    _volOffsets[trc.Device.Id] = offset;
                }

                int desired = ClampVol(newMainVol + offset);
                trc.Device.VolumePercent = desired;
                AudioHelper.SetVolume(trc.Device.Id, desired);

                trc.SyncingVol = true;
                try
                {
                    if (!trc.VolSlider.IsDragging && trc.VolSlider.Value != desired)
                    {
                        trc.VolSlider.Value = desired;
                    }
                    trc.VolLabel.Text = desired.ToString();
                    trc.MuteBtn.Level = desired;
                    trc.MuteBtn.Invalidate();
                }
                finally
                {
                    trc.SyncingVol = false;
                }
            }
        }

        private void ApplyLinkedMuteFromMain(bool newMuted)
        {
            if (!_linkVolumes) return;
            _suppressTargetPollTick = Environment.TickCount + 450;

            for (int i = 0; i < _targetRows.Count; i++)
            {
                TargetRowControls trc = _targetRows[i];
                if (!trc.Check.Checked) continue;
                bool isSyncBus = (_virtualBus != null && string.Equals(trc.Device.Id, _virtualBus.Id, StringComparison.OrdinalIgnoreCase));
                if (_engine.IsRunning && _engine.IsVirtualDelayActive && isSyncBus) continue;

                trc.Device.IsMuted = newMuted;
                trc.MuteBtn.IsMuted = newMuted;
                trc.VolLabel.ForeColor = newMuted ? _theme.DangerColor : _theme.TextPrimary;
                AudioHelper.SetMute(trc.Device.Id, newMuted, false);
            }
        }

        private void OnMainVolSliderChanged(object sender, EventArgs e)
        {
            if (_syncingMainVol) return;
            AudioDeviceInfo src = _sourceCombo.SelectedItem as AudioDeviceInfo;
            if (src == null) return;
            int v = _mainVolSlider.Value;
            src.VolumePercent = v;
            _mainVolPctLabel.Text = v.ToString();
            _mainMuteBtn.Level = v;
            AudioHelper.SetVolume(src.Id, v);
            if (_engine.IsRunning && _engine.IsVirtualDelayActive && _virtualBus != null)
            {
                _suppressBusPollTick = Environment.TickCount + 300;
                _lastBusVol = v;
                AudioHelper.SetVolume(_virtualBus.Id, v);
            }
            ApplyLinkedVolumesFromMain(v);
            _lastMainVol = v;
        }

        private void OnMainMuteClick(object sender, EventArgs e)
        {
            AudioDeviceInfo src = _sourceCombo.SelectedItem as AudioDeviceInfo;
            if (src == null) return;
            _mainMuted = !_mainMuted;
            src.IsMuted = _mainMuted;
            _mainMuteBtn.IsMuted = _mainMuted;
            _mainVolPctLabel.ForeColor = _mainMuted ? _theme.DangerColor : _theme.TextPrimary;
            AudioHelper.SetMute(src.Id, _mainMuted, false);
            if (_engine.IsRunning && _engine.IsVirtualDelayActive && _virtualBus != null)
            {
                _suppressBusPollTick = Environment.TickCount + 300;
                _lastBusMuted = _mainMuted;
                AudioHelper.SetMute(_virtualBus.Id, _mainMuted, false);
            }
            ApplyLinkedMuteFromMain(_mainMuted);
            _lastMainMuted = _mainMuted;
        }

        private void RefreshMainVolumeControls()
        {
            AudioDeviceInfo src = _sourceCombo.SelectedItem as AudioDeviceInfo;
            if (src == null) return;

            // In Virtual-Delay Mode, Windows Quick Settings & Sound Settings adjust CABLE Input (default endpoint)
            if (_engine.IsRunning && _engine.IsVirtualDelayActive && _virtualBus != null && unchecked(Environment.TickCount - _suppressBusPollTick) >= 0)
            {
                int busPct;
                bool busMuted;
                AudioHelper.GetVolumeById(_virtualBus.Id, out busPct, out busMuted);
                if (busPct >= 0)
                {
                    if (_lastBusVol < 0)
                    {
                        _lastBusVol = busPct;
                        _lastBusMuted = busMuted;
                    }
                    else
                    {
                        if (busPct != _lastBusVol && !_mainVolSlider.IsDragging)
                        {
                            _lastBusVol = busPct;
                            src.VolumePercent = busPct;
                            AudioHelper.SetVolume(src.Id, busPct);
                            _syncingMainVol = true;
                            try
                            {
                                if (_mainVolSlider.Value != busPct) _mainVolSlider.Value = busPct;
                                _mainMuteBtn.Level = busPct;
                                _mainVolPctLabel.Text = busPct.ToString();
                            }
                            finally { _syncingMainVol = false; }
                            ApplyLinkedVolumesFromMain(busPct);
                            _lastMainVol = busPct;
                            return;
                        }
                        if (busMuted != _lastBusMuted)
                        {
                            _lastBusMuted = busMuted;
                            src.IsMuted = busMuted;
                            _mainMuted = busMuted;
                            _mainMuteBtn.IsMuted = busMuted;
                            _mainVolPctLabel.ForeColor = busMuted ? _theme.DangerColor : _theme.TextPrimary;
                            AudioHelper.SetMute(src.Id, busMuted, false);
                            ApplyLinkedMuteFromMain(busMuted);
                            _lastMainMuted = busMuted;
                            return;
                        }
                    }
                }
            }

            int pct;
            bool muted;
            AudioHelper.GetVolumeById(src.Id, out pct, out muted);
            if (pct < 0) return;

            bool firstInit = (_lastMainVol < 0);
            int prevMain = _lastMainVol;
            bool prevMuted = _lastMainMuted;

            src.VolumePercent = pct;
            src.IsMuted = muted;

            _syncingMainVol = true;
            try
            {
                if (!_mainVolSlider.IsDragging && _mainVolSlider.Value != pct)
                {
                    _mainVolSlider.Value = pct;
                }
                _mainMuted = muted;
                _mainMuteBtn.IsMuted = muted;
                _mainMuteBtn.Level = pct;
                _mainVolPctLabel.Text = pct.ToString();
                _mainVolPctLabel.ForeColor = muted ? _theme.DangerColor : _theme.TextPrimary;
            }
            finally
            {
                _syncingMainVol = false;
            }

            if (firstInit)
            {
                _lastMainVol = pct;
                _lastMainMuted = muted;
                for (int i = 0; i < _targetRows.Count; i++)
                {
                    CaptureOffsetForRow(_targetRows[i]);
                }
            }
            else
            {
                if (pct != prevMain && !_mainVolSlider.IsDragging)
                {
                    if (_engine.IsRunning && _engine.IsVirtualDelayActive && _virtualBus != null)
                    {
                        _suppressBusPollTick = Environment.TickCount + 300;
                        _lastBusVol = pct;
                        AudioHelper.SetVolume(_virtualBus.Id, pct);
                    }
                    ApplyLinkedVolumesFromMain(pct);
                    _lastMainVol = pct;
                }
                if (muted != prevMuted)
                {
                    if (_engine.IsRunning && _engine.IsVirtualDelayActive && _virtualBus != null)
                    {
                        _suppressBusPollTick = Environment.TickCount + 300;
                        _lastBusMuted = muted;
                        AudioHelper.SetMute(_virtualBus.Id, muted, false);
                    }
                    ApplyLinkedMuteFromMain(muted);
                    _lastMainMuted = muted;
                }
            }
        }

        private void RefreshTargetVolumesFromSystem()
        {
            for (int i = 0; i < _targetRows.Count; i++)
            {
                TargetRowControls trc = _targetRows[i];
                if (trc.VolSlider.IsDragging) continue;
                int pct;
                bool muted;
                AudioHelper.GetVolumeById(trc.Device.Id, out pct, out muted);
                if (pct < 0) continue;

                bool volChangedExternally = (pct != trc.Device.VolumePercent);
                trc.Device.VolumePercent = pct;
                trc.Device.IsMuted = muted;

                if (volChangedExternally && _lastMainVol >= 0)
                {
                    _volOffsets[trc.Device.Id] = pct - _lastMainVol;
                }

                trc.SyncingVol = true;
                try
                {
                    if (trc.VolSlider.Value != pct) trc.VolSlider.Value = pct;
                    trc.MuteBtn.IsMuted = muted;
                    trc.MuteBtn.Level = pct;
                    trc.VolLabel.Text = pct.ToString();
                    trc.VolLabel.ForeColor = muted ? _theme.DangerColor : (trc.Check.Checked ? _theme.TextPrimary : _theme.TextMuted);
                }
                finally
                {
                    trc.SyncingVol = false;
                }
            }
        }

        private void OnVolWatchTick(object sender, EventArgs e)
        {
            RefreshMainVolumeControls();
            _targetPollSubCounter++;
            if (_targetPollSubCounter >= 10)
            {
                _targetPollSubCounter = 0;
                if (unchecked(Environment.TickCount - _suppressTargetPollTick) >= 0)
                {
                    RefreshTargetVolumesFromSystem();
                }
            }
        }

        private bool IsStartupEnabled()
        {
            try
            {
                using (Microsoft.Win32.RegistryKey rk = Microsoft.Win32.Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Run", false))
                {
                    if (rk == null) return false;
                    object val = rk.GetValue("AudioMirror");
                    return val != null && val.ToString().Length > 0;
                }
            }
            catch { return false; }
        }

        private void ToggleStartup()
        {
            try
            {
                using (Microsoft.Win32.RegistryKey rk = Microsoft.Win32.Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Run", true))
                {
                    if (rk == null) return;
                    if (IsStartupEnabled())
                    {
                        rk.DeleteValue("AudioMirror", false);
                        if (_trayStartupItem != null) _trayStartupItem.Checked = false;
                        Logger.Write("Removed AudioMirror from Windows startup.");
                    }
                    else
                    {
                        string exe = Application.ExecutablePath;
                        string log = string.IsNullOrEmpty(_logPath) ? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "mirror.log") : _logPath;
                        string cmd = string.Format("\"{0}\" --tray --log \"{1}\"", exe, log);
                        rk.SetValue("AudioMirror", cmd);
                        if (_trayStartupItem != null) _trayStartupItem.Checked = true;
                        Logger.Write("Added AudioMirror to Windows startup: " + cmd);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Write("ToggleStartup error: " + ex.Message);
            }
        }

        private void InitializeTray()
        {
            _trayMenu = new ContextMenuStrip();
            _trayMenu.Renderer = new ThemedMenuRenderer(_theme);
            _trayMenu.BackColor = _theme.MenuBg;
            _trayMenu.ForeColor = _theme.TextPrimary;
            _trayMenu.Font = new Font("Segoe UI", 9f);
            _trayMenu.ShowImageMargin = true;
            _trayMenu.Padding = new Padding(2, 4, 2, 4);

            _trayOpenItem = new ToolStripMenuItem("Open AudioMirror");
            _trayOpenItem.Font = new Font("Segoe UI Semibold", 9f, FontStyle.Bold);
            _trayOpenItem.Click += delegate(object s, EventArgs e) { ToggleFlyoutFromTray(); };
            _trayMenu.Items.Add(_trayOpenItem);

            _trayMenu.Items.Add(new ToolStripSeparator());

            _trayToggleItem = new ToolStripMenuItem("Start Streaming");
            _trayToggleItem.Click += OnStartStopClick;
            _trayMenu.Items.Add(_trayToggleItem);

            _trayLinkItem = new ToolStripMenuItem("Link Volumes");
            _trayLinkItem.Checked = _linkVolumes;
            _trayLinkItem.Click += delegate(object s, EventArgs e) { ToggleLinkVolumes(); };
            _trayMenu.Items.Add(_trayLinkItem);

            ToolStripMenuItem allItem = new ToolStripMenuItem("Stream to All Outputs");
            allItem.Click += delegate(object s, EventArgs e)
            {
                SelectAllTargets(true);
                if (!_engine.IsRunning && GetCheckedTargets().Count > 0) StartStreaming();
                UpdateStatusUI();
            };
            _trayMenu.Items.Add(allItem);

            ToolStripMenuItem syncItem = new ToolStripMenuItem("Run Sync Test");
            syncItem.Click += delegate(object s, EventArgs e) { StartSyncTest(); };
            _trayMenu.Items.Add(syncItem);

            _trayMenu.Items.Add(new ToolStripSeparator());

            _trayStartupItem = new ToolStripMenuItem("Run at Windows Startup");
            _trayStartupItem.Checked = IsStartupEnabled();
            _trayStartupItem.Click += delegate(object s, EventArgs e) { ToggleStartup(); };
            _trayMenu.Items.Add(_trayStartupItem);

            ToolStripMenuItem logItem = new ToolStripMenuItem("Open Log");
            logItem.Click += delegate(object s, EventArgs e) { OpenLogFile(); };
            _trayMenu.Items.Add(logItem);

            _trayMenu.Items.Add(new ToolStripSeparator());

            ToolStripMenuItem exitItem = new ToolStripMenuItem("Exit");
            exitItem.Click += delegate(object s, EventArgs e)
            {
                _allowExit = true;
                this.Close();
            };
            _trayMenu.Items.Add(exitItem);

            _trayMenu.Opening += delegate(object s, System.ComponentModel.CancelEventArgs e)
            {
                if (_trayOpenItem != null) _trayOpenItem.Text = this.Visible ? "Hide AudioMirror" : "Open AudioMirror";
                if (_trayLinkItem != null) _trayLinkItem.Checked = _linkVolumes;
                if (_trayStartupItem != null) _trayStartupItem.Checked = IsStartupEnabled();
            };

            _trayIcon = new NotifyIcon();
            _trayIcon.Icon = _iconIdle;
            _trayIcon.Text = "AudioMirror — Idle";
            _trayIcon.ContextMenuStrip = _trayMenu;
            _trayIcon.Visible = true;
            _trayIcon.MouseUp += delegate(object s, MouseEventArgs e)
            {
                if (e.Button == MouseButtons.Left) ToggleFlyoutFromTray();
            };
        }

        private void StartWakeListener()
        {
            if (_showEvent == null) return;
            _wakeThread = new Thread(delegate()
            {
                while (Interlocked.CompareExchange(ref _closingFlag, 0, 0) == 0)
                {
                    if (_showEvent.WaitOne(400))
                    {
                        if (Interlocked.CompareExchange(ref _closingFlag, 0, 0) != 0) break;
                        try { this.BeginInvoke(new MethodInvoker(ShowFlyout)); } catch { }
                    }
                }
            });
            _wakeThread.IsBackground = true;
            _wakeThread.Start();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing && !_allowExit)
            {
                e.Cancel = true;
                HideFlyout();
                return;
            }

            Interlocked.Exchange(ref _closingFlag, 1);
            if (_uiTimer != null) _uiTimer.Stop();
            if (_volWatchTimer != null) _volWatchTimer.Stop();
            if (_themeDebounceTimer != null) _themeDebounceTimer.Stop();
            if (_mainDelayModeTimer != null) _mainDelayModeTimer.Stop();
            AppDomain.CurrentDomain.ProcessExit -= OnProcessExitSafety;
            Microsoft.Win32.SystemEvents.SessionEnding -= OnSessionEndingSafety;
            Microsoft.Win32.SystemEvents.UserPreferenceChanged -= OnUserPreferenceChanged;
            if (!_isPreviewMode) SaveSettings();
            _engine.Stop();
            if (_trayIcon != null)
            {
                _trayIcon.Visible = false;
                _trayIcon.Dispose();
                _trayIcon = null;
            }
            if (_iconIdle != null) { _iconIdle.Dispose(); _iconIdle = null; }
            if (_iconStreaming != null) { _iconStreaming.Dispose(); _iconStreaming = null; }
            base.OnFormClosing(e);
        }

        private void LoadDevices(bool isInitial)
        {
            _suppressEvents = true;
            try
            {
                string prevSrcId = null;
                HashSet<string> prevCheckedIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                if (isInitial && _settings.Exists)
                {
                    prevSrcId = _settings.SourceId;
                    for (int i = 0; i < _settings.TargetIds.Count; i++) prevCheckedIds.Add(_settings.TargetIds[i]);
                }
                else if (!isInitial)
                {
                    AudioDeviceInfo curSrc = _sourceCombo.SelectedItem as AudioDeviceInfo;
                    if (curSrc != null) prevSrcId = curSrc.Id;
                    for (int i = 0; i < _targetRows.Count; i++)
                    {
                        if (_targetRows[i].Check.Checked) prevCheckedIds.Add(_targetRows[i].Device.Id);
                    }
                }

                _allDevices = AudioHelper.EnumerateActiveRenderDevices();
                _virtualBus = AudioHelper.FindVirtualBusDevice(_allDevices);

                if (isInitial && _virtualBus != null && _settings.Exists && _settings.MainDelayMs == 0
                    && !string.IsNullOrEmpty(_settings.SourceId)
                    && !string.Equals(_settings.SourceId, _virtualBus.Id, StringComparison.OrdinalIgnoreCase))
                {
                    string curDef = AudioHelper.GetDefaultRenderDeviceId();
                    if (string.Equals(curDef, _virtualBus.Id, StringComparison.OrdinalIgnoreCase))
                    {
                        Logger.Write("Detected Windows default stuck on virtual bus; restoring saved source: " + _settings.SourceName);
                        AudioHelper.SetDefaultPlaybackDevice(_settings.SourceId);
                        _allDevices = AudioHelper.EnumerateActiveRenderDevices();
                        _virtualBus = AudioHelper.FindVirtualBusDevice(_allDevices);
                    }
                }

                Logger.Write(string.Format("Enumerated {0} active render outputs:", _allDevices.Count));
                for (int i = 0; i < _allDevices.Count; i++)
                {
                    AudioDeviceInfo d = _allDevices[i];
                    Logger.Write(string.Format("  - {0}{1} | {2} | Vol={3}%",
                        d.Name, d.IsDefault ? " [DEFAULT]" : "", d.NativeFormatSummary, d.VolumePercent));
                }
                if (_virtualBus != null)
                {
                    Logger.Write(string.Format("Virtual Delay Bus detected: {0} | {1}", _virtualBus.Name, _virtualBus.NativeFormatSummary));
                }
                else
                {
                    Logger.Write("Virtual Delay Bus (VB-Audio CABLE Input) not found; Main Output Delay will be unavailable.");
                }

                _sourceCombo.Items.Clear();
                int srcIdx = 0;
                for (int i = 0; i < _allDevices.Count; i++)
                {
                    AudioDeviceInfo d = _allDevices[i];
                    _sourceCombo.Items.Add(d);
                    if (!string.IsNullOrEmpty(prevSrcId) && string.Equals(d.Id, prevSrcId, StringComparison.OrdinalIgnoreCase))
                    {
                        srcIdx = i;
                    }
                    else if (isInitial && string.IsNullOrEmpty(prevSrcId) && d.IsDefault)
                    {
                        srcIdx = i;
                    }
                }
                if (_sourceCombo.Items.Count > 0) _sourceCombo.SelectedIndex = srcIdx;

                AudioDeviceInfo selSrc = _sourceCombo.SelectedItem as AudioDeviceInfo;
                if (selSrc != null && selSrc.VolumePercent >= 0)
                {
                    _lastMainVol = selSrc.VolumePercent;
                    _lastMainMuted = selSrc.IsMuted;
                }

                RebuildTargetRows(isInitial, prevCheckedIds);
            }
            finally
            {
                _suppressEvents = false;
            }

            UpdateSourceFormatLabel();
            RefreshMainVolumeControls();
            if (this.IsHandleCreated) LayoutFlyoutHeightAndDock(_isPreviewMode);
        }

        private void RebuildTargetRows(bool isInitial, HashSet<string> prevCheckedIds)
        {
            _targetsListPanel.SuspendLayout();
            while (_targetsListPanel.Controls.Count > 0)
            {
                Control c = _targetsListPanel.Controls[0];
                _targetsListPanel.Controls.RemoveAt(0);
                c.Dispose();
            }
            _targetRows.Clear();

            AudioDeviceInfo src = _sourceCombo.SelectedItem as AudioDeviceInfo;
            string srcId = src != null ? src.Id : "";

            List<AudioDeviceInfo> candidates = new List<AudioDeviceInfo>();
            HashSet<string> checkedMap = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < _allDevices.Count; i++)
            {
                AudioDeviceInfo d = _allDevices[i];
                if (string.Equals(d.Id, srcId, StringComparison.OrdinalIgnoreCase)) continue;

                bool isChecked = false;
                if (isInitial)
                {
                    if (_settings.Exists)
                    {
                        if (_settings.AllOutputs) isChecked = true;
                        else if (prevCheckedIds.Contains(d.Id)) isChecked = true;
                        else if (_settings.TargetNames.Contains(d.Name)) isChecked = true;
                    }
                    else
                    {
                        if (d.Name.IndexOf("Olike", StringComparison.OrdinalIgnoreCase) >= 0) isChecked = true;
                    }
                }
                else
                {
                    isChecked = _settings.AllOutputs || prevCheckedIds.Contains(d.Id);
                }

                candidates.Add(d);
                if (isChecked) checkedMap.Add(d.Id);
            }

            candidates.Sort(delegate(AudioDeviceInfo a, AudioDeviceInfo b)
            {
                bool aChk = checkedMap.Contains(a.Id);
                bool bChk = checkedMap.Contains(b.Id);
                if (aChk != bChk) return aChk ? -1 : 1;
                bool aVirt = IsVirtualAudioDevice(a.Name);
                bool bVirt = IsVirtualAudioDevice(b.Name);
                if (aVirt != bVirt) return aVirt ? 1 : -1;
                return string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase);
            });

            int rowW = CONTENT_W - 14;
            for (int i = 0; i < candidates.Count; i++)
            {
                AudioDeviceInfo d = candidates[i];
                bool isChecked = checkedMap.Contains(d.Id);

                int initDelay = 0;
                _settings.DelaysById.TryGetValue(d.Id, out initDelay);
                if (initDelay < 0) initDelay = 0;
                if (initDelay > TargetWorker.MAX_DELAY_MS) initDelay = TargetWorker.MAX_DELAY_MS;
                _engine.SetTargetDelay(d.Id, initDelay);

                int initVol = d.VolumePercent >= 0 ? ClampVol(d.VolumePercent) : 100;
                if (_lastMainVol >= 0 && d.VolumePercent >= 0 && !_volOffsets.ContainsKey(d.Id))
                {
                    _volOffsets[d.Id] = initVol - _lastMainVol;
                }

                TargetRowControls trc = new TargetRowControls();
                trc.Device = d;

                Panel row = new Panel();
                row.BackColor = isChecked ? _theme.SubtleBg : _theme.SurfaceBg;
                row.Location = new Point(PAD_X - 5, 2);
                row.Size = new Size(rowW, 60);
                trc.RowPanel = row;

                FluentToggleSwitch toggle = new FluentToggleSwitch();
                toggle.Checked = isChecked;
                toggle.Location = new Point(8, 9);
                toggle.Size = new Size(32, 16);
                toggle.Tag = d;
                row.Controls.Add(toggle);
                trc.Check = toggle;

                Label nameLbl = new Label();
                nameLbl.Text = d.Name;
                nameLbl.AutoEllipsis = true;
                nameLbl.Location = new Point(46, 7);
                nameLbl.Size = new Size(rowW - 108, 19);
                nameLbl.Cursor = Cursors.Hand;
                nameLbl.Click += delegate(object s, EventArgs e) { if (toggle.Enabled) toggle.Checked = !toggle.Checked; };
                row.Controls.Add(nameLbl);
                trc.NameLabel = nameLbl;

                Label stLbl = new Label();
                stLbl.Text = "";
                stLbl.Font = new Font("Segoe UI Semibold", 7.3f, FontStyle.Bold);
                stLbl.TextAlign = ContentAlignment.MiddleRight;
                stLbl.Location = new Point(rowW - 54, 7);
                stLbl.Size = new Size(46, 18);
                stLbl.Visible = false;
                row.Controls.Add(stLbl);
                trc.StatusLabel = stLbl;

                VectorIconButton muteBtn = new VectorIconButton();
                muteBtn.IconType = PickDeviceIcon(d.Name);
                muteBtn.IsMuted = d.IsMuted;
                muteBtn.Level = initVol;
                muteBtn.Location = new Point(8, 30);
                muteBtn.Size = new Size(28, 26);
                row.Controls.Add(muteBtn);
                trc.MuteBtn = muteBtn;

                DarkSlider volSlider = new DarkSlider();
                volSlider.WheelStep = 2;
                volSlider.Minimum = 0;
                volSlider.Maximum = 100;
                volSlider.Value = initVol;
                volSlider.Location = new Point(40, 32);
                volSlider.Size = new Size(rowW - 84, 22);
                row.Controls.Add(volSlider);
                trc.VolSlider = volSlider;

                Label volLbl = new Label();
                volLbl.Text = d.VolumePercent >= 0 ? d.VolumePercent.ToString() : "—";
                volLbl.Font = new Font("Segoe UI Semibold", 9.5f, FontStyle.Bold);
                volLbl.TextAlign = ContentAlignment.MiddleRight;
                volLbl.Location = new Point(rowW - 38, 31);
                volLbl.Size = new Size(30, 24);
                row.Controls.Add(volLbl);
                trc.VolLabel = volLbl;

                Label delayLbl = new Label();
                delayLbl.Text = "Delay";
                delayLbl.Font = new Font("Segoe UI", 7.9f);
                delayLbl.Location = new Point(10, 64);
                delayLbl.Size = new Size(36, 18);
                delayLbl.Visible = false;
                row.Controls.Add(delayLbl);
                trc.DelayLbl = delayLbl;

                DarkSlider slider = new DarkSlider();
                slider.WheelStep = 10;
                slider.Minimum = 0;
                slider.Maximum = TargetWorker.MAX_DELAY_MS;
                slider.Value = initDelay;
                slider.Location = new Point(48, 61);
                slider.Size = new Size(rowW - 138, 22);
                slider.Visible = false;
                row.Controls.Add(slider);
                trc.DelaySlider = slider;

                NumericUpDown num = new NumericUpDown();
                num.Minimum = 0;
                num.Maximum = TargetWorker.MAX_DELAY_MS;
                num.Increment = 10;
                num.Value = initDelay;
                num.BorderStyle = BorderStyle.FixedSingle;
                num.Font = new Font("Segoe UI", 7.9f);
                num.TextAlign = HorizontalAlignment.Right;
                num.Location = new Point(rowW - 84, 61);
                num.Size = new Size(54, 22);
                num.Visible = false;
                row.Controls.Add(num);
                trc.DelayNum = num;

                Label msLbl = new Label();
                msLbl.Text = "ms";
                msLbl.Font = new Font("Segoe UI", 7.7f);
                msLbl.Location = new Point(rowW - 26, 64);
                msLbl.Size = new Size(22, 18);
                msLbl.Visible = false;
                row.Controls.Add(msLbl);
                trc.MsLbl = msLbl;

                toggle.CheckedChanged += delegate(object s, EventArgs e)
                {
                    if (_suppressEvents) return;
                    if (trc.Check.Checked)
                    {
                        int curPct;
                        bool curMuted;
                        AudioHelper.GetVolumeById(trc.Device.Id, out curPct, out curMuted);
                        if (curPct >= 0)
                        {
                            trc.Device.VolumePercent = curPct;
                            trc.Device.IsMuted = curMuted;
                            trc.SyncingVol = true;
                            try
                            {
                                trc.VolSlider.Value = curPct;
                                trc.VolLabel.Text = curPct.ToString();
                                trc.MuteBtn.Level = curPct;
                                trc.MuteBtn.IsMuted = curMuted;
                            }
                            finally { trc.SyncingVol = false; }
                        }
                        CaptureOffsetForRow(trc);
                    }
                    OnTargetCheckChanged(s, e);
                };

                volSlider.ValueChanged += delegate(object s, EventArgs e)
                {
                    if (trc.SyncingVol) return;
                    int v = trc.VolSlider.Value;
                    trc.Device.VolumePercent = v;
                    trc.VolLabel.Text = v.ToString();
                    trc.MuteBtn.Level = v;
                    AudioHelper.SetVolume(trc.Device.Id, v);
                    if (_lastMainVol >= 0)
                    {
                        _volOffsets[trc.Device.Id] = v - _lastMainVol;
                    }
                };

                muteBtn.Click += delegate(object s, EventArgs e)
                {
                    bool newMute = !trc.Device.IsMuted;
                    trc.Device.IsMuted = newMute;
                    trc.MuteBtn.IsMuted = newMute;
                    trc.VolLabel.ForeColor = newMute ? _theme.DangerColor : (trc.Check.Checked ? _theme.TextPrimary : _theme.TextMuted);
                    AudioHelper.SetMute(trc.Device.Id, newMute, false);
                };

                slider.ValueChanged += delegate(object s, EventArgs e)
                {
                    if (trc.SyncingDelay) return;
                    trc.SyncingDelay = true;
                    try
                    {
                        int v = trc.DelaySlider.Value;
                        if ((int)trc.DelayNum.Value != v) trc.DelayNum.Value = v;
                        _settings.DelaysById[trc.Device.Id] = v;
                        _engine.SetTargetDelay(trc.Device.Id, v);
                        SaveSettings();
                    }
                    finally { trc.SyncingDelay = false; }
                };

                num.ValueChanged += delegate(object s, EventArgs e)
                {
                    if (trc.SyncingDelay) return;
                    trc.SyncingDelay = true;
                    try
                    {
                        int v = (int)trc.DelayNum.Value;
                        if (trc.DelaySlider.Value != v) trc.DelaySlider.Value = v;
                        _settings.DelaysById[trc.Device.Id] = v;
                        _engine.SetTargetDelay(trc.Device.Id, v);
                        SaveSettings();
                    }
                    finally { trc.SyncingDelay = false; }
                };

                _targetsListPanel.Controls.Add(row);
                _targetRows.Add(trc);
                ApplyThemeToRow(trc);
            }
            _targetsListPanel.ResumeLayout();
            LayoutTargetRows();
        }

        private void OnMainDelaySliderChanged(object sender, EventArgs e)
        {
            if (_syncingMainDelay) return;
            _syncingMainDelay = true;
            try
            {
                int v = _mainDelaySlider.Value;
                if ((int)_mainDelayNum.Value != v) _mainDelayNum.Value = v;
                ApplyMainDelayValue(v);
            }
            finally { _syncingMainDelay = false; }
        }

        private void OnMainDelayNumChanged(object sender, EventArgs e)
        {
            if (_syncingMainDelay) return;
            _syncingMainDelay = true;
            try
            {
                int v = (int)_mainDelayNum.Value;
                if (_mainDelaySlider.Value != v) _mainDelaySlider.Value = v;
                ApplyMainDelayValue(v);
            }
            finally { _syncingMainDelay = false; }
        }

        private void ApplyMainDelayValue(int v)
        {
            _settings.MainDelayMs = v;
            SaveSettings();

            if (!_engine.IsRunning)
            {
                UpdateStatusUI();
                return;
            }

            if (v > 0 && _virtualBus == null)
            {
                Logger.Write("Cannot enable Main Output Delay: VB-Audio CABLE Input not found.");
                _inModalDialog = true;
                try
                {
                    MessageBox.Show(this, "VB-Audio Virtual Cable (CABLE Input) was not found.\nMain Output Delay requires CABLE Input to route lossless audio.", "AudioMirror", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                finally { _inModalDialog = false; }
                _mainDelaySlider.Value = 0;
                _mainDelayNum.Value = 0;
                _settings.MainDelayMs = 0;
                SaveSettings();
                return;
            }

            if (_engine.SetMainDelayLive(v))
            {
                UpdateStatusUI();
                return;
            }

            _mainDelayModeTimer.Stop();
            _mainDelayModeTimer.Start();
        }

        private void OnMainDelayModeTimerTick(object sender, EventArgs e)
        {
            _mainDelayModeTimer.Stop();
            if (!_engine.IsRunning) return;

            int v = (int)_mainDelayNum.Value;
            if (v == 0 && GetCheckedTargets().Count == 0) _engine.Stop();
            else StartStreaming();
            UpdateStatusUI();
        }

        private void ResetAllDelays()
        {
            _mainDelayModeTimer.Stop();
            _syncingMainDelay = true;
            try
            {
                _mainDelaySlider.Value = 0;
                _mainDelayNum.Value = 0;
            }
            finally { _syncingMainDelay = false; }
            _settings.MainDelayMs = 0;

            for (int i = 0; i < _targetRows.Count; i++)
            {
                TargetRowControls trc = _targetRows[i];
                trc.SyncingDelay = true;
                try
                {
                    trc.DelaySlider.Value = 0;
                    trc.DelayNum.Value = 0;
                }
                finally { trc.SyncingDelay = false; }
            }
            _settings.DelaysById.Clear();
            _engine.ResetAllDelays();
            SaveSettings();

            if (_engine.IsRunning && _engine.IsVirtualDelayActive)
            {
                if (GetCheckedTargets().Count > 0) StartStreaming();
                else _engine.Stop();
            }
            UpdateStatusUI();
        }

        private void StartSyncTest()
        {
            if (Interlocked.CompareExchange(ref _syncTestRunning, 1, 0) != 0) return;
            if (_syncTestBtn != null)
            {
                _syncTestBtn.Text = "Testing...";
                _syncTestBtn.Enabled = false;
            }

            Thread t = new Thread(RunSyncTestWorker);
            t.IsBackground = true;
            t.SetApartmentState(ApartmentState.MTA);
            t.Name = "AudioMirror_SyncTest";
            t.Start();
        }

        private void RunSyncTestWorker()
        {
            IMMDeviceEnumerator en = null;
            IMMDevice dev = null;
            IAudioClient client = null;
            IAudioRenderClient renderSvc = null;
            IntPtr pFmt = IntPtr.Zero;
            IntPtr pAutoFmt = IntPtr.Zero;
            bool freeCoFmt = false;
            try
            {
                en = (IMMDeviceEnumerator)(new MMDeviceEnumeratorComObject());
                int hrDef = en.GetDefaultAudioEndpoint(0, 0, out dev);
                if (hrDef < 0 || dev == null)
                {
                    Logger.Write(string.Format("[SyncTest] Failed to get default render device (hr=0x{0:X8})", hrDef));
                    return;
                }

                string devName = AudioHelper.GetFriendlyName(dev);
                if (string.IsNullOrEmpty(devName)) devName = "Default Output";

                client = AudioHelper.ActivateAudioClient(dev);
                int hrFmt = client.GetMixFormat(out pFmt);
                if (hrFmt < 0 || pFmt == IntPtr.Zero)
                {
                    Logger.Write(string.Format("[SyncTest] GetMixFormat failed (hr=0x{0:X8})", hrFmt));
                    return;
                }
                freeCoFmt = true;

                WAVEFORMATEX wf = (WAVEFORMATEX)Marshal.PtrToStructure(pFmt, typeof(WAVEFORMATEX));
                bool isFloat = (wf.wFormatTag == 3 && wf.wBitsPerSample == 32);
                if (!isFloat && wf.wFormatTag == 0xFFFE && wf.cbSize >= 22 && wf.wBitsPerSample == 32)
                {
                    WAVEFORMATEXTENSIBLE wfx = (WAVEFORMATEXTENSIBLE)Marshal.PtrToStructure(pFmt, typeof(WAVEFORMATEXTENSIBLE));
                    isFloat = (wfx.SubFormat == AudioConstants.KSDATAFORMAT_SUBTYPE_IEEE_FLOAT);
                }

                uint sr = wf.nSamplesPerSec;
                int ch = wf.nChannels;
                IntPtr pInitFmt = pFmt;
                uint initFlags = 0u;

                if (!isFloat)
                {
                    pAutoFmt = AudioHelper.AllocBusFloat32Format();
                    pInitFmt = pAutoFmt;
                    initFlags = AudioConstants.AUDCLNT_STREAMFLAGS_AUTOCONVERTPCM | AudioConstants.AUDCLNT_STREAMFLAGS_SRC_DEFAULT_QUALITY;
                    sr = AudioConstants.BUS_SAMPLE_RATE;
                    ch = AudioConstants.BUS_CHANNELS;
                }

                int hrInit = client.Initialize(AudioConstants.AUDCLNT_SHAREMODE_SHARED, initFlags, 1000000L, 0L, pInitFmt, IntPtr.Zero);
                if (hrInit < 0)
                {
                    Logger.Write(string.Format("[SyncTest] Initialize failed on '{0}' (hr=0x{1:X8})", devName, hrInit));
                    return;
                }

                uint bufFrames = 0;
                int hrBs = client.GetBufferSize(out bufFrames);
                if (hrBs < 0 || bufFrames == 0)
                {
                    Logger.Write(string.Format("[SyncTest] GetBufferSize failed (hr=0x{0:X8})", hrBs));
                    return;
                }

                object renObj;
                Guid iidRen = AudioConstants.IID_IAudioRenderClient;
                int hrGs = client.GetService(ref iidRen, out renObj);
                if (hrGs < 0 || renObj == null)
                {
                    Logger.Write(string.Format("[SyncTest] GetService(Render) failed (hr=0x{0:X8})", hrGs));
                    return;
                }
                renderSvc = (IAudioRenderClient)renObj;

                int hrStart = client.Start();
                if (hrStart < 0)
                {
                    Logger.Write(string.Format("[SyncTest] Start failed (hr=0x{0:X8})", hrStart));
                    return;
                }

                Logger.Write(string.Format("[SyncTest] Playing 10 x 15ms 1kHz clicks (500ms interval) on '{0}' @ {1}Hz/{2}ch", devName, sr, ch));

                const int numClicks = 10;
                int periodFrames = (int)(sr / 2u);
                int clickFrames = (int)((sr * 15u) / 1000u);
                long totalFrames = (long)numClicks * periodFrames;
                long framePos = 0;
                float[] chunk = new float[4096 * ch];

                while (framePos < totalFrames && Interlocked.CompareExchange(ref _closingFlag, 0, 0) == 0)
                {
                    uint padding = 0;
                    if (client.GetCurrentPadding(out padding) < 0) break;
                    uint avail = (bufFrames > padding) ? (bufFrames - padding) : 0u;
                    if (avail == 0u) { Thread.Sleep(5); continue; }

                    long rem = totalFrames - framePos;
                    uint writeFrames = (avail < (uint)Math.Min(rem, (long)(chunk.Length / ch)))
                        ? avail
                        : (uint)Math.Min(rem, (long)(chunk.Length / ch));
                    if (writeFrames == 0u) { Thread.Sleep(5); continue; }

                    int neededFloats = (int)writeFrames * ch;
                    bool hasTone = false;
                    for (uint i = 0; i < writeFrames; i++)
                    {
                        int phaseInPeriod = (int)((framePos + i) % periodFrames);
                        float sample = 0.0f;
                        if (phaseInPeriod < clickFrames)
                        {
                            double env = Math.Sin(Math.PI * (double)phaseInPeriod / (double)clickFrames);
                            sample = (float)(0.5 * env * Math.Sin(2.0 * Math.PI * 1000.0 * (double)phaseInPeriod / (double)sr));
                            hasTone = true;
                        }
                        int baseIdx = (int)i * ch;
                        for (int c = 0; c < ch; c++) chunk[baseIdx + c] = sample;
                    }

                    IntPtr pDst;
                    if (renderSvc.GetBuffer(writeFrames, out pDst) < 0) break;
                    if (hasTone)
                    {
                        Marshal.Copy(chunk, 0, pDst, neededFloats);
                        if (renderSvc.ReleaseBuffer(writeFrames, 0u) < 0) break;
                    }
                    else
                    {
                        if (renderSvc.ReleaseBuffer(writeFrames, AudioConstants.AUDCLNT_BUFFERFLAGS_SILENT) < 0) break;
                    }
                    framePos += writeFrames;
                }

                for (int w = 0; w < 15 && Interlocked.CompareExchange(ref _closingFlag, 0, 0) == 0; w++)
                {
                    uint pad = 0;
                    if (client.GetCurrentPadding(out pad) < 0 || pad == 0) break;
                    Thread.Sleep(15);
                }
                Logger.Write("[SyncTest] Done.");
            }
            catch (Exception ex)
            {
                Logger.Write("[SyncTest] Error: " + ex.Message);
            }
            finally
            {
                if (client != null) { try { client.Stop(); } catch { } }
                if (pAutoFmt != IntPtr.Zero) Marshal.FreeHGlobal(pAutoFmt);
                if (freeCoFmt && pFmt != IntPtr.Zero) Marshal.FreeCoTaskMem(pFmt);
                AudioHelper.SafeRelease(renderSvc);
                AudioHelper.SafeRelease(client);
                AudioHelper.SafeRelease(dev);
                AudioHelper.SafeRelease(en);
                Interlocked.Exchange(ref _syncTestRunning, 0);
                try
                {
                    if (!this.IsDisposed && this.IsHandleCreated)
                    {
                        this.BeginInvoke(new MethodInvoker(delegate()
                        {
                            if (_syncTestBtn != null && !_syncTestBtn.IsDisposed)
                            {
                                _syncTestBtn.Text = "Sync Test";
                                _syncTestBtn.Enabled = true;
                            }
                        }));
                    }
                }
                catch { }
            }
        }

        private List<AudioDeviceInfo> GetCheckedTargets()
        {
            List<AudioDeviceInfo> list = new List<AudioDeviceInfo>();
            for (int i = 0; i < _targetRows.Count; i++)
            {
                if (_targetRows[i].Check.Checked) list.Add(_targetRows[i].Device);
            }
            return list;
        }

        private void OnSourceChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            HashSet<string> prevChecked = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < _targetRows.Count; i++)
            {
                if (_targetRows[i].Check.Checked) prevChecked.Add(_targetRows[i].Device.Id);
            }
            _lastMainVol = -1;
            _lastBusVol = -1;
            _suppressEvents = true;
            try { RebuildTargetRows(false, prevChecked); }
            finally { _suppressEvents = false; }
            UpdateSourceFormatLabel();
            RefreshMainVolumeControls();
            SaveSettings();
            LayoutFlyoutHeightAndDock(_isPreviewMode);

            if (_engine.IsRunning) StartStreaming();
        }

        private void OnTargetCheckChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _settings.AllOutputs = (_targetRows.Count > 0 && GetCheckedTargets().Count == _targetRows.Count);
            SaveSettings();

            if (_engine.IsRunning)
            {
                List<AudioDeviceInfo> targets = GetCheckedTargets();
                _engine.UpdateTargets(targets);
                if (targets.Count == 0 && (int)_mainDelayNum.Value == 0) _engine.Stop();
            }
            if (_advancedExpanded) LayoutFlyoutHeightAndDock(_isPreviewMode);
            else LayoutTargetRows();
            UpdateStatusUI();
        }

        private void SelectAllTargets(bool checkAll)
        {
            _suppressEvents = true;
            try
            {
                for (int i = 0; i < _targetRows.Count; i++)
                {
                    bool isBus = (_virtualBus != null && string.Equals(_targetRows[i].Device.Id, _virtualBus.Id, StringComparison.OrdinalIgnoreCase));
                    if (isBus && _engine.IsVirtualDelayActive)
                    {
                        _targetRows[i].Check.Checked = false;
                    }
                    else
                    {
                        _targetRows[i].Check.Checked = checkAll;
                        if (checkAll) CaptureOffsetForRow(_targetRows[i]);
                    }
                }
                _settings.AllOutputs = checkAll;
            }
            finally { _suppressEvents = false; }
            SaveSettings();

            if (_engine.IsRunning)
            {
                List<AudioDeviceInfo> targets = GetCheckedTargets();
                _engine.UpdateTargets(targets);
                if (targets.Count == 0 && (int)_mainDelayNum.Value == 0) _engine.Stop();
            }
            if (_advancedExpanded) LayoutFlyoutHeightAndDock(_isPreviewMode);
            else LayoutTargetRows();
            UpdateStatusUI();
        }

        private void OnExclusiveChanged(object sender, EventArgs e)
        {
            _settings.ExclusiveMode = _exclusiveCheck.Checked;
            SaveSettings();
            _engine.UpdateExclusiveMode(_exclusiveCheck.Checked);
            UpdateStatusUI();
        }

        private void OnStartStopClick(object sender, EventArgs e)
        {
            if (_engine.IsRunning)
            {
                _mainDelayModeTimer.Stop();
                _engine.Stop();
                _lastBusVol = -1;
            }
            else
            {
                if (GetCheckedTargets().Count == 0 && (int)_mainDelayNum.Value == 0)
                {
                    _inModalDialog = true;
                    try
                    {
                        MessageBox.Show(this, "Please enable at least one stream output (or click 'All') or set a Main Delay > 0 ms.", "AudioMirror", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    finally { _inModalDialog = false; }
                    return;
                }
                StartStreaming();
            }
            UpdateStatusUI();
        }

        private void StartStreaming()
        {
            AudioDeviceInfo src = _sourceCombo.SelectedItem as AudioDeviceInfo;
            if (src == null) return;
            List<AudioDeviceInfo> targets = GetCheckedTargets();
            int mainDelay = (int)_mainDelayNum.Value;
            if (targets.Count == 0 && mainDelay == 0) return;
            string vBusId = _virtualBus != null ? _virtualBus.Id : "";
            string vBusName = _virtualBus != null ? _virtualBus.Name : "";
            _engine.Start(src.Id, src.Name, targets, _exclusiveCheck.Checked, mainDelay, vBusId, vBusName);

            if (_engine.IsVirtualDelayActive && _virtualBus != null)
            {
                if (_lastMainVol >= 0)
                {
                    _suppressBusPollTick = Environment.TickCount + 350;
                    AudioHelper.SetVolume(_virtualBus.Id, _lastMainVol);
                    AudioHelper.SetMute(_virtualBus.Id, _lastMainMuted, false);
                    _lastBusVol = _lastMainVol;
                    _lastBusMuted = _lastMainMuted;
                }
                else
                {
                    _lastBusVol = -1;
                }
            }
            else
            {
                _lastBusVol = -1;
            }
            SaveSettings();
        }

        private void UpdateSourceFormatLabel()
        {
            AudioDeviceInfo src = _sourceCombo.SelectedItem as AudioDeviceInfo;
            if (src != null && !string.IsNullOrEmpty(src.NativeFormatSummary))
            {
                string s = src.NativeFormatSummary.Replace(" / 2ch", "").Replace(" / ", " • ");
                _sourceFormatLabel.Text = s;
            }
            else
            {
                _sourceFormatLabel.Text = "Loopback";
            }
        }

        private int _defaultCheckCounter = 0;

        private void OnUiTick(object sender, EventArgs e)
        {
            UpdateStatusUI();
            _defaultCheckCounter++;
            if (_defaultCheckCounter >= 2)
            {
                _defaultCheckCounter = 0;
                if (_engine.IsRunning && _engine.IsVirtualDelayActive && _virtualBus != null)
                {
                    string curDef = AudioHelper.GetDefaultRenderDeviceId();
                    if (!string.IsNullOrEmpty(curDef) && !string.Equals(curDef, _virtualBus.Id, StringComparison.OrdinalIgnoreCase))
                    {
                        Logger.Write("Detected manual Windows default switch; reverting Main Delay to 0ms (Direct Mode)");
                        _mainDelayModeTimer.Stop();
                        _syncingMainDelay = true;
                        try
                        {
                            _mainDelaySlider.Value = 0;
                            _mainDelayNum.Value = 0;
                        }
                        finally { _syncingMainDelay = false; }
                        _settings.MainDelayMs = 0;
                        _lastBusVol = -1;
                        SaveSettings();
                        if (GetCheckedTargets().Count > 0) StartStreaming();
                        else _engine.Stop();
                        UpdateStatusUI();
                    }
                }
            }
        }

        private string FormatCompactStatus(string st)
        {
            if (string.IsNullOrEmpty(st) || st == "Idle") return "";
            if (st == "Sync Bus") return "Bus";
            if (st.StartsWith("Exclusive ", StringComparison.OrdinalIgnoreCase)) return st.Substring(10).Trim();
            if (st.StartsWith("Shared RAW", StringComparison.OrdinalIgnoreCase)) return "RAW";
            if (st.StartsWith("Shared ", StringComparison.OrdinalIgnoreCase)) return st.Substring(7).Trim();
            if (st.StartsWith("Start", StringComparison.OrdinalIgnoreCase) || st.StartsWith("Reconnect", StringComparison.OrdinalIgnoreCase)) return "...";
            return st;
        }

        private void UpdateStatusUI()
        {
            bool running = _engine.IsRunning;
            bool vDelay = _engine.IsVirtualDelayActive;
            Dictionary<string, string> statuses = _engine.GetTargetStatuses();

            if (running && vDelay)
            {
                string mdStatus = _engine.MainDelayStatus;
                _mainDelayStatusBadge.Text = mdStatus;
                _mainDelayStatusBadge.ForeColor = (mdStatus.StartsWith("Lossless", StringComparison.OrdinalIgnoreCase) || mdStatus.StartsWith("Synced", StringComparison.OrdinalIgnoreCase))
                    ? _theme.SuccessColor
                    : _theme.TextMuted;
            }
            else if ((int)_mainDelayNum.Value > 0 && _virtualBus != null)
            {
                _mainDelayStatusBadge.Text = string.Format("Ready ({0}ms)", (int)_mainDelayNum.Value);
                _mainDelayStatusBadge.ForeColor = _theme.Accent;
            }
            else
            {
                _mainDelayStatusBadge.Text = "Direct 0ms";
                _mainDelayStatusBadge.ForeColor = _theme.TextMuted;
            }

            int activeCount = 0;
            for (int i = 0; i < _targetRows.Count; i++)
            {
                TargetRowControls trc = _targetRows[i];
                bool isSyncBus = (_virtualBus != null && string.Equals(trc.Device.Id, _virtualBus.Id, StringComparison.OrdinalIgnoreCase));
                bool lockRow = (running && vDelay && isSyncBus);
                if (trc.Check.Enabled == lockRow)
                {
                    trc.Check.Enabled = !lockRow;
                    trc.DelaySlider.Enabled = !lockRow;
                    trc.DelayNum.Enabled = !lockRow;
                }

                string st = "Idle";
                if (lockRow) st = "Sync Bus";
                else if (running && trc.Check.Checked)
                {
                    if (statuses.ContainsKey(trc.Device.Id)) st = statuses[trc.Device.Id];
                    else st = "Starting...";
                }

                trc.IsExclusiveActive = st.StartsWith("Exclusive", StringComparison.OrdinalIgnoreCase);
                string compact = FormatCompactStatus(st);
                trc.StatusLabel.Text = compact;
                trc.StatusLabel.Visible = (compact.Length > 0);
                if (trc.IsExclusiveActive)
                {
                    trc.StatusLabel.ForeColor = _theme.SuccessColor;
                    activeCount++;
                }
                else if (st.StartsWith("Shared", StringComparison.OrdinalIgnoreCase) || st == "Sync Bus")
                {
                    trc.StatusLabel.ForeColor = _theme.Accent;
                    if (st != "Sync Bus") activeCount++;
                }
                else
                {
                    trc.StatusLabel.ForeColor = _theme.TextMuted;
                }
            }

            if (running)
            {
                _startStopBtn.Text = "Stop Streaming";
                _startStopBtn.BackColor = _theme.DangerColor;
                _startStopBtn.ForeColor = Color.White;
                if (_trayToggleItem != null) _trayToggleItem.Text = "Stop Streaming";
                if (_trayIcon != null)
                {
                    string tip = string.Format("AudioMirror — Live ({0} outputs)", activeCount);
                    if (tip.Length > 63) tip = tip.Substring(0, 63);
                    _trayIcon.Text = tip;
                }
            }
            else
            {
                _startStopBtn.Text = "Start Streaming";
                _startStopBtn.BackColor = _theme.Accent;
                _startStopBtn.ForeColor = _theme.AccentTextOnFill;
                if (_trayToggleItem != null) _trayToggleItem.Text = "Start Streaming";
                if (_trayIcon != null) _trayIcon.Text = "AudioMirror — Idle";
            }

            _statusDot.Invalidate();

            if (_lastTrayStreaming != running && _trayIcon != null)
            {
                _lastTrayStreaming = running;
                _trayIcon.Icon = running ? _iconStreaming : _iconIdle;
                this.Icon = running ? _iconStreaming : _iconIdle;
            }
        }

        private void SaveSettings()
        {
            AudioDeviceInfo src = _sourceCombo.SelectedItem as AudioDeviceInfo;
            _settings.SourceId = src != null ? src.Id : "";
            _settings.SourceName = src != null ? src.Name : "";
            _settings.ExclusiveMode = _exclusiveCheck.Checked;
            _settings.LinkVolumes = _linkVolumes;
            _settings.MainDelayMs = (int)_mainDelayNum.Value;
            _settings.TargetIds.Clear();
            _settings.TargetNames.Clear();
            for (int i = 0; i < _targetRows.Count; i++)
            {
                if (_targetRows[i].Check.Checked)
                {
                    _settings.TargetIds.Add(_targetRows[i].Device.Id);
                    _settings.TargetNames.Add(_targetRows[i].Device.Name);
                }
            }
            _settings.Save(_settingsPath);
        }

        public void RenderPreviewAndClose(string path)
        {
            this.Shown += delegate(object s, EventArgs e)
            {
                System.Windows.Forms.Timer t = new System.Windows.Forms.Timer();
                t.Interval = 500;
                t.Tick += delegate(object s2, EventArgs e2)
                {
                    t.Stop();
                    try
                    {
                        UpdateStatusUI();
                        LayoutFlyoutHeightAndDock(true);
                        this.Refresh();
                        string dir = Path.GetDirectoryName(Path.GetFullPath(path));
                        if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);
                        using (Bitmap bmp = new Bitmap(this.Width, this.Height))
                        {
                            this.DrawToBitmap(bmp, new Rectangle(0, 0, this.Width, this.Height));
                            bmp.Save(path, System.Drawing.Imaging.ImageFormat.Png);
                        }
                        Logger.Write("Preview saved: " + path);
                    }
                    catch (Exception ex)
                    {
                        Logger.Write("Preview failed: " + ex.Message);
                    }
                    _allowExit = true;
                    this.Close();
                };
                t.Start();
            };
        }

        private void OpenLogFile()
        {
            try
            {
                if (!string.IsNullOrEmpty(Logger.LogPath) && File.Exists(Logger.LogPath))
                {
                    Process.Start("notepad.exe", Logger.LogPath);
                }
            }
            catch { }
        }
    }

    static class Program
    {
        [STAThread]
        static int Main(string[] args)
        {
            try
            {
                NativeMethods.SetProcessDpiAwarenessContext((IntPtr)(-4));
            }
            catch
            {
                try { NativeMethods.SetProcessDPIAware(); } catch { }
            }

            string exeDir = AppDomain.CurrentDomain.BaseDirectory;
            string logPath = Path.Combine(exeDir, "mirror.log");
            string previewPath = null;
            bool previewExpanded = false;
            bool startHidden = false;
            for (int i = 0; i < args.Length; i++)
            {
                if (string.Equals(args[i], "--log", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
                {
                    logPath = args[++i];
                }
                else if (string.Equals(args[i], "--preview", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
                {
                    previewPath = args[++i];
                }
                else if (string.Equals(args[i], "--preview-expanded", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
                {
                    previewPath = args[++i];
                    previewExpanded = true;
                }
                else if (string.Equals(args[i], "--tray", StringComparison.OrdinalIgnoreCase))
                {
                    startHidden = true;
                }
            }

            bool createdNew;
            Mutex mutex = new Mutex(true, "Local\\AudioMirror_RealtekToOlike", out createdNew);
            bool evtCreated;
            EventWaitHandle showEvent = new EventWaitHandle(false, EventResetMode.AutoReset, "Local\\AudioMirror_ShowWindow", out evtCreated);

            if (!createdNew)
            {
                try { showEvent.Set(); } catch { }
                showEvent.Close();
                mutex.Close();
                return 0;
            }

            Logger.Init(logPath, true);
            Logger.Write("Starting AudioMirror Tray Flyout...");

            try
            {
                WindowsTheme initTheme = WindowsTheme.ReadCurrent();
                NativeMethods.SetPreferredAppMode(initTheme.IsLight ? 3 : 2);
            }
            catch { }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.ThreadException += delegate(object s, ThreadExceptionEventArgs e)
            {
                Logger.Write("UI ThreadException: " + e.Exception.ToString());
            };
            AppDomain.CurrentDomain.UnhandledException += delegate(object s, UnhandledExceptionEventArgs e)
            {
                Logger.Write("UnhandledException: " + e.ExceptionObject.ToString());
            };

            try
            {
                string baseDir = Path.GetDirectoryName(Path.GetFullPath(logPath));
                if (string.IsNullOrEmpty(baseDir)) baseDir = exeDir;
                bool isPreview = !string.IsNullOrEmpty(previewPath);
                MainForm form = new MainForm(baseDir, showEvent, logPath, startHidden && !isPreview, previewExpanded, isPreview);
                if (isPreview)
                {
                    form.RenderPreviewAndClose(previewPath);
                }
                Application.Run(form);
            }
            finally
            {
                showEvent.Close();
                try { mutex.ReleaseMutex(); } catch { }
                mutex.Close();
                Logger.Write("AudioMirror GUI exited.");
            }
            return 0;
        }
    }

    #endregion
}
