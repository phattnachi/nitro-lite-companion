<div align="center">

# ⚡ Nitro Lite Companion

**Lightweight G-Helper-style companion utility for Acer Nitro Lite 16 (`NL16-71G`)**

*AcerSense / NitroSense lightweight alternative — Quiet Mode, Real-Time Temps, 80% Battery Limit, Game Auto-Switch & GPU Switcher*

[![Latest Release](https://img.shields.io/github/v/release/phattnachi/nitro-lite-companion?style=flat-square&color=4ADE80)](https://github.com/phattnachi/nitro-lite-companion/releases/latest)
[![Downloads](https://img.shields.io/github/downloads/phattnachi/nitro-lite-companion/total?style=flat-square&color=38BDF8)](https://github.com/phattnachi/nitro-lite-companion/releases)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg?style=flat-square)](LICENSE)
[![Platform](https://img.shields.io/badge/Platform-Windows%2011%20x64-0078D6?style=flat-square)](https://github.com/phattnachi/nitro-lite-companion/releases/latest)

<br/>

<img src="assets/preview.png" alt="Nitro Lite Companion UI Preview" width="420"/>

<br/>

**[⬇️ Download Latest `.exe` (Releases)](https://github.com/phattnachi/nitro-lite-companion/releases/latest)**

</div>

---

## Why Nitro Lite Companion?

The **Acer Nitro Lite 16 (`NL16-71G`)** ships with AcerSense instead of full NitroSense, and its fans can ramp up loudly even in light games like **Roblox** or **Minecraft** due to aggressive Intel 13th-Gen CPU Turbo Boost spikes and the RTX 3050 waking up unnecessarily.

**Nitro Lite Companion** solves this with a tiny **~86 KB** native `.NET WPF` single executable — zero bloatware, zero background services, and official Acer WMI hardware integration.

---

## Features / ฟีเจอร์หลัก

- **🌡️ Real-Time Thermal Monitoring:** Live circular arc gauges for **CPU**, **GPU**, and **System** temperatures via `root\wmi:AcerGamingFunction` (`GetGamingSysInfo`), plus a live color-coded CPU temperature badge in the Windows System Tray.
- **🍃 Performance & Quiet Modes:** 1-click switching between **Quiet (เงียบ)**, **Balanced (สมดุล)**, and **Gaming (เกมหนัก)** — controls Windows CPU Turbo Boost (`PERFBOOSTMODE`) and customizable Maximum CPU State (`PROCTHROTTLEMAX`) sliders (`40%–100%`).
- **🔋 80% Battery Charge Limit (Battery Protection):** Toggles Acer's hardware 80% charge limit directly via `root\wmi:BatteryControl` (`GetBatteryHealthControlStatus` / `SetBatteryHealthControl`).
- **🎮 Game Auto-Switch:** Automatically detects running games (e.g., `RobloxPlayerBeta.exe`) and switches to your preferred thermal/quiet mode, then restores your previous mode when the game exits.
- **🖥️ Per-Game GPU Switcher:** Switch individual games between **Auto**, **Intel UHD (Power Saving / Quiet)**, and **NVIDIA RTX 3050 (High Performance)** directly from the **Games** tab.
- **⌨️ Global In-Game Hotkeys:** Switch modes without Alt-Tabbing:
  - `Ctrl + Alt + 1` → **Quiet (เงียบ)**
  - `Ctrl + Alt + 2` → **Balanced (สมดุล)**
  - `Ctrl + Alt + 3` → **Gaming (เกมหนัก)**
- **🚀 Start with Windows:** Optional Task Scheduler integration to launch minimized to System Tray at logon with Admin privileges (no UAC prompt on boot).
- **🌍 Multi-Language Support:** Auto-detects Windows language (**English, Thai, Chinese, Japanese, Korean, Vietnamese, Indonesian, Spanish, Russian**) or switch manually in **Settings**.

---

## Supported Hardware / รุ่นที่รองรับ

- Tested on **Acer Nitro Lite 16 (`Nitro NL16-71G`)** — Intel Core i5-13420H / NVIDIA GeForce RTX 3050 6GB Laptop GPU (BIOS V1.07).
- May work on other Acer Nitro Lite / AcerSense laptops exposing `AcerGamingFunction` and `BatteryControl` in `root\wmi`.

> **Note on Manual Fan Speed (%):** The `NL16-71G` BIOS does not expose manual fan RPM % override (`SetGamingFanSpeed` returns Unsupported). This tool reduces fan noise safely by lowering heat output (disabling CPU Turbo Boost, capping Max CPU State, and letting light games run on Intel UHD Graphics) while leaving BIOS thermal protection 100% intact.

---

## How to Use / วิธีใช้งาน

1. Download `NitroLiteCompanion.exe` from the **[Releases](https://github.com/phattnachi/nitro-lite-companion/releases/latest)** page.
2. Double-click `NitroLiteCompanion.exe` and click **Yes** on the Administrator UAC prompt (required for `root\wmi` hardware access).
3. Click the live temperature icon in the bottom-right **System Tray** anytime to open or hide the panel.

---

## How to Build from Source / วิธีคอมไพล์เอง

No Visual Studio or extra SDK needed — uses the built-in Windows `.NET Framework 4.8` compiler (`csc.exe`):

```powershell
powershell -ExecutionPolicy Bypass -File .\build.ps1
```

---

## Safety / ความปลอดภัย

- Uses only standard Windows APIs (`powercfg`, `UserGpuPreferences`, Task Scheduler) and official Acer WMI methods (`AcerGamingFunction`, `BatteryControl`).
- No kernel drivers, no EC register hacking, no overclocking/overvolting.
- All release `.exe` binaries are compiled transparently from source via GitHub Actions.

## License

MIT License — see [LICENSE](LICENSE).
