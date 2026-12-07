using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Shapes;
using System.Windows.Threading;
using Forms = System.Windows.Forms;
using MediaColor = System.Windows.Media.Color;
using MediaFontFamily = System.Windows.Media.FontFamily;
using WpfPath = System.Windows.Shapes.Path;
using WpfPoint = System.Windows.Point;
using WpfSize = System.Windows.Size;

namespace NitroLiteCompanion
{
    public static class UiHelpers
    {
        public static MediaColor ColorHex(string hex)
        {
            return (MediaColor)System.Windows.Media.ColorConverter.ConvertFromString(hex);
        }

        public static SolidColorBrush BrushHex(string hex)
        {
            return new SolidColorBrush(ColorHex(hex));
        }

        public static string TempColorHex(int? temp)
        {
            if (!temp.HasValue) return "#475569";
            if (temp.Value < 65) return "#4ADE80";
            if (temp.Value < 80) return "#FBBF24";
            return "#F87171";
        }

        public static WpfPath MakeIcon(string pathData, string strokeHex, double size, double strokeThickness)
        {
            return new WpfPath
            {
                Data = Geometry.Parse(pathData),
                Stroke = BrushHex(strokeHex),
                StrokeThickness = strokeThickness,
                StrokeStartLineCap = PenLineCap.Round,
                StrokeEndLineCap = PenLineCap.Round,
                StrokeLineJoin = PenLineJoin.Round,
                Width = size,
                Height = size,
                Stretch = Stretch.Uniform
            };
        }
    }

    public class PillToggle : Border
    {
        private bool _isChecked;
        private MediaColor _accent = UiHelpers.ColorHex("#4ADE80");
        private Ellipse _knob;
        private Canvas _canvas;

        public event EventHandler Toggled;

        public bool IsChecked
        {
            get { return _isChecked; }
            set
            {
                _isChecked = value;
                UpdateVisual();
            }
        }

        public PillToggle(bool initialChecked)
        {
            Width = 44;
            Height = 24;
            CornerRadius = new CornerRadius(12);
            Cursor = System.Windows.Input.Cursors.Hand;

            _canvas = new Canvas { Width = 44, Height = 24 };
            _knob = new Ellipse { Width = 18, Height = 18 };
            Canvas.SetTop(_knob, 3);
            _canvas.Children.Add(_knob);
            Child = _canvas;

            _isChecked = initialChecked;
            UpdateVisual();

            MouseLeftButtonUp += delegate
            {
                if (!IsEnabled) return;
                _isChecked = !_isChecked;
                UpdateVisual();
                if (Toggled != null) Toggled(this, EventArgs.Empty);
            };
        }

        public void SetAccent(string hex)
        {
            _accent = UiHelpers.ColorHex(hex);
            UpdateVisual();
        }

        public void SetEnabledState(bool enabled)
        {
            IsEnabled = enabled;
            Opacity = enabled ? 1.0 : 0.4;
            UpdateVisual();
        }

        private void UpdateVisual()
        {
            if (_isChecked)
            {
                Background = new SolidColorBrush(_accent);
                _knob.Fill = new SolidColorBrush(Colors.White);
                Canvas.SetLeft(_knob, 23);
            }
            else
            {
                Background = UiHelpers.BrushHex("#2E3440");
                _knob.Fill = UiHelpers.BrushHex("#CBD5E1");
                Canvas.SetLeft(_knob, 3);
            }
        }
    }

    public class CircularTempGauge : Border
    {
        private WpfPath _trackPath;
        private WpfPath _arcPath;
        private TextBlock _tempLbl;

        private const double CanvasSize = 104;
        private const double Radius = 44;
        private const double StartAngle = 140;
        private const double SweepMax = 260;

        public CircularTempGauge(string title)
        {
            Background = UiHelpers.BrushHex("#181B22");
            BorderBrush = UiHelpers.BrushHex("#242934");
            BorderThickness = new Thickness(1);
            CornerRadius = new CornerRadius(12);
            Padding = new Thickness(8, 10, 8, 10);

            StackPanel sp = new StackPanel { HorizontalAlignment = System.Windows.HorizontalAlignment.Center };
            sp.Children.Add(new TextBlock
            {
                Text = title,
                FontSize = 11,
                FontWeight = FontWeights.SemiBold,
                Foreground = UiHelpers.BrushHex("#94A3B8"),
                HorizontalAlignment = System.Windows.HorizontalAlignment.Center,
                Margin = new Thickness(0, 0, 0, 4)
            });

            Grid gaugeGrid = new Grid { Width = CanvasSize, Height = CanvasSize };
            Canvas cv = new Canvas { Width = CanvasSize, Height = CanvasSize };

            _trackPath = new WpfPath
            {
                Stroke = UiHelpers.BrushHex("#2A303C"),
                StrokeThickness = 8,
                StrokeStartLineCap = PenLineCap.Round,
                StrokeEndLineCap = PenLineCap.Round,
                Data = BuildArcGeometry(StartAngle, SweepMax)
            };
            _arcPath = new WpfPath
            {
                Stroke = UiHelpers.BrushHex("#4ADE80"),
                StrokeThickness = 8,
                StrokeStartLineCap = PenLineCap.Round,
                StrokeEndLineCap = PenLineCap.Round,
                Data = BuildArcGeometry(StartAngle, 1)
            };

            cv.Children.Add(_trackPath);
            cv.Children.Add(_arcPath);
            gaugeGrid.Children.Add(cv);

            StackPanel centerStack = new StackPanel
            {
                VerticalAlignment = System.Windows.VerticalAlignment.Center,
                HorizontalAlignment = System.Windows.HorizontalAlignment.Center,
                Margin = new Thickness(0, 8, 0, 0)
            };
            _tempLbl = new TextBlock
            {
                Text = "--°",
                FontSize = 24,
                FontWeight = FontWeights.Bold,
                Foreground = UiHelpers.BrushHex("#F8FAFC"),
                HorizontalAlignment = System.Windows.HorizontalAlignment.Center
            };
            TextBlock unitLbl = new TextBlock
            {
                Text = "CELSIUS",
                FontSize = 9,
                FontWeight = FontWeights.SemiBold,
                Foreground = UiHelpers.BrushHex("#94A3B8"),
                HorizontalAlignment = System.Windows.HorizontalAlignment.Center,
                Margin = new Thickness(0, 1, 0, 0)
            };
            centerStack.Children.Add(_tempLbl);
            centerStack.Children.Add(unitLbl);
            gaugeGrid.Children.Add(centerStack);

            sp.Children.Add(gaugeGrid);
            Child = sp;
        }

        public void SetTemperature(int? temp)
        {
            if (!temp.HasValue)
            {
                _tempLbl.Text = "--°";
                _arcPath.Visibility = Visibility.Collapsed;
                return;
            }

            _arcPath.Visibility = Visibility.Visible;
            _tempLbl.Text = temp.Value + "°";
            string hex = UiHelpers.TempColorHex(temp);
            _arcPath.Stroke = UiHelpers.BrushHex(hex);

            double clamped = Math.Max(20, Math.Min(100, temp.Value));
            double pct = (clamped - 20.0) / 80.0;
            double sweep = Math.Max(4.0, pct * SweepMax);
            _arcPath.Data = BuildArcGeometry(StartAngle, sweep);
        }

        private static Geometry BuildArcGeometry(double startDeg, double sweepDeg)
        {
            double cx = CanvasSize / 2.0;
            double cy = CanvasSize / 2.0;
            double startRad = startDeg * Math.PI / 180.0;
            double endRad = (startDeg + sweepDeg) * Math.PI / 180.0;

            WpfPoint p1 = new WpfPoint(cx + Radius * Math.Cos(startRad), cy + Radius * Math.Sin(startRad));
            WpfPoint p2 = new WpfPoint(cx + Radius * Math.Cos(endRad), cy + Radius * Math.Sin(endRad));

            bool isLarge = sweepDeg > 180.0;
            PathFigure fig = new PathFigure { StartPoint = p1, IsClosed = false };
            fig.Segments.Add(new ArcSegment(p2, new WpfSize(Radius, Radius), 0, isLarge, SweepDirection.Clockwise, true));

            PathGeometry geom = new PathGeometry();
            geom.Figures.Add(fig);
            return geom;
        }
    }

    public class AddGameDialog : Window
    {
        public GameRule ResultRule { get; private set; }

        private System.Windows.Controls.ComboBox _runningCombo;
        private System.Windows.Controls.TextBox _exeBox;
        private System.Windows.Controls.TextBox _nameBox;
        private System.Windows.Controls.ComboBox _modeCombo;
        private string _selectedFullPath = "";

        public AddGameDialog()
        {
            Title = L.T("dlg_title");
            Width = 370;
            SizeToContent = SizeToContent.Height;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            ResizeMode = ResizeMode.NoResize;
            Background = UiHelpers.BrushHex("#111317");
            Foreground = UiHelpers.BrushHex("#F8FAFC");
            FontFamily = new MediaFontFamily("Segoe UI Variable Text, Segoe UI");

            StackPanel root = new StackPanel { Margin = new Thickness(18) };

            root.Children.Add(new TextBlock
            {
                Text = L.T("dlg_title"),
                FontSize = 15,
                FontWeight = FontWeights.Bold,
                Foreground = UiHelpers.BrushHex("#F8FAFC"),
                Margin = new Thickness(0, 0, 0, 12)
            });

            root.Children.Add(MakeLabel(L.T("dlg_pick_running")));
            _runningCombo = new System.Windows.Controls.ComboBox { Margin = new Thickness(0, 4, 0, 10), Padding = new Thickness(8, 6, 8, 6) };
            _runningCombo.Items.Add(L.T("dlg_pick_placeholder"));
            foreach (string exe in GameWatcher.ListRunningUserExes())
            {
                _runningCombo.Items.Add(exe);
            }
            _runningCombo.SelectedIndex = 0;
            _runningCombo.SelectionChanged += delegate
            {
                if (_runningCombo.SelectedIndex > 0)
                {
                    string exe = _runningCombo.SelectedItem.ToString();
                    _exeBox.Text = exe;
                    _selectedFullPath = GpuPreferenceController.TryResolveRunningExePath(exe);
                    if (string.IsNullOrWhiteSpace(_nameBox.Text))
                        _nameBox.Text = System.IO.Path.GetFileNameWithoutExtension(exe);
                }
            };
            root.Children.Add(_runningCombo);

            root.Children.Add(MakeLabel(L.T("dlg_exe")));
            DockPanel exeRow = new DockPanel { Margin = new Thickness(0, 4, 0, 10) };
            System.Windows.Controls.Button browseBtn = MakeBtn(L.T("dlg_browse"), "#1E222B", "#F8FAFC");
            browseBtn.Margin = new Thickness(8, 0, 0, 0);
            DockPanel.SetDock(browseBtn, Dock.Right);
            browseBtn.Click += delegate
            {
                Microsoft.Win32.OpenFileDialog ofd = new Microsoft.Win32.OpenFileDialog();
                ofd.Filter = "Executable (*.exe)|*.exe";
                if (ofd.ShowDialog() == true)
                {
                    _selectedFullPath = ofd.FileName;
                    _exeBox.Text = System.IO.Path.GetFileName(ofd.FileName);
                    if (string.IsNullOrWhiteSpace(_nameBox.Text))
                        _nameBox.Text = System.IO.Path.GetFileNameWithoutExtension(ofd.FileName);
                }
            };
            _exeBox = MakeTextBox();
            exeRow.Children.Add(browseBtn);
            exeRow.Children.Add(_exeBox);
            root.Children.Add(exeRow);

            root.Children.Add(MakeLabel(L.T("dlg_name")));
            _nameBox = MakeTextBox();
            _nameBox.Margin = new Thickness(0, 4, 0, 10);
            root.Children.Add(_nameBox);

            root.Children.Add(MakeLabel(L.T("dlg_mode")));
            _modeCombo = new System.Windows.Controls.ComboBox { Margin = new Thickness(0, 4, 0, 16), Padding = new Thickness(8, 6, 8, 6) };
            _modeCombo.Items.Add(new ComboBoxItem { Content = L.T("mode_silent") + " (Quiet)", Tag = "silent" });
            _modeCombo.Items.Add(new ComboBoxItem { Content = L.T("mode_balanced") + " (Balanced)", Tag = "balanced" });
            _modeCombo.Items.Add(new ComboBoxItem { Content = L.T("mode_gaming") + " (Gaming)", Tag = "gaming" });
            _modeCombo.SelectedIndex = 0;
            root.Children.Add(_modeCombo);

            StackPanel btns = new StackPanel { Orientation = System.Windows.Controls.Orientation.Horizontal, HorizontalAlignment = System.Windows.HorizontalAlignment.Right };
            System.Windows.Controls.Button cancelBtn = MakeBtn(L.T("dlg_cancel"), "#1E222B", "#E2E8F0");
            cancelBtn.Click += delegate { DialogResult = false; Close(); };
            System.Windows.Controls.Button saveBtn = MakeBtn(L.T("dlg_save"), "#4ADE80", "#09090B");
            saveBtn.FontWeight = FontWeights.Bold;
            saveBtn.Margin = new Thickness(8, 0, 0, 0);
            saveBtn.Click += delegate
            {
                string exe = (_exeBox.Text ?? "").Trim();
                if (string.IsNullOrEmpty(exe)) return;
                if (!exe.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)) exe += ".exe";
                string name = (_nameBox.Text ?? "").Trim();
                if (string.IsNullOrEmpty(name)) name = System.IO.Path.GetFileNameWithoutExtension(exe);
                ComboBoxItem sel = _modeCombo.SelectedItem as ComboBoxItem;
                string mode = (sel != null && sel.Tag != null) ? sel.Tag.ToString() : "silent";
                string fullPath = _selectedFullPath;
                if (string.IsNullOrEmpty(fullPath))
                {
                    fullPath = GpuPreferenceController.TryResolveRunningExePath(exe);
                }
                ResultRule = new GameRule { Exe = exe, Name = name, Mode = mode, FullPath = fullPath };
                DialogResult = true;
                Close();
            };
            btns.Children.Add(cancelBtn);
            btns.Children.Add(saveBtn);
            root.Children.Add(btns);

            Content = root;
        }

        private static TextBlock MakeLabel(string txt)
        {
            return new TextBlock { Text = txt, FontSize = 12, Foreground = UiHelpers.BrushHex("#94A3B8") };
        }

        private static System.Windows.Controls.TextBox MakeTextBox()
        {
            return new System.Windows.Controls.TextBox
            {
                Background = UiHelpers.BrushHex("#181B22"),
                Foreground = UiHelpers.BrushHex("#F8FAFC"),
                BorderBrush = UiHelpers.BrushHex("#2A303C"),
                CaretBrush = UiHelpers.BrushHex("#F8FAFC"),
                Padding = new Thickness(8, 6, 8, 6),
                FontSize = 13
            };
        }

        private static System.Windows.Controls.Button MakeBtn(string text, string bgHex, string fgHex)
        {
            return new System.Windows.Controls.Button
            {
                Content = text,
                Background = UiHelpers.BrushHex(bgHex),
                Foreground = UiHelpers.BrushHex(fgHex),
                BorderThickness = new Thickness(0),
                Padding = new Thickness(14, 7, 14, 7),
                FontSize = 12,
                Cursor = System.Windows.Input.Cursors.Hand
            };
        }
    }

    public class MainWindow : Window
    {
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern bool DestroyIcon(IntPtr handle);

        [DllImport("user32.dll")]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll")]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        private const int WM_HOTKEY = 0x0312;
        private const uint MOD_ALT = 0x0001;
        private const uint MOD_CONTROL = 0x0002;
        private const uint VK_1 = 0x31;
        private const uint VK_2 = 0x32;
        private const uint VK_3 = 0x33;
        private const int HK_SILENT = 9001;
        private const int HK_BALANCED = 9002;
        private const int HK_GAMING = 9003;

        private const string ICON_BOLT = "M13 2 L4 14 L11 14 L10 22 L20 10 L13 10 Z";
        private const string ICON_LEAF = "M17 8 C8 10 5.9 16.17 3.82 21.34 L5.71 22 L6.66 19.7 C7.14 19.87 7.64 20 8 20 C19 20 22 3 22 3 C21 5 14 5.25 9 6.25 C4 7.25 2 11.5 2 13.5 C2 15.5 3.75 17.25 3.75 17.25";
        private const string ICON_SCALE = "M12 3 V21 M5 7 H19 M5 7 L2 14 H8 Z M19 7 L16 14 H22 Z M8 21 H16";
        private const string ICON_BATTERY = "M2 7 H18 V17 H2 Z M18 10 H21 V14 H18 M10 9 L8 12 H12 L10 15";
        private const string ICON_GAMEPAD = "M6 12 H10 M8 10 V14 M15 13 H15.01 M18 11 H18.01 M4 8 H20 C21.1 8 22 8.9 22 10 V16 C22 17.1 21.1 18 20 18 H4 C2.9 18 2 17.1 2 16 V10 C2 8.9 2.9 8 4 8 Z";
        private const string ICON_GRID = "M3 3 H10 V10 H3 Z M14 3 H21 V10 H14 Z M3 14 H10 V21 H3 Z M14 14 H21 V21 H14 Z";
        private const string ICON_FAN = "M12 12 C12 7 16 4 19 6 C21 8 18 12 12 12 C17 12 20 16 18 19 C16 21 12 18 12 12 C12 17 8 20 5 18 C3 16 6 12 12 12 C7 12 4 8 6 5 C8 3 12 6 12 12 Z";
        private const string ICON_GEAR = "M12 15 A3 3 0 1 0 12 9 A3 3 0 1 0 12 15 Z M19.4 15 A1.65 1.65 0 0 0 19.7 16.8 L19.8 16.9 A2 2 0 1 1 16.9 19.8 L16.8 19.7 A1.65 1.65 0 0 0 15 19.4 A1.65 1.65 0 0 0 14 20.9 V21 A2 2 0 1 1 10 21 V20.9 A1.65 1.65 0 0 0 9 19.4 A1.65 1.65 0 0 0 7.2 19.7 L7.1 19.8 A2 2 0 1 1 4.2 16.9 L4.3 16.8 A1.65 1.65 0 0 0 4.6 15 A1.65 1.65 0 0 0 3.1 14 H3 A2 2 0 1 1 3 10 H3.1 A1.65 1.65 0 0 0 4.6 9 A1.65 1.65 0 0 0 4.3 7.2 L4.2 7.1 A2 2 0 1 1 7.1 4.2 L7.2 4.3 A1.65 1.65 0 0 0 9 4.6 A1.65 1.65 0 0 0 10 3.1 V3 A2 2 0 1 1 14 3 V3.1 A1.65 1.65 0 0 0 15 4.6 A1.65 1.65 0 0 0 16.8 4.3 L16.9 4.2 A2 2 0 1 1 19.8 7.1 L19.7 7.2 A1.65 1.65 0 0 0 19.4 9 A1.65 1.65 0 0 0 20.9 10 H21 A2 2 0 1 1 21 14 H20.9 A1.65 1.65 0 0 0 19.4 15 Z";

        private AppConfig _cfg;
        private AcerWmiController _wmi;
        private GameWatcher _watcher;
        private Forms.NotifyIcon _tray;
        private IntPtr _hwnd = IntPtr.Zero;
        private HwndSource _hwndSource;
        private int? _lastCpuTemp;
        private bool _modalOpen;
        private string _activeTab = "overview";

        private Border _logoBadge;
        private WpfPath _logoIcon;
        private TextBlock _onlineStatusLbl;
        private TextBlock _modeTagLbl;
        private WpfPath _battIcon;
        private Border _battFillBar;
        private WpfPath _gameIcon;

        private CircularTempGauge _cpuGauge;
        private CircularTempGauge _gpuGauge;
        private CircularTempGauge _sysGauge;

        private Dictionary<string, Border> _modeCards = new Dictionary<string, Border>();
        private Dictionary<string, WpfPath> _modeIcons = new Dictionary<string, WpfPath>();
        private Dictionary<string, TextBlock> _modeLabels = new Dictionary<string, TextBlock>();
        private TextBlock _turboValLbl;
        private TextBlock _maxCpuValLbl;

        private TextBlock _battSubLbl;
        private TextBlock _battPctLbl;
        private TextBlock _limitSubLbl;
        private PillToggle _battToggle;
        private Border _battTrack;

        private PillToggle _autoToggle;
        private TextBlock _watcherSubLbl;
        private StackPanel _overviewRulesPanel;
        private StackPanel _gamesTabRulesPanel;

        private PillToggle _startupToggle;
        private PillToggle _hotkeyToggle;

        private Dictionary<string, UIElement> _tabViews = new Dictionary<string, UIElement>();
        private Dictionary<string, WpfPath> _navIcons = new Dictionary<string, WpfPath>();
        private Dictionary<string, TextBlock> _navLabels = new Dictionary<string, TextBlock>();

        private TextBlock _toastLbl;
        private DispatcherTimer _sensorTimer;
        private DispatcherTimer _watcherTimer;

        public MainWindow(bool startMinimized)
        {
            _cfg = ConfigManager.Load();
            L.SetLanguage(_cfg.Language);
            _wmi = new AcerWmiController();
            _watcher = new GameWatcher();

            // Auto-resolve Roblox path if missing
            foreach (GameRule r in _cfg.GameRules)
            {
                if (string.IsNullOrWhiteSpace(r.FullPath) && r.Exe != null &&
                    r.Exe.Equals("RobloxPlayerBeta.exe", StringComparison.OrdinalIgnoreCase))
                {
                    r.FullPath = GpuPreferenceController.FindRobloxExePath();
                }
            }

            Title = "Nitro Lite Companion";
            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            Background = System.Windows.Media.Brushes.Transparent;
            Topmost = true;
            ShowInTaskbar = false;
            Width = 440;
            SizeToContent = SizeToContent.Height;
            FontFamily = new MediaFontFamily("Segoe UI Variable Text, Segoe UI");

            BuildUi();
            SetupTray();

            // Ensure HWND exists even if starting minimized so Global Hotkeys work immediately
            WindowInteropHelper helper = new WindowInteropHelper(this);
            _hwnd = helper.EnsureHandle();
            _hwndSource = HwndSource.FromHwnd(_hwnd);
            if (_hwndSource != null)
            {
                _hwndSource.AddHook(WndProc);
            }
            UpdateHotkeysRegistration();

            ApplyMode(_cfg.Mode, false, false);
            SwitchTab("overview");
            RefreshSensors();

            _sensorTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(2) };
            _sensorTimer.Tick += delegate { RefreshSensors(); };
            _sensorTimer.Start();

            _watcherTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(3) };
            _watcherTimer.Tick += delegate { CheckGames(); };
            _watcherTimer.Start();

            Deactivated += delegate
            {
                if (!_modalOpen) Hide();
            };

            Loaded += delegate { PositionNearTray(); };
        }

        private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (msg == WM_HOTKEY)
            {
                int id = wParam.ToInt32();
                string target = null;
                if (id == HK_SILENT) target = "silent";
                else if (id == HK_BALANCED) target = "balanced";
                else if (id == HK_GAMING) target = "gaming";

                if (target != null)
                {
                    ApplyMode(target, true, true);
                    PowerProfile p = PowerController.GetProfile(target, _cfg);
                    if (!IsVisible && _tray != null)
                    {
                        _tray.ShowBalloonTip(1500, "Nitro Lite Companion",
                            L.F("msg_mode_ok", p.LabelTh, p.MaxCpuPct),
                            Forms.ToolTipIcon.None);
                    }
                    handled = true;
                }
            }
            return IntPtr.Zero;
        }

        private void UpdateHotkeysRegistration()
        {
            if (_hwnd == IntPtr.Zero) return;
            UnregisterHotKey(_hwnd, HK_SILENT);
            UnregisterHotKey(_hwnd, HK_BALANCED);
            UnregisterHotKey(_hwnd, HK_GAMING);

            if (_cfg.HotkeysEnabled)
            {
                RegisterHotKey(_hwnd, HK_SILENT, MOD_CONTROL | MOD_ALT, VK_1);
                RegisterHotKey(_hwnd, HK_BALANCED, MOD_CONTROL | MOD_ALT, VK_2);
                RegisterHotKey(_hwnd, HK_GAMING, MOD_CONTROL | MOD_ALT, VK_3);
            }
        }

        private string GetAccentForMode(string modeKey)
        {
            if (modeKey == "silent") return "#4ADE80";
            if (modeKey == "gaming") return "#F87171";
            return "#38BDF8";
        }

        private string GetTintBgForMode(string modeKey)
        {
            if (modeKey == "silent") return "#142921";
            if (modeKey == "gaming") return "#2B161A";
            return "#142433";
        }

        private void BuildUi()
        {
            Border outerCard = new Border
            {
                Margin = new Thickness(10),
                Background = UiHelpers.BrushHex("#111317"),
                BorderBrush = UiHelpers.BrushHex("#232730"),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(16),
                Effect = new DropShadowEffect
                {
                    BlurRadius = 26,
                    ShadowDepth = 6,
                    Opacity = 0.65,
                    Color = Colors.Black
                }
            };

            DockPanel shell = new DockPanel();

            Border navBar = BuildBottomNavBar();
            DockPanel.SetDock(navBar, Dock.Bottom);
            shell.Children.Add(navBar);

            StackPanel body = new StackPanel { Margin = new Thickness(16, 14, 16, 10) };

            // Header
            DockPanel header = new DockPanel { Margin = new Thickness(0, 0, 0, 10) };
            header.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e)
            {
                if (e.ChangedButton == MouseButton.Left) DragMove();
            };

            Border gearBtn = new Border
            {
                Width = 30,
                Height = 30,
                CornerRadius = new CornerRadius(8),
                Background = System.Windows.Media.Brushes.Transparent,
                Cursor = System.Windows.Input.Cursors.Hand,
                ToolTip = "Settings",
                Child = UiHelpers.MakeIcon(ICON_GEAR, "#94A3B8", 16, 1.8)
            };
            gearBtn.MouseEnter += delegate { gearBtn.Background = UiHelpers.BrushHex("#1E222B"); };
            gearBtn.MouseLeave += delegate { gearBtn.Background = System.Windows.Media.Brushes.Transparent; };
            gearBtn.MouseLeftButtonUp += delegate { SwitchTab(_activeTab == "settings" ? "overview" : "settings"); };
            DockPanel.SetDock(gearBtn, Dock.Right);

            StackPanel brandRow = new StackPanel { Orientation = System.Windows.Controls.Orientation.Horizontal };
            _logoIcon = UiHelpers.MakeIcon(ICON_BOLT, "#4ADE80", 16, 2.0);
            _logoBadge = new Border
            {
                Width = 34,
                Height = 34,
                CornerRadius = new CornerRadius(9),
                Background = UiHelpers.BrushHex("#142921"),
                Margin = new Thickness(0, 0, 10, 0),
                Child = _logoIcon
            };
            StackPanel titleStack = new StackPanel { VerticalAlignment = System.Windows.VerticalAlignment.Center };
            titleStack.Children.Add(new TextBlock
            {
                Text = "NITRO LITE",
                FontSize = 14,
                FontWeight = FontWeights.Bold,
                Foreground = UiHelpers.BrushHex("#F8FAFC")
            });
            titleStack.Children.Add(new TextBlock
            {
                Text = "COMPANION • NL16-71G",
                FontSize = 10,
                Foreground = UiHelpers.BrushHex("#94A3B8")
            });
            brandRow.Children.Add(_logoBadge);
            brandRow.Children.Add(titleStack);

            header.Children.Add(gearBtn);
            header.Children.Add(brandRow);
            body.Children.Add(header);

            Grid tabHost = new Grid();
            UIElement overviewView = BuildOverviewTab();
            UIElement coolingView = BuildCoolingTab();
            UIElement gamesView = BuildGamesTab();
            UIElement settingsView = BuildSettingsTab();

            _tabViews["overview"] = overviewView;
            _tabViews["cooling"] = coolingView;
            _tabViews["games"] = gamesView;
            _tabViews["settings"] = settingsView;

            tabHost.Children.Add(overviewView);
            tabHost.Children.Add(coolingView);
            tabHost.Children.Add(gamesView);
            tabHost.Children.Add(settingsView);
            body.Children.Add(tabHost);

            _toastLbl = new TextBlock
            {
                Text = "",
                FontSize = 11,
                Foreground = UiHelpers.BrushHex("#94A3B8"),
                Margin = new Thickness(2, 6, 2, 0),
                TextWrapping = TextWrapping.Wrap,
                Visibility = Visibility.Collapsed
            };
            body.Children.Add(_toastLbl);

            shell.Children.Add(body);
            outerCard.Child = shell;
            Content = outerCard;

            RebuildRulesLists();
        }

        private UIElement BuildOverviewTab()
        {
            StackPanel sp = new StackPanel();

            DockPanel subLine = new DockPanel { Margin = new Thickness(2, 0, 2, 10) };
            TextBlock liveLbl = new TextBlock
            {
                Text = L.T("live_mon"),
                FontSize = 11,
                Foreground = UiHelpers.BrushHex("#94A3B8")
            };
            DockPanel.SetDock(liveLbl, Dock.Right);
            _onlineStatusLbl = new TextBlock
            {
                Text = "● SYSTEM ONLINE",
                FontSize = 10,
                FontWeight = FontWeights.Bold,
                Foreground = UiHelpers.BrushHex("#4ADE80")
            };
            subLine.Children.Add(liveLbl);
            subLine.Children.Add(_onlineStatusLbl);
            sp.Children.Add(subLine);

            // 3 Circular Arc Gauges
            Grid gaugeGrid = new Grid { Margin = new Thickness(0, 0, 0, 14) };
            gaugeGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            gaugeGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(8) });
            gaugeGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            gaugeGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(8) });
            gaugeGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            _cpuGauge = new CircularTempGauge("CPU");
            _gpuGauge = new CircularTempGauge("GPU");
            _sysGauge = new CircularTempGauge("SYSTEM");
            Grid.SetColumn(_cpuGauge, 0);
            Grid.SetColumn(_gpuGauge, 2);
            Grid.SetColumn(_sysGauge, 4);
            gaugeGrid.Children.Add(_cpuGauge);
            gaugeGrid.Children.Add(_gpuGauge);
            gaugeGrid.Children.Add(_sysGauge);
            sp.Children.Add(gaugeGrid);

            // Performance Mode Header
            DockPanel pmHeader = new DockPanel { Margin = new Thickness(2, 0, 2, 8) };
            _modeTagLbl = new TextBlock
            {
                Text = "QUIET",
                FontSize = 11,
                FontWeight = FontWeights.Bold,
                Foreground = UiHelpers.BrushHex("#4ADE80")
            };
            DockPanel.SetDock(_modeTagLbl, Dock.Right);
            pmHeader.Children.Add(_modeTagLbl);
            pmHeader.Children.Add(new TextBlock
            {
                Text = L.T("perf_mode"),
                FontSize = 13,
                FontWeight = FontWeights.Bold,
                Foreground = UiHelpers.BrushHex("#F8FAFC")
            });
            sp.Children.Add(pmHeader);

            // 3 Mode Cards
            Grid modeGrid = new Grid { Margin = new Thickness(0, 0, 0, 10) };
            modeGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            modeGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(8) });
            modeGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            modeGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(8) });
            modeGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            string[] keys = { "silent", "balanced", "gaming" };
            string[] names = { L.T("mode_silent"), L.T("mode_balanced"), L.T("mode_gaming") };
            string[] iconPaths = { ICON_LEAF, ICON_SCALE, ICON_BOLT };

            for (int i = 0; i < 3; i++)
            {
                string k = keys[i];
                WpfPath icon = UiHelpers.MakeIcon(iconPaths[i], "#94A3B8", 16, 1.8);
                icon.Margin = new Thickness(0, 0, 0, 4);
                TextBlock lbl = new TextBlock
                {
                    Text = names[i],
                    FontSize = 12,
                    FontWeight = FontWeights.SemiBold,
                    HorizontalAlignment = System.Windows.HorizontalAlignment.Center
                };
                StackPanel content = new StackPanel
                {
                    VerticalAlignment = System.Windows.VerticalAlignment.Center,
                    HorizontalAlignment = System.Windows.HorizontalAlignment.Center
                };
                content.Children.Add(icon);
                content.Children.Add(lbl);

                Border btn = new Border
                {
                    Height = 62,
                    CornerRadius = new CornerRadius(10),
                    Cursor = System.Windows.Input.Cursors.Hand,
                    Child = content
                };
                btn.MouseLeftButtonUp += delegate { ApplyMode(k, true, true); };

                Grid.SetColumn(btn, i * 2);
                modeGrid.Children.Add(btn);
                _modeCards[k] = btn;
                _modeIcons[k] = icon;
                _modeLabels[k] = lbl;
            }
            sp.Children.Add(modeGrid);

            // Turbo Boost & Max CPU State Info Card
            Border specCard = MakeCard(12, 10);
            StackPanel specStack = new StackPanel();
            DockPanel r1 = new DockPanel { Margin = new Thickness(0, 0, 0, 6) };
            _turboValLbl = new TextBlock { Text = "Disabled", FontSize = 12, FontWeight = FontWeights.SemiBold, Foreground = UiHelpers.BrushHex("#E2E8F0") };
            DockPanel.SetDock(_turboValLbl, Dock.Right);
            r1.Children.Add(_turboValLbl);
            r1.Children.Add(new TextBlock { Text = L.T("turbo_boost"), FontSize = 12, Foreground = UiHelpers.BrushHex("#94A3B8") });

            DockPanel r2 = new DockPanel();
            _maxCpuValLbl = new TextBlock { Text = "75%", FontSize = 12, FontWeight = FontWeights.SemiBold, Foreground = UiHelpers.BrushHex("#E2E8F0") };
            DockPanel.SetDock(_maxCpuValLbl, Dock.Right);
            r2.Children.Add(_maxCpuValLbl);
            r2.Children.Add(new TextBlock { Text = L.T("max_cpu"), FontSize = 12, Foreground = UiHelpers.BrushHex("#94A3B8") });

            specStack.Children.Add(r1);
            specStack.Children.Add(r2);
            specCard.Child = specStack;
            sp.Children.Add(specCard);

            // Battery Health Card
            Border battCard = MakeCard(14, 12);
            StackPanel bcStack = new StackPanel();

            DockPanel battTop = new DockPanel { Margin = new Thickness(0, 0, 0, 10) };
            _battPctLbl = new TextBlock
            {
                Text = "--%",
                FontSize = 15,
                FontWeight = FontWeights.Bold,
                Foreground = UiHelpers.BrushHex("#F8FAFC"),
                VerticalAlignment = System.Windows.VerticalAlignment.Center
            };
            DockPanel.SetDock(_battPctLbl, Dock.Right);

            StackPanel battLeft = new StackPanel { Orientation = System.Windows.Controls.Orientation.Horizontal };
            _battIcon = UiHelpers.MakeIcon(ICON_BATTERY, "#4ADE80", 16, 1.8);
            _battIcon.Margin = new Thickness(0, 0, 8, 0);
            StackPanel battTitleStack = new StackPanel();
            battTitleStack.Children.Add(new TextBlock { Text = L.T("batt_health"), FontSize = 13, FontWeight = FontWeights.Bold, Foreground = UiHelpers.BrushHex("#F8FAFC") });
            _battSubLbl = new TextBlock { Text = L.T("batt_checking"), FontSize = 11, Foreground = UiHelpers.BrushHex("#94A3B8") };
            battTitleStack.Children.Add(_battSubLbl);
            battLeft.Children.Add(_battIcon);
            battLeft.Children.Add(battTitleStack);

            battTop.Children.Add(_battPctLbl);
            battTop.Children.Add(battLeft);
            bcStack.Children.Add(battTop);

            _battTrack = new Border
            {
                Height = 4,
                CornerRadius = new CornerRadius(2),
                Background = UiHelpers.BrushHex("#2A303C"),
                Margin = new Thickness(0, 0, 0, 12)
            };
            _battFillBar = new Border
            {
                Height = 4,
                CornerRadius = new CornerRadius(2),
                Background = UiHelpers.BrushHex("#4ADE80"),
                HorizontalAlignment = System.Windows.HorizontalAlignment.Left,
                Width = 0
            };
            _battTrack.Child = _battFillBar;
            bcStack.Children.Add(_battTrack);

            bcStack.Children.Add(new Border
            {
                Height = 1,
                Background = UiHelpers.BrushHex("#242934"),
                Margin = new Thickness(0, 0, 0, 10)
            });

            DockPanel protRow = new DockPanel();
            _battToggle = new PillToggle(false);
            _battToggle.VerticalAlignment = System.Windows.VerticalAlignment.Center;
            _battToggle.Toggled += delegate { OnToggleBattery80(); };
            DockPanel.SetDock(_battToggle, Dock.Right);

            StackPanel protTxt = new StackPanel();
            protTxt.Children.Add(new TextBlock { Text = L.T("batt_prot"), FontSize = 12, FontWeight = FontWeights.SemiBold, Foreground = UiHelpers.BrushHex("#F8FAFC") });
            _limitSubLbl = new TextBlock { Text = L.T("batt_limit_off"), FontSize = 11, Foreground = UiHelpers.BrushHex("#94A3B8") };
            protTxt.Children.Add(_limitSubLbl);

            protRow.Children.Add(_battToggle);
            protRow.Children.Add(protTxt);
            bcStack.Children.Add(protRow);
            battCard.Child = bcStack;
            sp.Children.Add(battCard);

            // Game Auto-Switch Card
            Border gameCard = MakeCard(14, 12);
            StackPanel gcStack = new StackPanel();

            DockPanel gcTop = new DockPanel { Margin = new Thickness(0, 0, 0, 10) };
            _autoToggle = new PillToggle(_cfg.AutoSwitch);
            _autoToggle.VerticalAlignment = System.Windows.VerticalAlignment.Center;
            _autoToggle.Toggled += delegate { OnToggleAutoSwitch(); };
            DockPanel.SetDock(_autoToggle, Dock.Right);

            StackPanel gcLeft = new StackPanel { Orientation = System.Windows.Controls.Orientation.Horizontal };
            _gameIcon = UiHelpers.MakeIcon(ICON_GAMEPAD, "#4ADE80", 16, 1.8);
            _gameIcon.Margin = new Thickness(0, 0, 8, 0);
            StackPanel gcTitleStack = new StackPanel();
            gcTitleStack.Children.Add(new TextBlock { Text = L.T("game_auto"), FontSize = 13, FontWeight = FontWeights.Bold, Foreground = UiHelpers.BrushHex("#F8FAFC") });
            _watcherSubLbl = new TextBlock { Text = L.T("game_watching"), FontSize = 11, Foreground = UiHelpers.BrushHex("#94A3B8") };
            gcTitleStack.Children.Add(_watcherSubLbl);
            gcLeft.Children.Add(_gameIcon);
            gcLeft.Children.Add(gcTitleStack);

            gcTop.Children.Add(_autoToggle);
            gcTop.Children.Add(gcLeft);
            gcStack.Children.Add(gcTop);

            _overviewRulesPanel = new StackPanel { Margin = new Thickness(0, 0, 0, 6) };
            gcStack.Children.Add(_overviewRulesPanel);

            Border addBtn = MakeOutlineButton(L.T("add_game"));
            addBtn.MouseLeftButtonUp += delegate { OnAddGame(); };
            gcStack.Children.Add(addBtn);

            gameCard.Child = gcStack;
            sp.Children.Add(gameCard);

            return sp;
        }

        private UIElement BuildCoolingTab()
        {
            StackPanel sp = new StackPanel();
            sp.Children.Add(new TextBlock
            {
                Text = L.T("cooling_title"),
                FontSize = 14,
                FontWeight = FontWeights.Bold,
                Foreground = UiHelpers.BrushHex("#F8FAFC"),
                Margin = new Thickness(2, 0, 2, 10)
            });

            // Custom Max CPU % Sliders Card
            Border sliderCard = MakeCard(14, 12);
            StackPanel slStack = new StackPanel();
            slStack.Children.Add(new TextBlock
            {
                Text = L.T("cooling_sub_title"),
                FontSize = 12,
                FontWeight = FontWeights.Bold,
                Foreground = UiHelpers.BrushHex("#F8FAFC"),
                Margin = new Thickness(0, 0, 0, 4)
            });
            slStack.Children.Add(new TextBlock
            {
                Text = L.T("cooling_sub_desc"),
                FontSize = 11,
                Foreground = UiHelpers.BrushHex("#94A3B8"),
                Margin = new Thickness(0, 0, 0, 10)
            });

            slStack.Children.Add(MakeCpuSliderRow(L.T("mode_silent") + " (Quiet)", "#4ADE80", 40, 95, _cfg.SilentCpuPct, "silent"));
            slStack.Children.Add(MakeCpuSliderRow(L.T("mode_balanced") + " (Balanced)", "#38BDF8", 50, 100, _cfg.BalancedCpuPct, "balanced"));
            slStack.Children.Add(MakeCpuSliderRow(L.T("mode_gaming") + " (Gaming)", "#F87171", 70, 100, _cfg.GamingCpuPct, "gaming"));

            sliderCard.Child = slStack;
            sp.Children.Add(sliderCard);

            // Silent Tips Card
            Border tipCard = MakeCard(14, 12);
            StackPanel tipStack = new StackPanel();
            tipStack.Children.Add(new TextBlock { Text = L.T("cooling_tips_title"), FontSize = 12, FontWeight = FontWeights.Bold, Foreground = UiHelpers.BrushHex("#4ADE80"), Margin = new Thickness(0, 0, 0, 6) });
            tipStack.Children.Add(new TextBlock
            {
                Text = L.T("cooling_tips_body"),
                FontSize = 11,
                Foreground = UiHelpers.BrushHex("#CBD5E1"),
                TextWrapping = TextWrapping.Wrap
            });
            tipCard.Child = tipStack;
            sp.Children.Add(tipCard);

            return sp;
        }

        private UIElement MakeCpuSliderRow(string title, string colorHex, int minVal, int maxVal, int initVal, string modeKey)
        {
            StackPanel box = new StackPanel { Margin = new Thickness(0, 0, 0, 10) };

            DockPanel top = new DockPanel { Margin = new Thickness(0, 0, 0, 4) };
            TextBlock valLbl = new TextBlock
            {
                Text = initVal + "%",
                FontSize = 12,
                FontWeight = FontWeights.Bold,
                Foreground = UiHelpers.BrushHex(colorHex)
            };
            DockPanel.SetDock(valLbl, Dock.Right);
            top.Children.Add(valLbl);
            top.Children.Add(new TextBlock
            {
                Text = title,
                FontSize = 12,
                Foreground = UiHelpers.BrushHex("#E2E8F0")
            });
            box.Children.Add(top);

            Slider sl = new Slider
            {
                Minimum = minVal,
                Maximum = maxVal,
                Value = initVal,
                TickFrequency = 5,
                IsSnapToTickEnabled = true,
                Cursor = System.Windows.Input.Cursors.Hand
            };
            sl.ValueChanged += delegate
            {
                int v = (int)Math.Round(sl.Value);
                valLbl.Text = v + "%";
                if (modeKey == "silent") _cfg.SilentCpuPct = v;
                else if (modeKey == "balanced") _cfg.BalancedCpuPct = v;
                else if (modeKey == "gaming") _cfg.GamingCpuPct = v;
                ConfigManager.Save(_cfg);

                if (_cfg.Mode == modeKey)
                {
                    ApplyMode(modeKey, false, false);
                }
            };
            box.Children.Add(sl);
            return box;
        }

        private UIElement BuildGamesTab()
        {
            StackPanel sp = new StackPanel();
            sp.Children.Add(new TextBlock
            {
                Text = L.T("games_title"),
                FontSize = 14,
                FontWeight = FontWeights.Bold,
                Foreground = UiHelpers.BrushHex("#F8FAFC"),
                Margin = new Thickness(2, 0, 2, 10)
            });

            Border listCard = MakeCard(14, 12);
            StackPanel ls = new StackPanel();
            ls.Children.Add(new TextBlock
            {
                Text = L.T("games_desc"),
                FontSize = 11,
                Foreground = UiHelpers.BrushHex("#94A3B8"),
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 0, 0, 10)
            });

            _gamesTabRulesPanel = new StackPanel();
            ScrollViewer sv = new ScrollViewer
            {
                MaxHeight = 320,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                Content = _gamesTabRulesPanel,
                Margin = new Thickness(0, 0, 0, 10)
            };
            ls.Children.Add(sv);

            Border addBtn = MakeOutlineButton(L.T("add_game"));
            addBtn.MouseLeftButtonUp += delegate { OnAddGame(); };
            ls.Children.Add(addBtn);

            listCard.Child = ls;
            sp.Children.Add(listCard);
            return sp;
        }

        private UIElement BuildSettingsTab()
        {
            StackPanel sp = new StackPanel();
            sp.Children.Add(new TextBlock
            {
                Text = L.T("settings_title"),
                FontSize = 14,
                FontWeight = FontWeights.Bold,
                Foreground = UiHelpers.BrushHex("#F8FAFC"),
                Margin = new Thickness(2, 0, 2, 10)
            });

            // Language Card
            Border langCard = MakeCard(14, 12);
            StackPanel lc = new StackPanel();
            lc.Children.Add(new TextBlock { Text = L.T("lang_title"), FontSize = 12, FontWeight = FontWeights.SemiBold, Foreground = UiHelpers.BrushHex("#F8FAFC") });
            lc.Children.Add(new TextBlock { Text = L.T("lang_desc"), FontSize = 11, Foreground = UiHelpers.BrushHex("#94A3B8"), Margin = new Thickness(0, 1, 0, 8) });
            System.Windows.Controls.ComboBox langCombo = new System.Windows.Controls.ComboBox { Padding = new Thickness(8, 5, 8, 5), FontSize = 12 };
            int selIdx = 0;
            for (int i = 0; i < L.LanguageOptions.Length; i++)
            {
                langCombo.Items.Add(new ComboBoxItem { Content = L.LanguageOptions[i].Value, Tag = L.LanguageOptions[i].Key });
                if (string.Equals(L.LanguageOptions[i].Key, _cfg.Language, StringComparison.OrdinalIgnoreCase))
                    selIdx = i;
            }
            langCombo.SelectedIndex = selIdx;
            langCombo.SelectionChanged += delegate
            {
                ComboBoxItem item = langCombo.SelectedItem as ComboBoxItem;
                if (item != null && item.Tag != null)
                {
                    string chosen = item.Tag.ToString();
                    if (!string.Equals(_cfg.Language, chosen, StringComparison.OrdinalIgnoreCase))
                    {
                        _cfg.Language = chosen;
                        ConfigManager.Save(_cfg);
                        L.SetLanguage(chosen);
                        RebuildAllForLanguage();
                    }
                }
            };
            lc.Children.Add(langCombo);
            langCard.Child = lc;
            sp.Children.Add(langCard);

            // Automation & Hotkeys Card
            Border autoCard = MakeCard(14, 12);
            StackPanel ac = new StackPanel();

            // 1. Start with Windows
            DockPanel startRow = new DockPanel { Margin = new Thickness(0, 0, 0, 12) };
            _startupToggle = new PillToggle(StartupManager.IsEnabled());
            _startupToggle.VerticalAlignment = System.Windows.VerticalAlignment.Center;
            _startupToggle.Toggled += delegate
            {
                bool want = _startupToggle.IsChecked;
                string msg;
                bool ok = StartupManager.SetEnabled(want, out msg);
                ShowToast(ok ? msg : ("⚠ " + msg), !ok);
                if (!ok) _startupToggle.IsChecked = !want;
            };
            DockPanel.SetDock(_startupToggle, Dock.Right);
            StackPanel startTxt = new StackPanel();
            startTxt.Children.Add(new TextBlock { Text = L.T("startup_title"), FontSize = 12, FontWeight = FontWeights.SemiBold, Foreground = UiHelpers.BrushHex("#F8FAFC") });
            startTxt.Children.Add(new TextBlock { Text = L.T("startup_desc"), FontSize = 11, Foreground = UiHelpers.BrushHex("#94A3B8") });
            startRow.Children.Add(_startupToggle);
            startRow.Children.Add(startTxt);
            ac.Children.Add(startRow);

            ac.Children.Add(new Border { Height = 1, Background = UiHelpers.BrushHex("#242934"), Margin = new Thickness(0, 0, 0, 12) });

            // 2. Global Hotkeys
            DockPanel hkRow = new DockPanel();
            _hotkeyToggle = new PillToggle(_cfg.HotkeysEnabled);
            _hotkeyToggle.VerticalAlignment = System.Windows.VerticalAlignment.Center;
            _hotkeyToggle.Toggled += delegate
            {
                _cfg.HotkeysEnabled = _hotkeyToggle.IsChecked;
                ConfigManager.Save(_cfg);
                UpdateHotkeysRegistration();
                ShowToast(_cfg.HotkeysEnabled ? L.T("msg_hk_on") : L.T("msg_hk_off"), false);
            };
            DockPanel.SetDock(_hotkeyToggle, Dock.Right);
            StackPanel hkTxt = new StackPanel();
            hkTxt.Children.Add(new TextBlock { Text = L.T("hotkey_title"), FontSize = 12, FontWeight = FontWeights.SemiBold, Foreground = UiHelpers.BrushHex("#F8FAFC") });
            hkTxt.Children.Add(new TextBlock { Text = L.T("hotkey_desc"), FontSize = 11, Foreground = UiHelpers.BrushHex("#94A3B8") });
            hkRow.Children.Add(_hotkeyToggle);
            hkRow.Children.Add(hkTxt);
            ac.Children.Add(hkRow);

            autoCard.Child = ac;
            sp.Children.Add(autoCard);

            // System Info Card
            Border infoCard = MakeCard(14, 12);
            StackPanel inf = new StackPanel();
            inf.Children.Add(new TextBlock { Text = "Nitro Lite Companion v2.2", FontSize = 13, FontWeight = FontWeights.Bold, Foreground = UiHelpers.BrushHex("#F8FAFC") });
            inf.Children.Add(new TextBlock
            {
                Text = "Model: Acer Nitro NL16-71G\nWMI: AcerGamingFunction + BatteryControl\nEngine: Native .NET WPF (Zero Bloat)",
                FontSize = 11,
                Foreground = UiHelpers.BrushHex("#94A3B8"),
                Margin = new Thickness(0, 4, 0, 0)
            });
            infoCard.Child = inf;
            sp.Children.Add(infoCard);

            // Actions Card
            Border actionsCard = MakeCard(14, 12);
            StackPanel act = new StackPanel();
            Border hideBtn = MakeOutlineButton(L.T("hide_tray"));
            hideBtn.Margin = new Thickness(0, 0, 0, 8);
            hideBtn.MouseLeftButtonUp += delegate { Hide(); };
            act.Children.Add(hideBtn);

            Border exitBtn = new Border
            {
                Background = UiHelpers.BrushHex("#2B161A"),
                BorderBrush = UiHelpers.BrushHex("#7F1D1D"),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(0, 8, 0, 8),
                Cursor = System.Windows.Input.Cursors.Hand,
                Child = new TextBlock
                {
                    Text = L.T("exit_app"),
                    FontSize = 12,
                    FontWeight = FontWeights.SemiBold,
                    Foreground = UiHelpers.BrushHex("#FCA5A5"),
                    HorizontalAlignment = System.Windows.HorizontalAlignment.Center
                }
            };
            exitBtn.MouseLeftButtonUp += delegate { ExitApp(); };
            act.Children.Add(exitBtn);
            actionsCard.Child = act;
            sp.Children.Add(actionsCard);

            return sp;
        }

        private Border BuildBottomNavBar()
        {
            Border bar = new Border
            {
                Background = UiHelpers.BrushHex("#13161C"),
                BorderBrush = UiHelpers.BrushHex("#232730"),
                BorderThickness = new Thickness(0, 1, 0, 0),
                CornerRadius = new CornerRadius(0, 0, 16, 16),
                Padding = new Thickness(8, 8, 8, 8)
            };

            Grid g = new Grid();
            string[] tabKeys = { "overview", "cooling", "games", "settings" };
            string[] tabNames = { L.T("nav_overview"), L.T("nav_cooling"), L.T("nav_games"), L.T("nav_settings") };
            string[] tabIcons = { ICON_GRID, ICON_FAN, ICON_GAMEPAD, ICON_GEAR };

            for (int i = 0; i < 4; i++)
            {
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                string tk = tabKeys[i];

                WpfPath ic = UiHelpers.MakeIcon(tabIcons[i], "#94A3B8", 16, 1.8);
                ic.Margin = new Thickness(0, 0, 0, 3);
                TextBlock lb = new TextBlock
                {
                    Text = tabNames[i],
                    FontSize = 10,
                    FontWeight = FontWeights.SemiBold,
                    Foreground = UiHelpers.BrushHex("#94A3B8"),
                    HorizontalAlignment = System.Windows.HorizontalAlignment.Center
                };
                StackPanel item = new StackPanel
                {
                    HorizontalAlignment = System.Windows.HorizontalAlignment.Center,
                    Cursor = System.Windows.Input.Cursors.Hand,
                    Background = System.Windows.Media.Brushes.Transparent
                };
                item.Children.Add(ic);
                item.Children.Add(lb);
                item.MouseLeftButtonUp += delegate { SwitchTab(tk); };

                Grid.SetColumn(item, i);
                g.Children.Add(item);
                _navIcons[tk] = ic;
                _navLabels[tk] = lb;
            }

            bar.Child = g;
            return bar;
        }

        private void SwitchTab(string tabKey)
        {
            _activeTab = tabKey;
            string accent = GetAccentForMode(_cfg.Mode);
            foreach (KeyValuePair<string, UIElement> kv in _tabViews)
            {
                kv.Value.Visibility = (kv.Key == tabKey) ? Visibility.Visible : Visibility.Collapsed;
            }
            foreach (KeyValuePair<string, WpfPath> kv in _navIcons)
            {
                bool active = (kv.Key == tabKey);
                kv.Value.Stroke = UiHelpers.BrushHex(active ? accent : "#94A3B8");
                _navLabels[kv.Key].Foreground = UiHelpers.BrushHex(active ? accent : "#94A3B8");
            }
            if (IsVisible) PositionNearTray();
        }

        private Border MakeCard(double padX, double padY)
        {
            return new Border
            {
                Background = UiHelpers.BrushHex("#181B22"),
                BorderBrush = UiHelpers.BrushHex("#242934"),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(padX, padY, padX, padY),
                Margin = new Thickness(0, 0, 0, 10)
            };
        }

        private Border MakeOutlineButton(string text)
        {
            Border b = new Border
            {
                Background = UiHelpers.BrushHex("#14171D"),
                BorderBrush = UiHelpers.BrushHex("#2A303C"),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(0, 8, 0, 8),
                Cursor = System.Windows.Input.Cursors.Hand,
                Child = new TextBlock
                {
                    Text = text,
                    FontSize = 12,
                    Foreground = UiHelpers.BrushHex("#E2E8F0"),
                    HorizontalAlignment = System.Windows.HorizontalAlignment.Center
                }
            };
            b.MouseEnter += delegate { b.Background = UiHelpers.BrushHex("#1E222B"); };
            b.MouseLeave += delegate { b.Background = UiHelpers.BrushHex("#14171D"); };
            return b;
        }

        private void ShowToast(string msg, bool isError)
        {
            _toastLbl.Text = msg;
            _toastLbl.Foreground = UiHelpers.BrushHex(isError ? "#F87171" : "#94A3B8");
            _toastLbl.Visibility = string.IsNullOrEmpty(msg) ? Visibility.Collapsed : Visibility.Visible;
        }

        private void RebuildAllForLanguage()
        {
            string prevTab = _activeTab;
            _modeCards.Clear();
            _modeIcons.Clear();
            _modeLabels.Clear();
            _tabViews.Clear();
            _navIcons.Clear();
            _navLabels.Clear();
            BuildUi();
            RebuildTrayMenu();
            ApplyMode(_cfg.Mode, false, false);
            SwitchTab(prevTab);
            RefreshSensors();
        }

        private void RebuildTrayMenu()
        {
            if (_tray == null) return;
            Forms.ContextMenuStrip menu = new Forms.ContextMenuStrip();
            menu.Items.Add(L.T("tray_open"), null, delegate { TogglePopup(); });
            menu.Items.Add(new Forms.ToolStripSeparator());
            menu.Items.Add(L.T("mode_silent") + " (Ctrl+Alt+1)", null, delegate { ApplyMode("silent", true, true); });
            menu.Items.Add(L.T("mode_balanced") + " (Ctrl+Alt+2)", null, delegate { ApplyMode("balanced", true, true); });
            menu.Items.Add(L.T("mode_gaming") + " (Ctrl+Alt+3)", null, delegate { ApplyMode("gaming", true, true); });
            menu.Items.Add(new Forms.ToolStripSeparator());
            menu.Items.Add(L.T("tray_exit"), null, delegate { ExitApp(); });
            _tray.ContextMenuStrip = menu;
        }

        private void SetupTray()
        {
            _tray = new Forms.NotifyIcon();
            _tray.Visible = true;
            _tray.Text = "Nitro Lite Companion";
            UpdateTrayIcon(null, "#4ADE80");
            RebuildTrayMenu();

            _tray.MouseClick += delegate(object sender, Forms.MouseEventArgs e)
            {
                if (e.Button == Forms.MouseButtons.Left) TogglePopup();
            };
        }

        private void UpdateTrayIcon(int? temp, string accentHex)
        {
            string colorHex = temp.HasValue ? UiHelpers.TempColorHex(temp) : accentHex;
            System.Drawing.Color fgColor = ColorTranslator.FromHtml(colorHex);
            System.Drawing.Color bgColor = ColorTranslator.FromHtml("#111317");

            using (Bitmap bmp = new Bitmap(64, 64))
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
                g.Clear(System.Drawing.Color.Transparent);

                using (GraphicsPath path = RoundedRectPath(new System.Drawing.Rectangle(4, 4, 56, 56), 14))
                using (SolidBrush bg = new SolidBrush(bgColor))
                using (System.Drawing.Pen pen = new System.Drawing.Pen(fgColor, 4.5f))
                {
                    g.FillPath(bg, path);
                    g.DrawPath(pen, path);
                }

                string txt = temp.HasValue ? temp.Value.ToString() : "--";
                float fontSize = txt.Length <= 2 ? 24f : 18f;
                using (Font f = new Font("Segoe UI", fontSize, System.Drawing.FontStyle.Bold, GraphicsUnit.Pixel))
                using (SolidBrush fg = new SolidBrush(fgColor))
                using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                {
                    g.DrawString(txt, f, fg, new RectangleF(0, 2, 64, 62), sf);
                }

                IntPtr hIcon = bmp.GetHicon();
                System.Drawing.Icon oldIcon = _tray.Icon;
                using (System.Drawing.Icon tmpIcon = System.Drawing.Icon.FromHandle(hIcon))
                {
                    _tray.Icon = (System.Drawing.Icon)tmpIcon.Clone();
                }
                DestroyIcon(hIcon);
                if (oldIcon != null) oldIcon.Dispose();
            }
        }

        private static GraphicsPath RoundedRectPath(System.Drawing.Rectangle r, int radius)
        {
            int d = radius * 2;
            GraphicsPath path = new GraphicsPath();
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        public void TogglePopup()
        {
            if (IsVisible)
            {
                Hide();
            }
            else
            {
                Show();
                PositionNearTray();
                Activate();
            }
        }

        private void PositionNearTray()
        {
            UpdateLayout();
            Rect work = SystemParameters.WorkArea;
            Left = work.Right - ActualWidth - 6;
            Top = work.Bottom - ActualHeight - 6;
        }

        private void ApplyMode(string modeKey, bool save, bool userInitiated)
        {
            PowerProfile prof = PowerController.GetProfile(modeKey, _cfg);
            string msg;
            bool ok = PowerController.ApplyProfile(prof.Key, _cfg, out msg);

            if (userInitiated) _watcher.NotifyManualModeChange();
            _cfg.Mode = prof.Key;
            if (save) ConfigManager.Save(_cfg);

            string accent = GetAccentForMode(prof.Key);
            string tintBg = GetTintBgForMode(prof.Key);

            _logoBadge.Background = UiHelpers.BrushHex(tintBg);
            _logoIcon.Stroke = UiHelpers.BrushHex(accent);
            _onlineStatusLbl.Foreground = UiHelpers.BrushHex(accent);
            _modeTagLbl.Text = prof.ShortLabel.ToUpperInvariant();
            _modeTagLbl.Foreground = UiHelpers.BrushHex(accent);
            _battIcon.Stroke = UiHelpers.BrushHex(accent);
            _battFillBar.Background = UiHelpers.BrushHex(accent);
            _gameIcon.Stroke = UiHelpers.BrushHex(accent);
            _battToggle.SetAccent(accent);
            _autoToggle.SetAccent(accent);
            if (_startupToggle != null) _startupToggle.SetAccent(accent);
            if (_hotkeyToggle != null) _hotkeyToggle.SetAccent(accent);

            _turboValLbl.Text = (prof.BoostMode == 0) ? L.T("turbo_off") : ((prof.BoostMode == 3) ? L.T("turbo_eff") : L.T("turbo_agg"));
            _maxCpuValLbl.Text = prof.MaxCpuPct + "%";

            foreach (KeyValuePair<string, Border> kv in _modeCards)
            {
                bool active = (kv.Key == prof.Key);
                kv.Value.Background = UiHelpers.BrushHex(active ? tintBg : "#181B22");
                kv.Value.BorderBrush = UiHelpers.BrushHex(active ? accent : "#2A303C");
                kv.Value.BorderThickness = new Thickness(active ? 1.5 : 1);
                _modeIcons[kv.Key].Stroke = UiHelpers.BrushHex(active ? accent : "#94A3B8");
                _modeLabels[kv.Key].Foreground = UiHelpers.BrushHex(active ? accent : "#CBD5E1");
            }

            foreach (KeyValuePair<string, WpfPath> kv in _navIcons)
            {
                bool active = (kv.Key == _activeTab);
                kv.Value.Stroke = UiHelpers.BrushHex(active ? accent : "#94A3B8");
                _navLabels[kv.Key].Foreground = UiHelpers.BrushHex(active ? accent : "#94A3B8");
            }

            UpdateTrayIcon(_lastCpuTemp, accent);
            if (!ok) ShowToast("⚠ " + msg, true);
            else if (userInitiated) ShowToast(msg, false);
        }

        private void RefreshSensors()
        {
            ThermalSnapshot t = _wmi.ReadThermals();
            _lastCpuTemp = t.CpuTemp;

            _cpuGauge.SetTemperature(t.CpuTemp);
            _gpuGauge.SetTemperature(t.GpuTemp);
            _sysGauge.SetTemperature(t.SysTemp);

            string accent = GetAccentForMode(_cfg.Mode);
            UpdateTrayIcon(t.CpuTemp, accent);
            string cpuTxt = t.CpuTemp.HasValue ? (t.CpuTemp.Value + "°C") : "--";
            string gpuTxt = t.GpuTemp.HasValue ? (t.GpuTemp.Value + "°C") : "--";
            PowerProfile prof = PowerController.GetProfile(_cfg.Mode, _cfg);
            _tray.Text = string.Format("Nitro Lite ({0})\nCPU: {1} | GPU: {2}", prof.ShortLabel, cpuTxt, gpuTxt);

            BatterySnapshot b = _wmi.ReadBattery();
            if (b.Percent.HasValue)
            {
                _battPctLbl.Text = b.Percent.Value + "%";
                _battSubLbl.Text = b.PluggedIn ? L.T("batt_plugged") : L.T("batt_on_batt");
                double maxW = _battTrack.ActualWidth > 0 ? _battTrack.ActualWidth : 356;
                _battFillBar.Width = maxW * (Math.Max(0, Math.Min(100, b.Percent.Value)) / 100.0);
            }
            else
            {
                _battPctLbl.Text = "--%";
                _battSubLbl.Text = L.T("batt_none");
            }

            if (b.LimitSupported && b.Limit80Enabled.HasValue)
            {
                _battToggle.SetEnabledState(true);
                _battToggle.IsChecked = b.Limit80Enabled.Value;
                _limitSubLbl.Text = b.Limit80Enabled.Value
                    ? L.T("batt_limit_on")
                    : L.T("batt_limit_off");
            }
            else
            {
                _battToggle.SetEnabledState(false);
                _limitSubLbl.Text = L.T("batt_wmi_err");
            }
        }

        private void OnToggleBattery80()
        {
            bool want = _battToggle.IsChecked;
            string msg;
            bool ok = _wmi.SetBatteryLimit80(want, out msg);
            ShowToast(ok ? msg : ("⚠ " + msg), !ok);
            if (!ok) _battToggle.IsChecked = !want;
            else RefreshSensors();
        }

        private void OnToggleAutoSwitch()
        {
            _cfg.AutoSwitch = _autoToggle.IsChecked;
            ConfigManager.Save(_cfg);
            if (!_cfg.AutoSwitch)
            {
                _watcherSubLbl.Text = L.T("game_off");
                _watcherSubLbl.Foreground = UiHelpers.BrushHex("#94A3B8");
            }
            else
            {
                CheckGames();
            }
        }

        private void CheckGames()
        {
            if (!_cfg.AutoSwitch)
            {
                _watcherSubLbl.Text = L.T("game_off");
                _watcherSubLbl.Foreground = UiHelpers.BrushHex("#94A3B8");
                return;
            }

            string newMode;
            string banner;
            _watcher.Check(_cfg.GameRules, _cfg.AutoSwitch, _cfg.Mode, out newMode, out banner);

            if (!string.IsNullOrEmpty(newMode))
            {
                ApplyMode(newMode, false, false);
                PowerProfile p = PowerController.GetProfile(newMode, _cfg);
                ShowToast(
                    !string.IsNullOrEmpty(banner)
                        ? L.F("msg_auto_switch", banner, p.LabelTh)
                        : L.F("msg_auto_restore", p.LabelTh),
                    false
                );
            }

            if (!string.IsNullOrEmpty(banner))
            {
                _watcherSubLbl.Text = "● " + banner;
                _watcherSubLbl.Foreground = UiHelpers.BrushHex("#4ADE80");
            }
            else
            {
                _watcherSubLbl.Text = L.T("game_watching");
                _watcherSubLbl.Foreground = UiHelpers.BrushHex("#94A3B8");
            }
        }

        private void RebuildRulesLists()
        {
            PopulateOverviewRules();
            PopulateGamesTabRules();
        }

        private void PopulateOverviewRules()
        {
            if (_overviewRulesPanel == null) return;
            _overviewRulesPanel.Children.Clear();
            if (_cfg.GameRules == null || _cfg.GameRules.Count == 0) return;

            int count = Math.Min(2, _cfg.GameRules.Count);
            for (int i = 0; i < count; i++)
            {
                int idx = i;
                GameRule r = _cfg.GameRules[i];
                string accent = GetAccentForMode(r.Mode);
                PowerProfile p = PowerController.GetProfile(r.Mode, _cfg);

                Border row = new Border
                {
                    Background = UiHelpers.BrushHex("#13161C"),
                    BorderBrush = UiHelpers.BrushHex("#242934"),
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(8),
                    Padding = new Thickness(10, 6, 8, 6),
                    Margin = new Thickness(0, 0, 0, 5)
                };

                DockPanel dp = new DockPanel();
                TextBlock del = MakeDeleteBtn(idx);
                DockPanel.SetDock(del, Dock.Right);

                Border badge = new Border
                {
                    Background = UiHelpers.BrushHex(GetTintBgForMode(r.Mode)),
                    BorderBrush = UiHelpers.BrushHex(accent),
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(5),
                    Padding = new Thickness(7, 2, 7, 2),
                    VerticalAlignment = System.Windows.VerticalAlignment.Center,
                    Child = new TextBlock
                    {
                        Text = p.LabelTh,
                        FontSize = 10,
                        FontWeight = FontWeights.Bold,
                        Foreground = UiHelpers.BrushHex(accent)
                    }
                };
                DockPanel.SetDock(badge, Dock.Right);

                TextBlock nameLbl = new TextBlock
                {
                    Text = string.IsNullOrWhiteSpace(r.Name) ? r.Exe : r.Name,
                    ToolTip = r.Exe,
                    FontSize = 12,
                    Foreground = UiHelpers.BrushHex("#E2E8F0"),
                    VerticalAlignment = System.Windows.VerticalAlignment.Center
                };

                dp.Children.Add(del);
                dp.Children.Add(badge);
                dp.Children.Add(nameLbl);
                row.Child = dp;
                _overviewRulesPanel.Children.Add(row);
            }
        }

        private void PopulateGamesTabRules()
        {
            if (_gamesTabRulesPanel == null) return;
            _gamesTabRulesPanel.Children.Clear();

            if (_cfg.GameRules == null || _cfg.GameRules.Count == 0)
            {
                _gamesTabRulesPanel.Children.Add(new TextBlock
                {
                    Text = L.T("no_games"),
                    FontSize = 11,
                    Foreground = UiHelpers.BrushHex("#64748B"),
                    Margin = new Thickness(2, 4, 2, 4)
                });
                return;
            }

            for (int i = 0; i < _cfg.GameRules.Count; i++)
            {
                int idx = i;
                GameRule r = _cfg.GameRules[i];
                string accent = GetAccentForMode(r.Mode);
                PowerProfile p = PowerController.GetProfile(r.Mode, _cfg);

                Border card = new Border
                {
                    Background = UiHelpers.BrushHex("#13161C"),
                    BorderBrush = UiHelpers.BrushHex("#242934"),
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(9),
                    Padding = new Thickness(10, 8, 10, 8),
                    Margin = new Thickness(0, 0, 0, 8)
                };

                StackPanel cs = new StackPanel();

                // Top row: Name + Mode Badge + Delete
                DockPanel top = new DockPanel { Margin = new Thickness(0, 0, 0, 6) };
                TextBlock del = MakeDeleteBtn(idx);
                DockPanel.SetDock(del, Dock.Right);

                Border badge = new Border
                {
                    Background = UiHelpers.BrushHex(GetTintBgForMode(r.Mode)),
                    BorderBrush = UiHelpers.BrushHex(accent),
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(5),
                    Padding = new Thickness(7, 2, 7, 2),
                    VerticalAlignment = System.Windows.VerticalAlignment.Center,
                    Child = new TextBlock
                    {
                        Text = p.LabelTh,
                        FontSize = 10,
                        FontWeight = FontWeights.Bold,
                        Foreground = UiHelpers.BrushHex(accent)
                    }
                };
                DockPanel.SetDock(badge, Dock.Right);

                TextBlock nameLbl = new TextBlock
                {
                    Text = string.IsNullOrWhiteSpace(r.Name) ? r.Exe : r.Name,
                    ToolTip = string.IsNullOrEmpty(r.FullPath) ? r.Exe : r.FullPath,
                    FontSize = 12,
                    FontWeight = FontWeights.SemiBold,
                    Foreground = UiHelpers.BrushHex("#F8FAFC"),
                    VerticalAlignment = System.Windows.VerticalAlignment.Center
                };
                top.Children.Add(del);
                top.Children.Add(badge);
                top.Children.Add(nameLbl);
                cs.Children.Add(top);

                // GPU Selector Row
                string resolvedPath = r.FullPath;
                if (string.IsNullOrWhiteSpace(resolvedPath))
                {
                    resolvedPath = GpuPreferenceController.TryResolveRunningExePath(r.Exe);
                    if (!string.IsNullOrWhiteSpace(resolvedPath))
                    {
                        r.FullPath = resolvedPath;
                        ConfigManager.Save(_cfg);
                    }
                }

                if (!string.IsNullOrWhiteSpace(resolvedPath))
                {
                    int curPref = GpuPreferenceController.GetPreference(resolvedPath);
                    Grid gpuGrid = new Grid();
                    gpuGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                    gpuGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(5) });
                    gpuGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                    gpuGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(5) });
                    gpuGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

                    string[] gpuLabels = { L.T("gpu_auto"), L.T("gpu_igpu"), L.T("gpu_dgpu") };
                    string[] gpuColors = { "#94A3B8", "#4ADE80", "#F87171" };
                    for (int gIdx = 0; gIdx < 3; gIdx++)
                    {
                        int prefVal = gIdx;
                        bool active = (curPref == prefVal);
                        Border gb = new Border
                        {
                            Background = UiHelpers.BrushHex(active ? "#1E293B" : "#181B22"),
                            BorderBrush = UiHelpers.BrushHex(active ? gpuColors[gIdx] : "#2A303C"),
                            BorderThickness = new Thickness(active ? 1.2 : 1),
                            CornerRadius = new CornerRadius(6),
                            Padding = new Thickness(4, 4, 4, 4),
                            Cursor = System.Windows.Input.Cursors.Hand,
                            Child = new TextBlock
                            {
                                Text = gpuLabels[gIdx],
                                FontSize = 10,
                                FontWeight = active ? FontWeights.Bold : FontWeights.Normal,
                                Foreground = UiHelpers.BrushHex(active ? gpuColors[gIdx] : "#94A3B8"),
                                HorizontalAlignment = System.Windows.HorizontalAlignment.Center
                            }
                        };
                        gb.MouseLeftButtonUp += delegate
                        {
                            string msg;
                            bool ok = GpuPreferenceController.SetPreference(resolvedPath, prefVal, out msg);
                            ShowToast(ok ? msg : ("⚠ " + msg), !ok);
                            PopulateGamesTabRules();
                        };
                        Grid.SetColumn(gb, gIdx * 2);
                        gpuGrid.Children.Add(gb);
                    }
                    cs.Children.Add(gpuGrid);
                }
                else
                {
                    Border pickPathBtn = new Border
                    {
                        Background = UiHelpers.BrushHex("#181B22"),
                        BorderBrush = UiHelpers.BrushHex("#2A303C"),
                        BorderThickness = new Thickness(1),
                        CornerRadius = new CornerRadius(6),
                        Padding = new Thickness(6, 4, 6, 4),
                        Cursor = System.Windows.Input.Cursors.Hand,
                        Child = new TextBlock
                        {
                            Text = L.T("pick_exe_gpu"),
                            FontSize = 10,
                            Foreground = UiHelpers.BrushHex("#94A3B8"),
                            HorizontalAlignment = System.Windows.HorizontalAlignment.Center
                        }
                    };
                    pickPathBtn.MouseLeftButtonUp += delegate
                    {
                        _modalOpen = true;
                        Microsoft.Win32.OpenFileDialog ofd = new Microsoft.Win32.OpenFileDialog();
                        ofd.Filter = "Executable (*.exe)|*.exe";
                        if (ofd.ShowDialog() == true)
                        {
                            r.FullPath = ofd.FileName;
                            ConfigManager.Save(_cfg);
                            PopulateGamesTabRules();
                        }
                        _modalOpen = false;
                        Activate();
                    };
                    cs.Children.Add(pickPathBtn);
                }

                card.Child = cs;
                _gamesTabRulesPanel.Children.Add(card);
            }
        }

        private TextBlock MakeDeleteBtn(int index)
        {
            TextBlock del = new TextBlock
            {
                Text = "×",
                FontSize = 14,
                Foreground = UiHelpers.BrushHex("#94A3B8"),
                Cursor = System.Windows.Input.Cursors.Hand,
                Margin = new Thickness(8, 0, 2, 0),
                VerticalAlignment = System.Windows.VerticalAlignment.Center
            };
            del.MouseEnter += delegate { del.Foreground = UiHelpers.BrushHex("#F87171"); };
            del.MouseLeave += delegate { del.Foreground = UiHelpers.BrushHex("#94A3B8"); };
            del.MouseLeftButtonUp += delegate
            {
                if (index >= 0 && index < _cfg.GameRules.Count)
                {
                    _cfg.GameRules.RemoveAt(index);
                    ConfigManager.Save(_cfg);
                    RebuildRulesLists();
                    ShowToast(L.T("msg_deleted"), false);
                }
            };
            return del;
        }

        private void OnAddGame()
        {
            _modalOpen = true;
            AddGameDialog dlg = new AddGameDialog();
            if (dlg.ShowDialog() == true && dlg.ResultRule != null)
            {
                _cfg.GameRules.Add(dlg.ResultRule);
                ConfigManager.Save(_cfg);
                RebuildRulesLists();
                ShowToast(L.F("msg_added", dlg.ResultRule.Name), false);
            }
            _modalOpen = false;
            PositionNearTray();
            Activate();
        }

        private void ExitApp()
        {
            _sensorTimer.Stop();
            _watcherTimer.Stop();
            if (_hwnd != IntPtr.Zero)
            {
                UnregisterHotKey(_hwnd, HK_SILENT);
                UnregisterHotKey(_hwnd, HK_BALANCED);
                UnregisterHotKey(_hwnd, HK_GAMING);
            }
            if (_tray != null)
            {
                _tray.Visible = false;
                _tray.Dispose();
            }
            System.Windows.Application.Current.Shutdown();
        }
    }
}
