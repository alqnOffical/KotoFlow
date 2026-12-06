using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Forms;
using KotoFlow.App.Native;
using KotoFlow.App.Views;
using KotoFlow.Core.Engines;
using KotoFlow.Core.Models;
using KotoFlow.Core.Services;
using Application = System.Windows.Application;

namespace KotoFlow.App.Services;

public sealed class ImeController : IDisposable
{
    private readonly SettingsStore _settingsStore;
    private readonly UserLexiconStore _userLexicon;
    private readonly TrilingualInputEngine _engine;
    private readonly OfflineGrammarChecker _grammarChecker;
    private readonly LocalAiBridge _aiBridge;

    private readonly FloatingBarWindow _floatingBar;
    private readonly CandidateWindow _candidateWindow;
    private readonly GrammarPopupWindow _grammarPopup;
    private SettingsWindow? _settingsWindow;
    private OnboardingWindow? _onboardingWindow;
    private NotifyIcon? _trayIcon;
    private Icon? _currentTrayIcon;

    private AppSettings _settings;
    private InputMode _currentMode;
    private bool _isPaused;

    private readonly StringBuilder _preedit = new();
    private List<CandidateItem> _candidates = new();
    private int _selectedIndex;
    private int _currentPage;

    private IntPtr _hookHandle = IntPtr.Zero;
    private Win32Interop.LowLevelKeyboardProc? _hookProc;
    private bool _shiftDownAlone;

    public ImeController()
    {
        _settingsStore = new SettingsStore();
        _settings = _settingsStore.Load();
        _userLexicon = new UserLexiconStore();
        _engine = new TrilingualInputEngine(_userLexicon);
        _grammarChecker = new OfflineGrammarChecker();
        _aiBridge = new LocalAiBridge();

        _currentMode = _settings.DefaultMode;

        _floatingBar = new FloatingBarWindow();
        _floatingBar.CycleModeRequested += CycleMode;
        _floatingBar.CycleToneRequested += CycleTone;
        _floatingBar.ToggleBilingualRequested += ToggleBilingual;
        _floatingBar.ToggleMaterialRequested += ToggleMaterial;
        _floatingBar.GrammarCheckRequested += () => _ = TriggerGrammarCheckAsync();
        _floatingBar.OpenSettingsRequested += OpenSettings;
        _floatingBar.PositionChanged += (l, t) =>
        {
            _settings.FloatingBarLeft = l;
            _settings.FloatingBarTop = t;
            _settingsStore.Save(_settings);
        };

        _candidateWindow = new CandidateWindow();
        _candidateWindow.CandidateClicked += idx => CommitCandidateAt(_currentPage * _settings.PageSize + idx);

        _grammarPopup = new GrammarPopupWindow();
        _grammarPopup.ReplaceRequested += replacement => Win32Interop.SendUnicodeText(replacement);
    }

    public void Start()
    {
        SetupTrayIcon();
        _floatingBar.RestorePosition(_settings.FloatingBarLeft, _settings.FloatingBarTop);
        _floatingBar.UpdateState(_currentMode, _settings);
        if (_settings.ShowFloatingBar)
        {
            _floatingBar.Show();
        }

        InstallHook();

        if (!_settings.HasCompletedOnboarding)
        {
            OpenOnboarding();
        }
    }

    private static Icon LoadAppIcon()
    {
        try
        {
            var streamInfo = Application.GetResourceStream(new Uri("pack://application:,,,/Assets/KotoFlow.ico"));
            if (streamInfo?.Stream is not null)
            {
                return new Icon(streamInfo.Stream);
            }
        }
        catch
        {
            // Fallback to default icon
        }
        return SystemIcons.Application;
    }

    private void SetupTrayIcon()
    {
        _trayIcon = new NotifyIcon
        {
            Text = "KotoFlow 言流 · 点击切换中/日/英模式",
            Visible = _settings.ShowTrayIcon
        };
        UpdateTaskbarIcon();

        var menu = new ContextMenuStrip();
        menu.Items.Add("切换输入模式 (Ctrl+Space)", null, (_, _) => CycleMode());
        menu.Items.Add("切换毛玻璃 / 液态玻璃", null, (_, _) => ToggleMaterial());
        var floatItem = new ToolStripMenuItem("显示桌面悬浮胶囊") { Checked = _settings.ShowFloatingBar };
        floatItem.Click += (_, _) =>
        {
            _settings.ShowFloatingBar = !_settings.ShowFloatingBar;
            floatItem.Checked = _settings.ShowFloatingBar;
            _settingsStore.Save(_settings);
            if (_settings.ShowFloatingBar) _floatingBar.Show();
            else _floatingBar.Hide();
        };
        menu.Items.Add(floatItem);
        menu.Items.Add("全选语法纠错 (Ctrl+Shift+G)", null, (_, _) => _ = TriggerGrammarCheckAsync());
        menu.Items.Add("打开设置中心...", null, (_, _) => OpenSettings());
        menu.Items.Add("新手引导向导...", null, (_, _) => OpenOnboarding());
        menu.Items.Add(new ToolStripSeparator());
        var pauseItem = new ToolStripMenuItem("暂停拦截输入");
        pauseItem.Click += (_, _) =>
        {
            _isPaused = !_isPaused;
            pauseItem.Checked = _isPaused;
            ClearComposition();
        };
        menu.Items.Add(pauseItem);
        menu.Items.Add("退出 KotoFlow", null, (_, _) => Application.Current.Shutdown());
        _trayIcon.ContextMenuStrip = menu;
        _trayIcon.MouseClick += (_, e) =>
        {
            if (e.Button == MouseButtons.Left)
            {
                CycleMode();
            }
        };
        _trayIcon.DoubleClick += (_, _) => OpenSettings();
    }

    private void UpdateTaskbarIcon()
    {
        if (_trayIcon is null) return;
        var nextIcon = TaskbarIndicator.CreateModeIcon(_currentMode);
        var prev = _currentTrayIcon;
        _currentTrayIcon = nextIcon;
        _trayIcon.Icon = nextIcon;
        _trayIcon.Text = _currentMode switch
        {
            InputMode.ZhToJa => "KotoFlow：中→日直出（点击切换）",
            InputMode.Chinese => "KotoFlow：中文拼音（点击切换）",
            InputMode.English => "KotoFlow：English（点击切换）",
            InputMode.Japanese => "KotoFlow：日本語ローマ字（点击切换）",
            _ => "KotoFlow"
        };
        prev?.Dispose();
    }

    private void InstallHook()
    {
        _hookProc = HookCallback;
        using var curProc = Process.GetCurrentProcess();
        using var curModule = curProc.MainModule;
        var modHandle = Win32Interop.GetModuleHandle(curModule?.ModuleName);
        _hookHandle = Win32Interop.SetWindowsHookEx(Win32Interop.WH_KEYBOARD_LL, _hookProc, modHandle, 0);
    }

    private IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
    {
        if (nCode < 0)
        {
            return Win32Interop.CallNextHookEx(_hookHandle, nCode, wParam, lParam);
        }

        var kb = Marshal.PtrToStructure<Win32Interop.KBDLLHOOKSTRUCT>(lParam);
        if ((kb.flags & Win32Interop.LLKHF_INJECTED) != 0)
        {
            return Win32Interop.CallNextHookEx(_hookHandle, nCode, wParam, lParam);
        }

        var msg = (int)wParam;
        var vk = (int)kb.vkCode;
        var isKeyDown = msg == Win32Interop.WM_KEYDOWN || msg == Win32Interop.WM_SYSKEYDOWN;
        var isKeyUp = msg == Win32Interop.WM_KEYUP || msg == Win32Interop.WM_SYSKEYUP;

        var ctrlDown = Win32Interop.IsKeyDown(Win32Interop.VK_CONTROL) ||
                       Win32Interop.IsKeyDown(Win32Interop.VK_LCONTROL) ||
                       Win32Interop.IsKeyDown(Win32Interop.VK_RCONTROL);
        var shiftDown = Win32Interop.IsKeyDown(Win32Interop.VK_SHIFT) ||
                        Win32Interop.IsKeyDown(Win32Interop.VK_LSHIFT) ||
                        Win32Interop.IsKeyDown(Win32Interop.VK_RSHIFT);
        var altDown = Win32Interop.IsKeyDown(Win32Interop.VK_MENU);

        if (_settings.ShiftTapCyclesMode && (vk == Win32Interop.VK_LSHIFT || vk == Win32Interop.VK_RSHIFT))
        {
            if (isKeyDown && !ctrlDown && !altDown) _shiftDownAlone = true;
            else if (isKeyUp && _shiftDownAlone)
            {
                _shiftDownAlone = false;
                if (_preedit.Length == 0) Application.Current.Dispatcher.BeginInvoke(CycleMode);
            }
            return Win32Interop.CallNextHookEx(_hookHandle, nCode, wParam, lParam);
        }

        if (isKeyDown && vk != Win32Interop.VK_LSHIFT && vk != Win32Interop.VK_RSHIFT)
        {
            _shiftDownAlone = false;
        }

        if (!isKeyDown) return Win32Interop.CallNextHookEx(_hookHandle, nCode, wParam, lParam);

        // Global Grammar Check: Ctrl + Shift + G
        if (ctrlDown && shiftDown && vk == 'G')
        {
            Application.Current.Dispatcher.BeginInvoke(() => _ = TriggerGrammarCheckAsync());
            return (IntPtr)1;
        }

        // Global Mode Cycle: Ctrl + Space
        if (ctrlDown && !shiftDown && !altDown && vk == Win32Interop.VK_SPACE)
        {
            Application.Current.Dispatcher.BeginInvoke(CycleMode);
            return (IntPtr)1;
        }

        if (_settings.CapsLockSwitchesEnglish && vk == Win32Interop.VK_CAPITAL && !ctrlDown && !altDown)
        {
            Application.Current.Dispatcher.BeginInvoke(() =>
            {
                _currentMode = _currentMode == InputMode.English ? _settings.DefaultMode : InputMode.English;
                ClearComposition();
                _floatingBar.UpdateState(_currentMode, _settings);
                UpdateTaskbarIcon();
            });
            return (IntPtr)1;
        }

        // Do not intercept typing inside our own Onboarding sandbox
        if (_onboardingWindow is { IsActive: true } || _isPaused || ctrlDown || altDown)
        {
            return Win32Interop.CallNextHookEx(_hookHandle, nCode, wParam, lParam);
        }

        if (_currentMode == InputMode.English && _preedit.Length == 0)
        {
            return Win32Interop.CallNextHookEx(_hookHandle, nCode, wParam, lParam);
        }

        if (vk >= 'A' && vk <= 'Z')
        {
            var ch = (char)(shiftDown ? vk : vk + 32);
            Application.Current.Dispatcher.BeginInvoke(() => HandleCharInput(ch));
            return (IntPtr)1;
        }

        if (_preedit.Length > 0)
        {
            if (vk == Win32Interop.VK_BACK) { Application.Current.Dispatcher.BeginInvoke(HandleBackspace); return (IntPtr)1; }
            if (vk == Win32Interop.VK_ESCAPE) { Application.Current.Dispatcher.BeginInvoke(ClearComposition); return (IntPtr)1; }
            if (vk == Win32Interop.VK_SPACE) { Application.Current.Dispatcher.BeginInvoke(() => CommitSelectedOrRaw(false)); return (IntPtr)1; }
            if (vk == Win32Interop.VK_RETURN) { Application.Current.Dispatcher.BeginInvoke(() => CommitSelectedOrRaw(true)); return (IntPtr)1; }
            if (vk >= '1' && vk <= '9')
            {
                var num = vk - '1';
                if (num < _settings.PageSize)
                {
                    Application.Current.Dispatcher.BeginInvoke(() => CommitCandidateAt(_currentPage * _settings.PageSize + num));
                    return (IntPtr)1;
                }
            }
            if (vk == Win32Interop.VK_DOWN || vk == Win32Interop.VK_RIGHT) { Application.Current.Dispatcher.BeginInvoke(() => MoveSelection(1)); return (IntPtr)1; }
            if (vk == Win32Interop.VK_UP || vk == Win32Interop.VK_LEFT) { Application.Current.Dispatcher.BeginInvoke(() => MoveSelection(-1)); return (IntPtr)1; }
            if (vk == Win32Interop.VK_NEXT) { Application.Current.Dispatcher.BeginInvoke(() => ChangePage(1)); return (IntPtr)1; }
            if (vk == Win32Interop.VK_PRIOR) { Application.Current.Dispatcher.BeginInvoke(() => ChangePage(-1)); return (IntPtr)1; }
        }
        else if (_settings.SmartPunctuation && !shiftDown)
        {
            char? punct = vk switch
            {
                0xBE => '.',
                0xBC => ',',
                0xDB => '[',
                0xDD => ']',
                _ => null
            };
            if (punct.HasValue)
            {
                var converted = TrilingualInputEngine.ConvertPunctuation(punct.Value, _currentMode, true);
                if (converted != punct.Value.ToString())
                {
                    Application.Current.Dispatcher.BeginInvoke(() => Win32Interop.SendUnicodeText(converted));
                    return (IntPtr)1;
                }
            }
        }

        return Win32Interop.CallNextHookEx(_hookHandle, nCode, wParam, lParam);
    }

    private void HandleCharInput(char ch)
    {
        _preedit.Append(ch);
        RefreshCandidates();
    }

    private void HandleBackspace()
    {
        if (_preedit.Length > 0) _preedit.Remove(_preedit.Length - 1, 1);
        if (_preedit.Length == 0) ClearComposition();
        else RefreshCandidates();
    }

    private void RefreshCandidates()
    {
        var query = _preedit.ToString();
        _candidates = _engine.Query(query, _currentMode, _settings).ToList();
        _selectedIndex = 0;
        _currentPage = 0;
        RenderCandidateWindow();
    }

    private void RenderCandidateWindow()
    {
        if (_preedit.Length == 0)
        {
            _candidateWindow.Hide();
            return;
        }

        var pageSize = Math.Max(1, _settings.PageSize);
        var totalPages = Math.Max(1, (int)Math.Ceiling(_candidates.Count / (double)pageSize));
        _currentPage = Math.Clamp(_currentPage, 0, totalPages - 1);

        var pageItems = _candidates
            .Skip(_currentPage * pageSize)
            .Take(pageSize)
            .ToList();

        var formattedPreedit = TrilingualInputEngine.FormatPreedit(_preedit.ToString(), _currentMode);
        var anchor = Win32Interop.GetCaretOrCursorScreenPosition();
        _candidateWindow.Render(
            formattedPreedit,
            pageItems,
            _selectedIndex % pageSize,
            _currentPage,
            totalPages,
            _currentMode,
            _settings,
            anchor);
    }

    private void MoveSelection(int delta)
    {
        if (_candidates.Count == 0) return;
        _selectedIndex = (_selectedIndex + delta + _candidates.Count) % _candidates.Count;
        _currentPage = _selectedIndex / Math.Max(1, _settings.PageSize);
        RenderCandidateWindow();
    }

    private void ChangePage(int delta)
    {
        var pageSize = Math.Max(1, _settings.PageSize);
        var totalPages = Math.Max(1, (int)Math.Ceiling(_candidates.Count / (double)pageSize));
        _currentPage = (_currentPage + delta + totalPages) % totalPages;
        _selectedIndex = _currentPage * pageSize;
        RenderCandidateWindow();
    }

    private void CommitSelectedOrRaw(bool preferRawOnEnter)
    {
        if (preferRawOnEnter && _candidates.Count == 0)
        {
            var raw = _preedit.ToString();
            ClearComposition();
            Win32Interop.SendUnicodeText(raw);
            return;
        }

        if (_candidates.Count > 0 && _selectedIndex < _candidates.Count)
        {
            CommitCandidateAt(_selectedIndex);
        }
        else
        {
            var raw = _preedit.ToString();
            ClearComposition();
            Win32Interop.SendUnicodeText(raw);
        }
    }

    private void CommitCandidateAt(int index)
    {
        if (index < 0 || index >= _candidates.Count) return;
        var chosen = _candidates[index];
        var raw = _preedit.ToString();
        _engine.CommitCandidate(raw, chosen);

        // Partial commit support for continuous multi-word typing
        var consumed = chosen.ConsumedLength > 0 ? Math.Min(chosen.ConsumedLength, _preedit.Length) : _preedit.Length;
        _preedit.Remove(0, consumed);

        Win32Interop.SendUnicodeText(chosen.Text);

        if (_preedit.Length > 0)
        {
            RefreshCandidates();
        }
        else
        {
            ClearComposition();
        }
    }

    private void ClearComposition()
    {
        _preedit.Clear();
        _candidates.Clear();
        _selectedIndex = 0;
        _currentPage = 0;
        _candidateWindow.Hide();
    }

    private void CycleMode()
    {
        _currentMode = _currentMode switch
        {
            InputMode.ZhToJa => InputMode.Chinese,
            InputMode.Chinese => InputMode.English,
            InputMode.English => InputMode.Japanese,
            _ => InputMode.ZhToJa
        };
        ClearComposition();
        _floatingBar.UpdateState(_currentMode, _settings);
        UpdateTaskbarIcon();
    }

    private void CycleTone()
    {
        _settings.PreferredTone = _settings.PreferredTone switch
        {
            JapaneseTone.Polite => JapaneseTone.Casual,
            JapaneseTone.Casual => JapaneseTone.Business,
            _ => JapaneseTone.Polite
        };
        _settingsStore.Save(_settings);
        _floatingBar.UpdateState(_currentMode, _settings);
    }

    private void ToggleBilingual()
    {
        _settings.ShowBilingualComparison = !_settings.ShowBilingualComparison;
        _settingsStore.Save(_settings);
        _floatingBar.UpdateState(_currentMode, _settings);
    }

    private void ToggleMaterial()
    {
        _settings.Material = _settings.Material == GlassMaterial.FrostedGlass
            ? GlassMaterial.LiquidGlass
            : GlassMaterial.FrostedGlass;
        _settingsStore.Save(_settings);
        _floatingBar.UpdateState(_currentMode, _settings);
        if (_preedit.Length > 0) RenderCandidateWindow();
    }

    private async Task TriggerGrammarCheckAsync(string? demoText = null)
    {
        var selected = demoText ?? await Win32Interop.CaptureSelectionViaClipboardAsync();
        if (string.IsNullOrWhiteSpace(selected))
        {
            selected = "私は日本語を上手です、昨日学校を行きましたです。";
        }

        var result = _grammarChecker.Check(selected, _settings.PreferredTone);
        var anchor = Win32Interop.GetCaretOrCursorScreenPosition();
        _grammarPopup.ShowResult(result, _settings.PreferredTone, _settings, anchor);

        if (_aiBridge.IsConfigured(_settings))
        {
            var aiText = await _aiBridge.TryCheckGrammarAsync(selected, _settings.PreferredTone, _settings);
            if (!string.IsNullOrWhiteSpace(aiText))
            {
                var updated = result with
                {
                    CorrectedText = aiText,
                    PoliteVersion = _settings.PreferredTone == JapaneseTone.Polite ? aiText : result.PoliteVersion,
                    CasualVersion = _settings.PreferredTone == JapaneseTone.Casual ? aiText : result.CasualVersion,
                    BusinessVersion = _settings.PreferredTone == JapaneseTone.Business ? aiText : result.BusinessVersion,
                    UsedLocalAi = true
                };
                _grammarPopup.ShowResult(updated, _settings.PreferredTone, _settings, anchor);
            }
        }
    }

    private void OpenOnboarding()
    {
        if (_onboardingWindow is { IsVisible: true })
        {
            _onboardingWindow.Activate();
            return;
        }

        _onboardingWindow = new OnboardingWindow(_settings, _engine);
        _onboardingWindow.SettingsUpdated += ApplyUpdatedSettings;
        _onboardingWindow.GrammarDemoRequested += () => _ = TriggerGrammarCheckAsync("私は日本語を上手です、昨日学校を行きましたです。");
        _onboardingWindow.Closed += (_, _) => _onboardingWindow = null;
        _onboardingWindow.Show();
    }

    private void OpenSettings()
    {
        if (_settingsWindow is { IsVisible: true })
        {
            _settingsWindow.Activate();
            return;
        }

        _settingsWindow = new SettingsWindow(_settings, _userLexicon, _aiBridge);
        _settingsWindow.SettingsSaved += ApplyUpdatedSettings;
        _settingsWindow.OpenOnboardingRequested += OpenOnboarding;
        _settingsWindow.Closed += (_, _) => _settingsWindow = null;
        _settingsWindow.Show();
    }

    private void ApplyUpdatedSettings(AppSettings updated)
    {
        _settings = updated;
        _settingsStore.Save(_settings);
        _floatingBar.UpdateState(_currentMode, _settings);
        if (_settings.ShowFloatingBar) _floatingBar.Show();
        else _floatingBar.Hide();
        if (_trayIcon is not null) _trayIcon.Visible = _settings.ShowTrayIcon;
        if (_preedit.Length > 0) RenderCandidateWindow();
    }

    public void Dispose()
    {
        if (_hookHandle != IntPtr.Zero)
        {
            Win32Interop.UnhookWindowsHookEx(_hookHandle);
            _hookHandle = IntPtr.Zero;
        }

        _trayIcon?.Dispose();
        _currentTrayIcon?.Dispose();
        _floatingBar.Close();
        _candidateWindow.Close();
        _grammarPopup.Close();
        _settingsWindow?.Close();
        _onboardingWindow?.Close();
    }
}
