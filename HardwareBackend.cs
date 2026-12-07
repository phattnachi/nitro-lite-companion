using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Management;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Security.Principal;
using System.Windows.Forms;
using Microsoft.Win32;

namespace NitroLiteCompanion
{
    [DataContract]
    public class GameRule
    {
        [DataMember(Name = "exe")]
        public string Exe { get; set; }

        [DataMember(Name = "name")]
        public string Name { get; set; }

        [DataMember(Name = "mode")]
        public string Mode { get; set; }

        [DataMember(Name = "full_path")]
        public string FullPath { get; set; }
    }

    [DataContract]
    public class AppConfig
    {
        [DataMember(Name = "mode")]
        public string Mode { get; set; }

        [DataMember(Name = "auto_switch")]
        public bool AutoSwitch { get; set; }

        [DataMember(Name = "hotkeys_enabled")]
        public bool HotkeysEnabled { get; set; }

        [DataMember(Name = "silent_cpu_pct")]
        public int SilentCpuPct { get; set; }

        [DataMember(Name = "balanced_cpu_pct")]
        public int BalancedCpuPct { get; set; }

        [DataMember(Name = "gaming_cpu_pct")]
        public int GamingCpuPct { get; set; }

        [DataMember(Name = "language")]
        public string Language { get; set; }

        [DataMember(Name = "game_rules")]
        public List<GameRule> GameRules { get; set; }

        public static AppConfig CreateDefault()
        {
            AppConfig c = new AppConfig();
            c.Mode = "balanced";
            c.AutoSwitch = true;
            c.HotkeysEnabled = true;
            c.SilentCpuPct = 75;
            c.BalancedCpuPct = 95;
            c.GamingCpuPct = 100;
            c.Language = "auto";
            c.GameRules = new List<GameRule>
            {
                new GameRule
                {
                    Exe = "RobloxPlayerBeta.exe",
                    Name = "Roblox",
                    Mode = "silent",
                    FullPath = GpuPreferenceController.FindRobloxExePath()
                }
            };
            return c;
        }

        public void EnsureDefaults()
        {
            if (string.IsNullOrEmpty(Mode)) Mode = "balanced";
            if (string.IsNullOrEmpty(Language)) Language = "auto";
            if (SilentCpuPct < 30 || SilentCpuPct > 100) SilentCpuPct = 75;
            if (BalancedCpuPct < 30 || BalancedCpuPct > 100) BalancedCpuPct = 95;
            if (GamingCpuPct < 30 || GamingCpuPct > 100) GamingCpuPct = 100;
            if (GameRules == null) GameRules = new List<GameRule>();
        }
    }

    public static class ConfigManager
    {
        private static readonly string ConfigPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config.json");

        public static AppConfig Load()
        {
            try
            {
                if (!File.Exists(ConfigPath))
                {
                    AppConfig def = AppConfig.CreateDefault();
                    Save(def);
                    return def;
                }
                byte[] bytes = File.ReadAllBytes(ConfigPath);
                using (MemoryStream ms = new MemoryStream(bytes))
                {
                    DataContractJsonSerializer ser = new DataContractJsonSerializer(typeof(AppConfig));
                    AppConfig cfg = (AppConfig)ser.ReadObject(ms);
                    if (cfg == null) return AppConfig.CreateDefault();
                    cfg.EnsureDefaults();
                    return cfg;
                }
            }
            catch
            {
                return AppConfig.CreateDefault();
            }
        }

        public static void Save(AppConfig cfg)
        {
            try
            {
                using (MemoryStream ms = new MemoryStream())
                {
                    DataContractJsonSerializer ser = new DataContractJsonSerializer(typeof(AppConfig));
                    ser.WriteObject(ms, cfg);
                    File.WriteAllBytes(ConfigPath, ms.ToArray());
                }
            }
            catch { }
        }
    }

    public class PowerProfile
    {
        public string Key;
        public string LabelTh;
        public string ShortLabel;
        public string AccentHex;
        public int BoostMode;   // 0=Disabled, 2=Aggressive, 3=Efficient Enabled
        public int MaxCpuPct;
    }

    public static class PowerController
    {
        private const string SUB_PROCESSOR = "54533251-82be-4824-96c1-47b60b740d00";
        private const string PROCTHROTTLEMAX = "bc5038f7-23e0-4960-96da-33abaf5935ec";
        private const string PERFBOOSTMODE = "be337238-0d82-4146-a960-4f3749d470c7";

        public static PowerProfile GetProfile(string key, AppConfig cfg)
        {
            int silentPct = (cfg != null) ? cfg.SilentCpuPct : 75;
            int balPct = (cfg != null) ? cfg.BalancedCpuPct : 95;
            int gamePct = (cfg != null) ? cfg.GamingCpuPct : 100;

            if (key == "silent")
            {
                return new PowerProfile
                {
                    Key = "silent",
                    LabelTh = L.T("mode_silent"),
                    ShortLabel = "Quiet",
                    AccentHex = "#4ADE80",
                    BoostMode = 0,
                    MaxCpuPct = silentPct
                };
            }
            if (key == "gaming")
            {
                return new PowerProfile
                {
                    Key = "gaming",
                    LabelTh = L.T("mode_gaming"),
                    ShortLabel = "Gaming",
                    AccentHex = "#F87171",
                    BoostMode = 2,
                    MaxCpuPct = gamePct
                };
            }
            return new PowerProfile
            {
                Key = "balanced",
                LabelTh = L.T("mode_balanced"),
                ShortLabel = "Balanced",
                AccentHex = "#38BDF8",
                BoostMode = 3,
                MaxCpuPct = balPct
            };
        }

        private static bool RunProcessHidden(string fileName, string args)
        {
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo();
                psi.FileName = fileName;
                psi.Arguments = args;
                psi.UseShellExecute = false;
                psi.CreateNoWindow = true;
                psi.RedirectStandardOutput = true;
                psi.RedirectStandardError = true;
                using (Process proc = Process.Start(psi))
                {
                    proc.WaitForExit(5000);
                    return proc.ExitCode == 0;
                }
            }
            catch
            {
                return false;
            }
        }

        public static bool ApplyProfile(string modeKey, AppConfig cfg, out string message)
        {
            PowerProfile p = GetProfile(modeKey, cfg);
            bool ok = true;
            ok &= RunProcessHidden("powercfg.exe", string.Format("/setacvalueindex SCHEME_CURRENT {0} {1} {2}", SUB_PROCESSOR, PERFBOOSTMODE, p.BoostMode));
            ok &= RunProcessHidden("powercfg.exe", string.Format("/setdcvalueindex SCHEME_CURRENT {0} {1} {2}", SUB_PROCESSOR, PERFBOOSTMODE, p.BoostMode));
            ok &= RunProcessHidden("powercfg.exe", string.Format("/setacvalueindex SCHEME_CURRENT {0} {1} {2}", SUB_PROCESSOR, PROCTHROTTLEMAX, p.MaxCpuPct));
            ok &= RunProcessHidden("powercfg.exe", string.Format("/setdcvalueindex SCHEME_CURRENT {0} {1} {2}", SUB_PROCESSOR, PROCTHROTTLEMAX, p.MaxCpuPct));
            ok &= RunProcessHidden("powercfg.exe", "/setactive SCHEME_CURRENT");

            message = ok
                ? L.F("msg_mode_ok", p.LabelTh, p.MaxCpuPct)
                : L.T("msg_mode_err");
            return ok;
        }
    }

    public static class StartupManager
    {
        private const string TaskName = "NitroLiteCompanionAutoStart";

        public static bool IsEnabled()
        {
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo();
                psi.FileName = "schtasks.exe";
                psi.Arguments = "/Query /TN \"" + TaskName + "\"";
                psi.UseShellExecute = false;
                psi.CreateNoWindow = true;
                using (Process p = Process.Start(psi))
                {
                    p.WaitForExit(3000);
                    return p.ExitCode == 0;
                }
            }
            catch
            {
                return false;
            }
        }

        public static bool SetEnabled(bool enable, out string message)
        {
            try
            {
                string exePath = Process.GetCurrentProcess().MainModule.FileName;
                string args = enable
                    ? string.Format("/Create /F /RL HIGHEST /SC ONLOGON /TN \"{0}\" /TR \"\\\"{1}\\\" --minimized\"", TaskName, exePath)
                    : string.Format("/Delete /F /TN \"{0}\"", TaskName);

                ProcessStartInfo psi = new ProcessStartInfo();
                psi.FileName = "schtasks.exe";
                psi.Arguments = args;
                psi.UseShellExecute = false;
                psi.CreateNoWindow = true;
                psi.RedirectStandardError = true;
                using (Process p = Process.Start(psi))
                {
                    p.WaitForExit(5000);
                    if (p.ExitCode == 0)
                    {
                        message = enable
                            ? L.T("msg_startup_on")
                            : L.T("msg_startup_off");
                        return true;
                    }
                    message = "ตั้งค่า Startup ไม่สำเร็จ";
                    return false;
                }
            }
            catch (Exception ex)
            {
                message = "Startup Error: " + ex.Message;
                return false;
            }
        }
    }

    public static class GpuPreferenceController
    {
        private const string RegSubKey = @"Software\Microsoft\DirectX\UserGpuPreferences";

        // 0 = Auto (Windows decides), 1 = Power Saving (Intel UHD), 2 = High Performance (RTX 3050)
        public static int GetPreference(string fullExePath)
        {
            if (string.IsNullOrWhiteSpace(fullExePath)) return 0;
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(RegSubKey, false))
                {
                    if (key == null) return 0;
                    object val = key.GetValue(fullExePath);
                    if (val == null) return 0;
                    string s = val.ToString();
                    if (s.IndexOf("GpuPreference=1", StringComparison.OrdinalIgnoreCase) >= 0) return 1;
                    if (s.IndexOf("GpuPreference=2", StringComparison.OrdinalIgnoreCase) >= 0) return 2;
                    return 0;
                }
            }
            catch
            {
                return 0;
            }
        }

        public static bool SetPreference(string fullExePath, int pref, out string message)
        {
            if (string.IsNullOrWhiteSpace(fullExePath))
            {
                message = "ยังไม่มีที่อยู่ไฟล์ .exe ของเกมนี้";
                return false;
            }
            try
            {
                using (RegistryKey key = Registry.CurrentUser.CreateSubKey(RegSubKey))
                {
                    if (key == null)
                    {
                        message = "เปิด Registry ไม่ได้";
                        return false;
                    }
                    if (pref == 0)
                    {
                        key.DeleteValue(fullExePath, false);
                        message = L.T("msg_gpu_auto");
                    }
                    else
                    {
                        key.SetValue(fullExePath, string.Format("GpuPreference={0};", pref), RegistryValueKind.String);
                        string gpuName = (pref == 1) ? L.T("gpu_igpu") : L.T("gpu_dgpu");
                        message = L.F("msg_gpu_set", gpuName);
                    }
                    return true;
                }
            }
            catch (Exception ex)
            {
                message = "ตั้งค่าการ์ดจอไม่สำเร็จ: " + ex.Message;
                return false;
            }
        }

        public static string FindRobloxExePath()
        {
            try
            {
                string localApp = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                string versionsDir = Path.Combine(localApp, "Roblox", "Versions");
                if (!Directory.Exists(versionsDir)) return "";

                string newestPath = "";
                DateTime newestTime = DateTime.MinValue;
                foreach (string sub in Directory.GetDirectories(versionsDir))
                {
                    string candidate = Path.Combine(sub, "RobloxPlayerBeta.exe");
                    if (File.Exists(candidate))
                    {
                        DateTime wt = File.GetLastWriteTimeUtc(candidate);
                        if (wt > newestTime)
                        {
                            newestTime = wt;
                            newestPath = candidate;
                        }
                    }
                }
                return newestPath;
            }
            catch
            {
                return "";
            }
        }

        public static string TryResolveRunningExePath(string exeName)
        {
            if (string.IsNullOrWhiteSpace(exeName)) return "";
            string target = Path.GetFileNameWithoutExtension(exeName);
            foreach (Process proc in Process.GetProcessesByName(target))
            {
                try
                {
                    return proc.MainModule.FileName;
                }
                catch { }
                finally
                {
                    proc.Dispose();
                }
            }
            if (exeName.Equals("RobloxPlayerBeta.exe", StringComparison.OrdinalIgnoreCase))
            {
                return FindRobloxExePath();
            }
            return "";
        }
    }

    public class ThermalSnapshot
    {
        public int? CpuTemp;
        public int? GpuTemp;
        public int? SysTemp;
    }

    public class BatterySnapshot
    {
        public int? Percent;
        public bool PluggedIn;
        public bool? Limit80Enabled;
        public bool LimitSupported;
    }

    public class AcerWmiController
    {
        private ManagementObject _gamingObj;
        private ManagementObject _batteryObj;

        public bool IsAdmin { get; private set; }

        public AcerWmiController()
        {
            IsAdmin = CheckIsAdmin();
            Connect();
        }

        private static bool CheckIsAdmin()
        {
            try
            {
                WindowsIdentity id = WindowsIdentity.GetCurrent();
                WindowsPrincipal pr = new WindowsPrincipal(id);
                return pr.IsInRole(WindowsBuiltInRole.Administrator);
            }
            catch
            {
                return false;
            }
        }

        public void Connect()
        {
            if (!IsAdmin) return;
            try
            {
                ManagementScope scope = new ManagementScope(@"\\.\root\wmi");
                scope.Connect();

                using (ManagementObjectSearcher s1 = new ManagementObjectSearcher(scope, new ObjectQuery("SELECT * FROM AcerGamingFunction")))
                {
                    foreach (ManagementObject obj in s1.Get())
                    {
                        _gamingObj = obj;
                        break;
                    }
                }

                using (ManagementObjectSearcher s2 = new ManagementObjectSearcher(scope, new ObjectQuery("SELECT * FROM BatteryControl")))
                {
                    foreach (ManagementObject obj in s2.Get())
                    {
                        _batteryObj = obj;
                        break;
                    }
                }
            }
            catch { }
        }

        private int? ReadSysInfoTemp(uint inputCode)
        {
            if (_gamingObj == null) return null;
            try
            {
                ManagementBaseObject inParams = _gamingObj.GetMethodParameters("GetGamingSysInfo");
                inParams["gmInput"] = inputCode;
                ManagementBaseObject outParams = _gamingObj.InvokeMethod("GetGamingSysInfo", inParams, null);
                if (outParams == null || outParams["gmOutput"] == null) return null;

                ulong raw = Convert.ToUInt64(outParams["gmOutput"]);
                byte[] bytes = BitConverter.GetBytes(raw);
                byte status = bytes[0];
                byte val = bytes[1];
                if (status == 0 && val >= 5 && val <= 125)
                {
                    return (int)val;
                }
                return null;
            }
            catch
            {
                return null;
            }
        }

        public ThermalSnapshot ReadThermals()
        {
            ThermalSnapshot snap = new ThermalSnapshot();
            snap.CpuTemp = ReadSysInfoTemp(0x0101);
            snap.SysTemp = ReadSysInfoTemp(0x0301);
            snap.GpuTemp = ReadSysInfoTemp(0x0A01);
            return snap;
        }

        public BatterySnapshot ReadBattery()
        {
            BatterySnapshot snap = new BatterySnapshot();
            try
            {
                PowerStatus ps = SystemInformation.PowerStatus;
                if (ps.BatteryLifePercent <= 1.0f)
                {
                    snap.Percent = (int)Math.Round(ps.BatteryLifePercent * 100.0f);
                }
                snap.PluggedIn = (ps.PowerLineStatus == PowerLineStatus.Online);
            }
            catch { }

            if (_batteryObj != null)
            {
                try
                {
                    ManagementBaseObject inParams = _batteryObj.GetMethodParameters("GetBatteryHealthControlStatus");
                    inParams["uBatteryNo"] = (byte)1;
                    inParams["uFunctionQuery"] = (byte)1;
                    inParams["uReserved"] = new byte[] { 0, 0 };
                    ManagementBaseObject outParams = _batteryObj.InvokeMethod("GetBatteryHealthControlStatus", inParams, null);
                    if (outParams != null && outParams["uFunctionStatus"] != null)
                    {
                        byte[] statusArr = (byte[])outParams["uFunctionStatus"];
                        if (statusArr.Length > 0)
                        {
                            snap.LimitSupported = true;
                            snap.Limit80Enabled = ((statusArr[0] & 0x01) != 0);
                        }
                    }
                }
                catch { }
            }
            return snap;
        }

        public bool SetBatteryLimit80(bool enable, out string message)
        {
            if (_batteryObj == null)
            {
                message = "ไม่พบ BatteryControl WMI";
                return false;
            }
            try
            {
                ManagementBaseObject inParams = _batteryObj.GetMethodParameters("SetBatteryHealthControl");
                inParams["uBatteryNo"] = (byte)1;
                inParams["uFunctionMask"] = (byte)1;
                inParams["uFunctionStatus"] = enable ? (byte)1 : (byte)0;
                inParams["uReservedIn"] = new byte[5];
                ManagementBaseObject outParams = _batteryObj.InvokeMethod("SetBatteryHealthControl", inParams, null);
                ushort ret = (outParams != null && outParams["uReturn"] != null)
                    ? Convert.ToUInt16(outParams["uReturn"])
                    : (ushort)0;

                if (ret == 0)
                {
                    message = enable ? L.T("msg_batt_on") : L.T("msg_batt_off");
                    return true;
                }
                message = string.Format("BIOS คืนค่ารหัส {0}", ret);
                return false;
            }
            catch (Exception ex)
            {
                message = "สั่งงานไม่สำเร็จ: " + ex.Message;
                return false;
            }
        }
    }

    public class GameWatcher
    {
        private string _activeExe;
        private string _activeName;
        private string _restoreMode;
        private bool _manualOverride;

        public void NotifyManualModeChange()
        {
            if (_activeExe != null) _manualOverride = true;
        }

        public void Check(List<GameRule> rules, bool enabled, string currentMode, out string modeToApply, out string bannerText)
        {
            modeToApply = null;
            bannerText = null;

            if (!enabled || rules == null || rules.Count == 0)
            {
                _activeExe = null;
                _activeName = null;
                _restoreMode = null;
                _manualOverride = false;
                return;
            }

            HashSet<string> running = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (Process proc in Process.GetProcesses())
            {
                try
                {
                    running.Add(proc.ProcessName + ".exe");
                }
                catch { }
                finally
                {
                    proc.Dispose();
                }
            }

            GameRule matched = null;
            foreach (GameRule r in rules)
            {
                if (r != null && !string.IsNullOrWhiteSpace(r.Exe) && running.Contains(r.Exe.Trim()))
                {
                    matched = r;
                    break;
                }
            }

            if (matched != null)
            {
                string exeLower = matched.Exe.Trim().ToLowerInvariant();
                string displayName = string.IsNullOrWhiteSpace(matched.Name) ? matched.Exe : matched.Name;
                string targetMode = string.IsNullOrWhiteSpace(matched.Mode) ? "silent" : matched.Mode;

                if (_activeExe != exeLower)
                {
                    if (_activeExe == null) _restoreMode = currentMode;
                    _activeExe = exeLower;
                    _activeName = displayName;
                    _manualOverride = false;
                    modeToApply = targetMode;
                    bannerText = L.F("game_detected", displayName);
                    return;
                }

                bannerText = _manualOverride
                    ? L.F("game_playing_manual", displayName)
                    : L.F("game_playing", displayName);
                return;
            }

            if (_activeExe != null)
            {
                string prev = _restoreMode;
                _activeExe = null;
                _activeName = null;
                _restoreMode = null;
                _manualOverride = false;
                if (!string.IsNullOrEmpty(prev) && prev != currentMode)
                {
                    modeToApply = prev;
                }
            }
        }

        public static List<string> ListRunningUserExes()
        {
            HashSet<string> ignored = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "Idle.exe", "System.exe", "Registry.exe", "smss.exe", "csrss.exe",
                "wininit.exe", "services.exe", "lsass.exe", "svchost.exe", "fontdrvhost.exe",
                "dwm.exe", "conhost.exe", "sihost.exe", "taskhostw.exe", "explorer.exe",
                "ctfmon.exe", "RuntimeBroker.exe", "SearchHost.exe", "StartMenuExperienceHost.exe",
                "ShellExperienceHost.exe", "TextInputHost.exe", "dllhost.exe", "audiodg.exe",
                "MsMpEng.exe", "SecurityHealthService.exe", "NitroLiteCompanion.exe", "NitroLiteCompanion_v2.exe"
            };
            HashSet<string> set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (Process proc in Process.GetProcesses())
            {
                try
                {
                    string exe = proc.ProcessName + ".exe";
                    if (!ignored.Contains(exe)) set.Add(exe);
                }
                catch { }
                finally
                {
                    proc.Dispose();
                }
            }
            List<string> list = new List<string>(set);
            list.Sort(StringComparer.OrdinalIgnoreCase);
            return list;
        }
    }
}
