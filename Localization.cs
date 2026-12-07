using System;
using System.Collections.Generic;
using System.Globalization;

namespace NitroLiteCompanion
{
    public static class L
    {
        public static readonly KeyValuePair<string, string>[] LanguageOptions = new KeyValuePair<string, string>[]
        {
            new KeyValuePair<string, string>("auto", "Auto (System Language)"),
            new KeyValuePair<string, string>("en", "English"),
            new KeyValuePair<string, string>("th", "ไทย (Thai)"),
            new KeyValuePair<string, string>("zh", "中文 (Chinese)"),
            new KeyValuePair<string, string>("ja", "日本語 (Japanese)"),
            new KeyValuePair<string, string>("ko", "한국어 (Korean)"),
            new KeyValuePair<string, string>("vi", "Tiếng Việt (Vietnamese)"),
            new KeyValuePair<string, string>("id", "Bahasa Indonesia"),
            new KeyValuePair<string, string>("es", "Español (Spanish)"),
            new KeyValuePair<string, string>("ru", "Русский (Russian)")
        };

        private static string _currentLang = "en";

        public static string CurrentLang { get { return _currentLang; } }

        private static readonly Dictionary<string, Dictionary<string, string>> Dict = BuildDictionaries();

        public static void SetLanguage(string pref)
        {
            string code = (pref ?? "auto").Trim().ToLowerInvariant();
            if (string.IsNullOrEmpty(code) || code == "auto")
            {
                try
                {
                    code = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.ToLowerInvariant();
                }
                catch
                {
                    code = "en";
                }
            }
            if (!Dict.ContainsKey(code)) code = "en";
            _currentLang = code;
        }

        public static string T(string key)
        {
            Dictionary<string, string> table;
            string val;
            if (Dict.TryGetValue(_currentLang, out table) && table.TryGetValue(key, out val))
                return val;
            if (Dict["en"].TryGetValue(key, out val))
                return val;
            return key;
        }

        public static string F(string key, params object[] args)
        {
            return string.Format(T(key), args);
        }

        private static Dictionary<string, Dictionary<string, string>> BuildDictionaries()
        {
            Dictionary<string, Dictionary<string, string>> d = new Dictionary<string, Dictionary<string, string>>();

            // English (default)
            d["en"] = new Dictionary<string, string>
            {
                { "mode_silent", "Quiet" },
                { "mode_balanced", "Balanced" },
                { "mode_gaming", "Gaming" },
                { "perf_mode", "Performance Mode" },
                { "live_mon", "Live monitoring" },
                { "turbo_boost", "Turbo Boost" },
                { "max_cpu", "Maximum CPU State" },
                { "turbo_off", "Disabled" },
                { "turbo_eff", "Efficient" },
                { "turbo_agg", "Aggressive" },
                { "batt_health", "Battery Health" },
                { "batt_plugged", "Plugged in" },
                { "batt_on_batt", "On battery" },
                { "batt_none", "No battery detected" },
                { "batt_checking", "Checking..." },
                { "batt_prot", "Battery Protection" },
                { "batt_limit_off", "Limit charge to 80%" },
                { "batt_limit_on", "Charge limited to 80% (Active)" },
                { "batt_wmi_err", "BatteryControl WMI not available" },
                { "game_auto", "Game Auto-Switch" },
                { "game_watching", "Watching for games" },
                { "game_off", "Auto-switch disabled" },
                { "game_detected", "Detected {0}" },
                { "game_playing", "Playing {0}" },
                { "game_playing_manual", "Playing {0} (Manual)" },
                { "add_game", "+ Add Game Profile" },
                { "no_games", "No game profiles yet" },
                { "nav_overview", "Overview" },
                { "nav_cooling", "Cooling" },
                { "nav_games", "Games" },
                { "nav_settings", "Settings" },
                { "cooling_title", "Cooling & Custom CPU Limits" },
                { "cooling_sub_title", "Custom Max CPU State per Mode" },
                { "cooling_sub_desc", "Lower the percentage to reduce heat and fan noise" },
                { "cooling_tips_title", "Tips for Ultra-Quiet Gaming" },
                { "cooling_tips_body", "• Press Fn + F to switch BIOS thermal mode to Silent\n• In the Games tab, set light games (e.g. Roblox) to Intel UHD to keep RTX 3050 asleep" },
                { "games_title", "Game Profiles & GPU Switcher" },
                { "games_desc", "Auto-switch mode when a game starts, and pick GPU (Intel UHD Quiet / RTX 3050 Performance):" },
                { "gpu_auto", "Auto" },
                { "gpu_igpu", "Intel UHD (Quiet)" },
                { "gpu_dgpu", "RTX 3050 (Max)" },
                { "pick_exe_gpu", "Select .exe path to enable GPU switcher" },
                { "settings_title", "Settings" },
                { "lang_title", "Language / ภาษา" },
                { "lang_desc", "Auto-detects Windows language or choose manually" },
                { "startup_title", "Start with Windows" },
                { "startup_desc", "Starts minimized in Tray • No UAC prompt" },
                { "hotkey_title", "In-Game Hotkeys (Global)" },
                { "hotkey_desc", "Ctrl+Alt+1 Quiet  •  2 Balanced  •  3 Gaming" },
                { "hide_tray", "Minimize to System Tray" },
                { "exit_app", "Exit Application" },
                { "tray_open", "Open Nitro Lite Companion" },
                { "tray_exit", "Exit" },
                { "dlg_title", "Add Auto-Switch Game Rule" },
                { "dlg_pick_running", "Pick from running apps:" },
                { "dlg_pick_placeholder", "-- Select a running app --" },
                { "dlg_exe", "Executable name (.exe):" },
                { "dlg_browse", "Browse..." },
                { "dlg_name", "Display name:" },
                { "dlg_mode", "Switch to mode when opened:" },
                { "dlg_cancel", "Cancel" },
                { "dlg_save", "Save" },
                { "msg_mode_ok", "Switched to {0} (Max CPU {1}%)" },
                { "msg_mode_err", "Failed to apply power settings" },
                { "msg_batt_on", "80% battery charge limit enabled" },
                { "msg_batt_off", "80% battery limit disabled (100%)" },
                { "msg_startup_on", "Start with Windows enabled (no UAC)" },
                { "msg_startup_off", "Start with Windows disabled" },
                { "msg_hk_on", "Global hotkeys Ctrl+Alt+1/2/3 enabled" },
                { "msg_hk_off", "Global hotkeys disabled" },
                { "msg_gpu_auto", "GPU set to Auto (restart game to apply)" },
                { "msg_gpu_set", "GPU set to {0} (restart game to apply)" },
                { "msg_added", "Added {0}" },
                { "msg_deleted", "Removed game profile" },
                { "msg_auto_switch", "Auto: {0} → {1}" },
                { "msg_auto_restore", "Auto: Game closed → {0}" }
            };

            // Thai
            d["th"] = new Dictionary<string, string>
            {
                { "mode_silent", "เงียบ" },
                { "mode_balanced", "สมดุล" },
                { "mode_gaming", "เกมหนัก" },
                { "perf_mode", "โหมดการทำงาน" },
                { "live_mon", "ตรวจวัดสด" },
                { "turbo_boost", "Turbo Boost" },
                { "max_cpu", "ความเร็ว CPU สูงสุด" },
                { "turbo_off", "ปิด (Disabled)" },
                { "turbo_eff", "ประหยัด (Efficient)" },
                { "turbo_agg", "เต็มสูบ (Aggressive)" },
                { "batt_health", "สุขภาพแบตเตอรี่" },
                { "batt_plugged", "เสียบปลั๊กอยู่" },
                { "batt_on_batt", "กำลังใช้แบตเตอรี่" },
                { "batt_none", "ไม่พบแบตเตอรี่" },
                { "batt_checking", "กำลังตรวจสอบ..." },
                { "batt_prot", "ถนอมแบตเตอรี่" },
                { "batt_limit_off", "จำกัดการชาร์จที่ 80%" },
                { "batt_limit_on", "จำกัดการชาร์จที่ 80% (เปิดอยู่)" },
                { "batt_wmi_err", "ไม่พบการเชื่อมต่อ BatteryControl WMI" },
                { "game_auto", "สลับโหมดตามเกมอัตโนมัติ" },
                { "game_watching", "กำลังตรวจจับเกม" },
                { "game_off", "ปิดการตรวจจับเกม" },
                { "game_detected", "ตรวจพบ {0}" },
                { "game_playing", "กำลังเล่น {0}" },
                { "game_playing_manual", "กำลังเล่น {0} (ปรับเอง)" },
                { "add_game", "+ เพิ่มโปรไฟล์เกม" },
                { "no_games", "ยังไม่มีโปรไฟล์เกม" },
                { "nav_overview", "ภาพรวม" },
                { "nav_cooling", "ความเย็น" },
                { "nav_games", "เกม" },
                { "nav_settings", "ตั้งค่า" },
                { "cooling_title", "ความเย็น & ปรับเพดาน CPU" },
                { "cooling_sub_title", "ปรับแต่งความเร็ว CPU สูงสุดแต่ละโหมด" },
                { "cooling_sub_desc", "ลดเปอร์เซ็นต์ลงเพื่อลดความร้อนและเสียงพัดลม" },
                { "cooling_tips_title", "ทริกเสริมให้เครื่องเงียบที่สุด" },
                { "cooling_tips_body", "• กด Fn + F บนคีย์บอร์ดเพื่อเลือกโหมด Silent ของ BIOS ควบคู่กัน\n• ในแท็บ เกม สามารถสลับให้ Roblox ใช้การ์ดจอ Intel UHD เพื่อปิดความร้อนจาก RTX 3050 ได้เลย" },
                { "games_title", "โปรไฟล์เกม & เลือกการ์ดจอ" },
                { "games_desc", "สลับโหมดความเงียบอัตโนมัติ + เลือกการ์ดจอให้แต่ละเกม (Intel UHD เงียบมาก / RTX 3050 แรงสุด):" },
                { "gpu_auto", "อัตโนมัติ" },
                { "gpu_igpu", "Intel UHD (เงียบ)" },
                { "gpu_dgpu", "RTX 3050 (แรง)" },
                { "pick_exe_gpu", "ระบุไฟล์ .exe เพื่อเลือกการ์ดจอ Intel UHD / RTX 3050" },
                { "settings_title", "การตั้งค่า" },
                { "lang_title", "ภาษา (Language)" },
                { "lang_desc", "ตรวจจับตามภาษา Windows อัตโนมัติ หรือเลือกเอง" },
                { "startup_title", "เปิดอัตโนมัติตอนเปิดเครื่อง" },
                { "startup_desc", "พับเก็บลง Tray เอง • ไม่เด้งถาม UAC" },
                { "hotkey_title", "คีย์ลัดสลับโหมดในเกม" },
                { "hotkey_desc", "Ctrl+Alt+1 เงียบ  •  2 สมดุล  •  3 เกมหนัก" },
                { "hide_tray", "พับเก็บลงมุมขวาล่าง (System Tray)" },
                { "exit_app", "ออกจากโปรแกรม" },
                { "tray_open", "เปิด Nitro Lite Companion" },
                { "tray_exit", "ออกจากโปรแกรม" },
                { "dlg_title", "เพิ่มกฎสลับโหมดอัตโนมัติ" },
                { "dlg_pick_running", "เลือกจากโปรแกรมที่กำลังเปิดอยู่:" },
                { "dlg_pick_placeholder", "-- เลือกโปรแกรมที่เปิดอยู่ --" },
                { "dlg_exe", "ชื่อไฟล์เกม (.exe):" },
                { "dlg_browse", "เลือกไฟล์..." },
                { "dlg_name", "ชื่อที่แสดง:" },
                { "dlg_mode", "เมื่อเปิดเกมนี้ ให้สลับเป็นโหมด:" },
                { "dlg_cancel", "ยกเลิก" },
                { "dlg_save", "บันทึก" },
                { "msg_mode_ok", "เปลี่ยนเป็นโหมด {0} (Max CPU {1}%) แล้ว" },
                { "msg_mode_err", "ไม่สามารถปรับค่าพลังงานได้" },
                { "msg_batt_on", "เปิดจำกัดชาร์จ 80% แล้ว" },
                { "msg_batt_off", "ปิดจำกัดชาร์จ 80% (ชาร์จเต็ม 100%) แล้ว" },
                { "msg_startup_on", "เปิดใช้งานอัตโนมัติตอนเปิดคอมแล้ว (ไม่ต้องกด UAC)" },
                { "msg_startup_off", "ปิดการเปิดอัตโนมัติตอนเปิดคอมแล้ว" },
                { "msg_hk_on", "เปิดคีย์ลัด Ctrl+Alt+1/2/3 แล้ว" },
                { "msg_hk_off", "ปิดคีย์ลัดแล้ว" },
                { "msg_gpu_auto", "ตั้งค่าการ์ดจอเป็นอัตโนมัติแล้ว (เปิดเกมใหม่เพื่อใช้ผล)" },
                { "msg_gpu_set", "ตั้งการ์ดจอเป็น {0} แล้ว (เปิดเกมใหม่เพื่อใช้ผล)" },
                { "msg_added", "เพิ่ม {0} แล้ว" },
                { "msg_deleted", "ลบโปรไฟล์เกมแล้ว" },
                { "msg_auto_switch", "อัตโนมัติ: {0} → {1}" },
                { "msg_auto_restore", "อัตโนมัติ: ปิดเกมแล้ว → คืนค่า {0}" }
            };

            // Chinese Simplified
            d["zh"] = new Dictionary<string, string>
            {
                { "mode_silent", "静音" },
                { "mode_balanced", "平衡" },
                { "mode_gaming", "游戏" },
                { "perf_mode", "性能模式" },
                { "live_mon", "实时监控" },
                { "turbo_boost", "睿频加速" },
                { "max_cpu", "最大处理器状态" },
                { "turbo_off", "已禁用" },
                { "turbo_eff", "高效" },
                { "turbo_agg", "全速" },
                { "batt_health", "电池健康" },
                { "batt_plugged", "已接通电源" },
                { "batt_on_batt", "使用电池" },
                { "batt_prot", "电池保护" },
                { "batt_limit_off", "限制充电至 80%" },
                { "batt_limit_on", "已限制充电至 80%" },
                { "game_auto", "游戏自动切换" },
                { "game_watching", "正在检测游戏" },
                { "game_off", "自动切换已关闭" },
                { "add_game", "+ 添加游戏配置" },
                { "nav_overview", "概览" },
                { "nav_cooling", "散热" },
                { "nav_games", "游戏" },
                { "nav_settings", "设置" },
                { "cooling_title", "散热与 CPU 上限" },
                { "games_title", "游戏配置与显卡切换" },
                { "gpu_auto", "自动" },
                { "gpu_igpu", "核显 (静音)" },
                { "gpu_dgpu", "独显 (高性能)" },
                { "settings_title", "设置" },
                { "lang_title", "语言 (Language)" },
                { "startup_title", "开机自启动" },
                { "hotkey_title", "游戏内快捷键" },
                { "hide_tray", "最小化到托盘" },
                { "exit_app", "退出程序" },
                { "dlg_cancel", "取消" },
                { "dlg_save", "保存" }
            };

            // Japanese
            d["ja"] = new Dictionary<string, string>
            {
                { "mode_silent", "静音" },
                { "mode_balanced", "バランス" },
                { "mode_gaming", "ゲーム" },
                { "perf_mode", "パフォーマンスモード" },
                { "live_mon", "リアルタイム監視" },
                { "batt_health", "バッテリー状態" },
                { "batt_plugged", "電源接続中" },
                { "batt_on_batt", "バッテリー駆動" },
                { "batt_prot", "バッテリー保護" },
                { "batt_limit_off", "充電を 80% に制限" },
                { "batt_limit_on", "80% 充電制限 (有効)" },
                { "game_auto", "ゲーム自動切替" },
                { "game_watching", "ゲームを監視中" },
                { "add_game", "+ ゲームを追加" },
                { "nav_overview", "概要" },
                { "nav_cooling", "冷却" },
                { "nav_games", "ゲーム" },
                { "nav_settings", "設定" },
                { "settings_title", "設定" },
                { "lang_title", "言語 (Language)" },
                { "startup_title", "Windows 起動時に自動起動" },
                { "hotkey_title", "ホットキー" },
                { "hide_tray", "トレイに最小化" },
                { "exit_app", "終了" },
                { "dlg_cancel", "キャンセル" },
                { "dlg_save", "保存" }
            };

            // Korean
            d["ko"] = new Dictionary<string, string>
            {
                { "mode_silent", "저소음" },
                { "mode_balanced", "균형" },
                { "mode_gaming", "게이밍" },
                { "perf_mode", "성능 모드" },
                { "live_mon", "실시간 모니터링" },
                { "batt_health", "배터리 상태" },
                { "batt_plugged", "전원 연결됨" },
                { "batt_on_batt", "배터리 사용 중" },
                { "batt_prot", "배터리 보호" },
                { "batt_limit_off", "80% 충전 제한" },
                { "batt_limit_on", "80% 충전 제한 (활성)" },
                { "game_auto", "게임 자동 전환" },
                { "game_watching", "게임 감지 중" },
                { "add_game", "+ 게임 추가" },
                { "nav_overview", "개요" },
                { "nav_cooling", "쿨링" },
                { "nav_games", "게임" },
                { "nav_settings", "설정" },
                { "settings_title", "설정" },
                { "lang_title", "언어 (Language)" },
                { "startup_title", "Windows 시작 시 자동 실행" },
                { "hotkey_title", "단축키" },
                { "hide_tray", "트레이로 최소화" },
                { "exit_app", "종료" },
                { "dlg_cancel", "취소" },
                { "dlg_save", "저장" }
            };

            // Vietnamese
            d["vi"] = new Dictionary<string, string>
            {
                { "mode_silent", "Yên tĩnh" },
                { "mode_balanced", "Cân bằng" },
                { "mode_gaming", "Chơi game" },
                { "perf_mode", "Chế độ hiệu năng" },
                { "live_mon", "Theo dõi trực tiếp" },
                { "batt_health", "Tình trạng pin" },
                { "batt_plugged", "Đang cắm sạc" },
                { "batt_on_batt", "Đang dùng pin" },
                { "batt_prot", "Bảo vệ pin" },
                { "batt_limit_off", "Giới hạn sạc ở 80%" },
                { "batt_limit_on", "Đang giới hạn sạc 80%" },
                { "game_auto", "Tự động chuyển theo game" },
                { "game_watching", "Đang theo dõi game" },
                { "add_game", "+ Thêm game" },
                { "nav_overview", "Tổng quan" },
                { "nav_cooling", "Làm mát" },
                { "nav_games", "Game" },
                { "nav_settings", "Cài đặt" },
                { "settings_title", "Cài đặt" },
                { "lang_title", "Ngôn ngữ (Language)" },
                { "startup_title", "Khởi động cùng Windows" },
                { "hotkey_title", "Phím tắt trong game" },
                { "hide_tray", "Thu nhỏ xuống khay hệ thống" },
                { "exit_app", "Thoát" },
                { "dlg_cancel", "Hủy" },
                { "dlg_save", "Lưu" }
            };

            // Indonesian
            d["id"] = new Dictionary<string, string>
            {
                { "mode_silent", "Senyap" },
                { "mode_balanced", "Seimbang" },
                { "mode_gaming", "Gaming" },
                { "perf_mode", "Mode Performa" },
                { "live_mon", "Pemantauan langsung" },
                { "batt_health", "Kesehatan Baterai" },
                { "batt_plugged", "Terhubung daya" },
                { "batt_on_batt", "Mode baterai" },
                { "batt_prot", "Perlindungan Baterai" },
                { "batt_limit_off", "Batasi pengisian 80%" },
                { "batt_limit_on", "Pengisian dibatasi 80%" },
                { "game_auto", "Auto-Switch Game" },
                { "game_watching", "Memantau game" },
                { "add_game", "+ Tambah Game" },
                { "nav_overview", "Ringkasan" },
                { "nav_cooling", "Pendinginan" },
                { "nav_games", "Game" },
                { "nav_settings", "Pengaturan" },
                { "settings_title", "Pengaturan" },
                { "lang_title", "Bahasa (Language)" },
                { "startup_title", "Jalankan saat Windows mulai" },
                { "hotkey_title", "Pintasan Keyboard" },
                { "hide_tray", "Sembunyikan ke Tray" },
                { "exit_app", "Keluar" },
                { "dlg_cancel", "Batal" },
                { "dlg_save", "Simpan" }
            };

            // Spanish
            d["es"] = new Dictionary<string, string>
            {
                { "mode_silent", "Silencio" },
                { "mode_balanced", "Equilibrado" },
                { "mode_gaming", "Gaming" },
                { "perf_mode", "Modo de rendimiento" },
                { "live_mon", "Monitoreo en vivo" },
                { "batt_health", "Salud de batería" },
                { "batt_plugged", "Conectado" },
                { "batt_on_batt", "Con batería" },
                { "batt_prot", "Protección de batería" },
                { "batt_limit_off", "Limitar carga al 80%" },
                { "batt_limit_on", "Carga limitada al 80%" },
                { "game_auto", "Cambio automático de juego" },
                { "game_watching", "Detectando juegos" },
                { "add_game", "+ Agregar juego" },
                { "nav_overview", "Inicio" },
                { "nav_cooling", "Enfriamiento" },
                { "nav_games", "Juegos" },
                { "nav_settings", "Ajustes" },
                { "settings_title", "Ajustes" },
                { "lang_title", "Idioma (Language)" },
                { "startup_title", "Iniciar con Windows" },
                { "hotkey_title", "Atajos en juego" },
                { "hide_tray", "Minimizar a la bandeja" },
                { "exit_app", "Salir" },
                { "dlg_cancel", "Cancelar" },
                { "dlg_save", "Guardar" }
            };

            // Russian
            d["ru"] = new Dictionary<string, string>
            {
                { "mode_silent", "Тихий" },
                { "mode_balanced", "Баланс" },
                { "mode_gaming", "Игры" },
                { "perf_mode", "Режим питания" },
                { "live_mon", "Мониторинг" },
                { "batt_health", "Батарея" },
                { "batt_plugged", "От сети" },
                { "batt_on_batt", "От батареи" },
                { "batt_prot", "Защита батареи" },
                { "batt_limit_off", "Лимит заряда 80%" },
                { "batt_limit_on", "Лимит 80% активен" },
                { "game_auto", "Авто-переключение игр" },
                { "game_watching", "Поиск игр" },
                { "add_game", "+ Добавить игру" },
                { "nav_overview", "Обзор" },
                { "nav_cooling", "Охлаждение" },
                { "nav_games", "Игры" },
                { "nav_settings", "Настройки" },
                { "settings_title", "Настройки" },
                { "lang_title", "Язык (Language)" },
                { "startup_title", "Автозапуск с Windows" },
                { "hotkey_title", "Горячие клавиши" },
                { "hide_tray", "Свернуть в трей" },
                { "exit_app", "Выход" },
                { "dlg_cancel", "Отмена" },
                { "dlg_save", "Сохранить" }
            };

            return d;
        }
    }
}
