export type LocaleCode = "zh-CN" | "zh-TW" | "en" | "ja" | "ko" | "fr";

export interface LanguageOption {
  code: LocaleCode;
  shortBadge: string;
  nativeName: string;
  englishName: string;
  keywords: string;
}

export const LANGUAGES: LanguageOption[] = [
  { code: "zh-CN", shortBadge: "简", nativeName: "简体中文", englishName: "Simplified Chinese", keywords: "zh cn jianti simplified chinese 中文" },
  { code: "zh-TW", shortBadge: "繁", nativeName: "繁體中文", englishName: "Traditional Chinese", keywords: "zh tw fanti traditional chinese 繁體" },
  { code: "en", shortBadge: "EN", nativeName: "English", englishName: "English", keywords: "en english 英文 英语" },
  { code: "ja", shortBadge: "日", nativeName: "日本語", englishName: "Japanese", keywords: "ja jp japanese nihongo 日语 日文" },
  { code: "ko", shortBadge: "한", nativeName: "한국어", englishName: "Korean", keywords: "ko kr korean hangul 韩语 韓語" },
  { code: "fr", shortBadge: "FR", nativeName: "Français", englishName: "French", keywords: "fr french francais 法语 法文" }
];

export interface LocaleCopy {
  nav: {
    features: string;
    playground: string;
    workflows: string;
    changelog: string;
    github: string;
    searchLangPlaceholder: string;
    noLangMatch: string;
    themeLabel: string;
  };
  hero: {
    badge: string;
    titleLine1: string;
    titleLine2: string;
    subtitle: string;
    downloadBtn: string;
    githubBtn: string;
    metaLine: string;
  };
  playground: {
    title: string;
    subtitle: string;
    modeZhJa: string;
    modeZh: string;
    modeEn: string;
    modeJa: string;
    tonePolite: string;
    toneCasual: string;
    toneBusiness: string;
    materialLabel: string;
    frosted: string;
    liquid: string;
    grammarBtn: string;
    grammarTitle: string;
    grammarExplain: string;
    replaceBtn: string;
    replacedToast: string;
  };
  featuresTitle: string;
  featuresSubtitle: string;
  features: Array<{ tag: string; title: string; desc: string }>;
  workflowsTitle: string;
  workflowsSubtitle: string;
  workflows: Array<{ badge: string; title: string; before: string; after: string }>;
  changelogTitle: string;
  changelogSubtitle: string;
  releases: Array<{
    version: string;
    tag: string;
    date: string;
    highlights: string[];
  }>;
  footer: {
    privacyTitle: string;
    privacyDesc: string;
    sourceLink: string;
    releasesLink: string;
    issuesLink: string;
  };
}

export const TRANSLATIONS: Record<LocaleCode, LocaleCopy> = {
  "zh-CN": {
    nav: {
      features: "特性",
      playground: "体验",
      workflows: "场景对比",
      changelog: "更新历史",
      github: "GitHub",
      searchLangPlaceholder: "搜索语言 / Search...",
      noLangMatch: "未找到匹配语言",
      themeLabel: "切换深浅外观"
    },
    hero: {
      badge: "v0.2.0-alpha.1 预发布 · MIT 开源 · 0.5 MB",
      titleLine1: "打中文，直出地道日文。",
      titleLine2: "纯离线，无显卡也丝滑。",
      subtitle: "Apple 风格的 Windows 中英日三语输入法。支持中日实时对照、全选离线语法纠错、任务栏动态语言图标与 Glisse 液态玻璃质感。",
      downloadBtn: "下载 v0.2.0-alpha.1",
      githubBtn: "GitHub 源码",
      metaLine: "100% 本地运行 · 零网络依赖 · Windows 10/11 (x64)"
    },
    playground: {
      title: "实时输入与玻璃质感体验台",
      subtitle: "切换输入模式、日语敬语语气或玻璃材质，预览候选窗与语法纠错 Diff 效果。",
      modeZhJa: "中→日",
      modeZh: "中文",
      modeEn: "EN",
      modeJa: "あ 日語",
      tonePolite: "敬体",
      toneCasual: "口语",
      toneBusiness: "商务",
      materialLabel: "玻璃材质",
      frosted: "标准毛玻璃",
      liquid: "液态玻璃",
      grammarBtn: "体验全选语法纠错 (Ctrl+Shift+G)",
      grammarTitle: "离线语法 Diff 纠错预览",
      grammarExplain: "自动检测「を→が」「を→へ」助词误用与「ましたです」敬体冗余，纯本地规则毫秒级响应。",
      replaceBtn: "一键替换原文",
      replacedToast: "已模拟替换选中日文文本"
    },
    featuresTitle: "为高效与克制而生",
    featuresSubtitle: "轻量原生架构，没有臃肿的浏览器内核与显卡负担。",
    features: [
      { tag: "中→日直出", title: "拼音即日文，附带假名与中文对照", desc: "支持多字连续拼音切分，实时呈现日文候选、假名注音（振り仮名）与敬体/口语/商务变体。" },
      { tag: "三语合一", title: "中 / 英 / 日一套无缝切换", desc: "Ctrl+Space 或轻按 Shift 循环切换，CapsLock 快速切入英文，支持英文补全与拼写纠错。" },
      { tag: "离线纠错", title: "全选段落秒级 Diff 校对", desc: "任意软件选中日文按 Ctrl+Shift+G，红绿 Diff 标出助词与动词变形错误，Enter 一键替换。" },
      { tag: "Glisse 光学", title: "标准毛玻璃 & 液态玻璃", desc: "移植 256 级 Squircle Bezel 与 Snell (IOR 1.5) 折射曲线，支持 30° 定向高光与静止零占用。" },
      { tag: "任务栏融合", title: "动态语言状态徽章", desc: "在 Windows 任务栏右下角实时绘制「日 / 中 / EN / あ」图标，左键单击即可切换模式。" },
      { tag: "0.5 MB 开源", title: "纯词典底座 + 可选本地 GGUF", desc: "默认纯词典规则运行（0 额外内存），可在设置中挂载本地 GGUF 模型并限制 CPU 线程。" }
    ],
    workflowsTitle: "传统流程 vs KotoFlow 本地工作流",
    workflowsSubtitle: "把跨软件切窗翻译和语法排查，收拢到一次按键之内。",
    workflows: [
      {
        badge: "跨境沟通",
        title: "聊天框内直接用拼音输出商务敬语",
        before: "传统方式：切出浏览器打开翻译网页 → 粘贴中文 → 复制日文再切回聊天框。",
        after: "KotoFlow：在当前输入框打拼音，直接挑选敬体或商务敬语候选并对照假名。"
      },
      {
        badge: "日语学习与写作",
        title: "原地检查助词与敬体误用",
        before: "传统方式：写完长句不确定「を / が」助词是否正确，只能逐句搜例句。",
        after: "KotoFlow：全选段落按下 Ctrl+Shift+G，立即看到红绿 Diff 对比与中文解释。"
      },
      {
        badge: "轻薄本与离线办公",
        title: "无独显环境也能长期开启",
        before: "传统方式：大型本地 AI 工具动辄占用数 GB 显存或内存，风扇持续高转。",
        after: "KotoFlow：单文件 0.5 MB，平时纯规则零负载，可选本地模型闲置自动休眠。"
      }
    ],
    changelogTitle: "更新历史",
    changelogSubtitle: "MIT 协议开源，所有代码与构建产物均可在 GitHub 公开审计。",
    releases: [
      {
        version: "v0.2.0-alpha.1",
        tag: "Pre-release",
        date: "2026-12-06",
        highlights: [
          "移植 0kzh/glisse 256 级 Squircle Bezel 与 Snell (IOR=1.5) 液态玻璃折射光学",
          "新增任务栏动态语言图标（日/中/EN/あ），支持左键单击切换与隐藏悬浮窗",
          "新增 400+ 全量拼音音节表与动态规划切分器，全面支持多字连续输入",
          "新增 Apple 风格 3 步式新手引导向导与自定义 App 图标"
        ]
      },
      {
        version: "v0.1.0",
        tag: "Initial Prototype",
        date: "2026-12-06",
        highlights: [
          "完成中→日直出、原生中文、原生英文、罗马音四合一核心引擎",
          "实现纯离线日语语法纠错 Diff 浮窗与 6 面板设置中心"
        ]
      }
    ],
    footer: {
      privacyTitle: "100% 本地运行 · 隐私承诺",
      privacyDesc: "KotoFlow 基于 MIT 协议开源，所有输入内容、词频学习与语法检查均在本机完成，绝不上传云端。",
      sourceLink: "GitHub 仓库",
      releasesLink: "发行版",
      issuesLink: "反馈问题"
    }
  },
  "zh-TW": {
    nav: {
      features: "特性",
      playground: "體驗",
      workflows: "場景對比",
      changelog: "更新歷史",
      github: "GitHub",
      searchLangPlaceholder: "搜尋語言 / Search...",
      noLangMatch: "找不到符合的語言",
      themeLabel: "切換深淺外觀"
    },
    hero: {
      badge: "v0.2.0-alpha.1 預發布 · MIT 開源 · 0.5 MB",
      titleLine1: "打中文，直出地道日文。",
      titleLine2: "純離線，無顯卡也絲滑。",
      subtitle: "Apple 風格的 Windows 中英日三語輸入法。支援中日即時對照、全選離線語法糾錯、工作列動態語言圖示與 Glisse 液態玻璃質感。",
      downloadBtn: "下載 v0.2.0-alpha.1",
      githubBtn: "GitHub 原始碼",
      metaLine: "100% 本機執行 · 零網路依賴 · Windows 10/11 (x64)"
    },
    playground: {
      title: "即時輸入與玻璃質感體驗台",
      subtitle: "切換輸入模式、日語敬語語氣或玻璃材質，預覽候選窗與語法糾錯 Diff 效果。",
      modeZhJa: "中→日",
      modeZh: "中文",
      modeEn: "EN",
      modeJa: "あ 日語",
      tonePolite: "敬體",
      toneCasual: "口語",
      toneBusiness: "商務",
      materialLabel: "玻璃材質",
      frosted: "標準毛玻璃",
      liquid: "液態玻璃",
      grammarBtn: "體驗全選語法糾錯 (Ctrl+Shift+G)",
      grammarTitle: "離線語法 Diff 糾錯預覽",
      grammarExplain: "自動偵測「を→が」「を→へ」助詞誤用與「ましたです」敬體冗餘，純本機規則毫秒級響應。",
      replaceBtn: "一鍵替換原文",
      replacedToast: "已模擬替換選取的日文內容"
    },
    featuresTitle: "為高效與克制而生",
    featuresSubtitle: "輕量原生架構，沒有臃腫的瀏覽器核心與顯卡負擔。",
    features: [
      { tag: "中→日直出", title: "拼音即日文，附帶假名與中文對照", desc: "支援多字連續拼音切分，即時呈現日文候選、假名注音（振り仮名）與敬體/口語/商務變體。" },
      { tag: "三語合一", title: "中 / 英 / 日一套無縫切換", desc: "Ctrl+Space 或輕按 Shift 循環切換，CapsLock 快速切入英文，支援英文補全與拼寫糾錯。" },
      { tag: "離線糾錯", title: "全選段落秒級 Diff 校對", desc: "任意軟體選取日文按 Ctrl+Shift+G，紅綠 Diff 標出助詞與動詞變形錯誤，Enter 一鍵替換。" },
      { tag: "Glisse 光學", title: "標準毛玻璃 & 液態玻璃", desc: "移植 256 級 Squircle Bezel 與 Snell (IOR 1.5) 折射曲線，支援 30° 定向高光與靜止零佔用。" },
      { tag: "工作列融合", title: "動態語言狀態徽章", desc: "在 Windows 工作列右下角即時繪製「日 / 中 / EN / あ」圖示，左鍵單擊即可切換模式。" },
      { tag: "0.5 MB 開源", title: "純詞典底座 + 可選本機 GGUF", desc: "預設純詞典規則執行（0 額外記憶體），可在設定中掛載本機 GGUF 模型並限制 CPU 執行緒。" }
    ],
    workflowsTitle: "傳統流程 vs KotoFlow 本機工作流",
    workflowsSubtitle: "把跨軟體切窗翻譯與語法排查，收攏到一次按鍵之內。",
    workflows: [
      {
        badge: "跨境溝通",
        title: "聊天框內直接用拼音輸出商務敬語",
        before: "傳統方式：切出瀏覽器開啟翻譯網頁 → 貼上中文 → 複製日文再切回聊天框。",
        after: "KotoFlow：在目前輸入框打拼音，直接挑選敬體或商務敬語候選並對照假名。"
      },
      {
        badge: "日語學習與寫作",
        title: "原地檢查助詞與敬體誤用",
        before: "傳統方式：寫完長句不確定「を / が」助詞是否正確，只能逐句搜尋例句。",
        after: "KotoFlow：全選段落按下 Ctrl+Shift+G，立即看到紅綠 Diff 對比與中文解釋。"
      },
      {
        badge: "輕薄筆電與離線辦公",
        title: "無獨顯環境也能長期開啟",
        before: "傳統方式：大型本機 AI 工具動輒佔用數 GB 顯存或記憶體，風扇持續高轉。",
        after: "KotoFlow：單檔案 0.5 MB，平時純規則零負載，可選本機模型閒置自動休眠。"
      }
    ],
    changelogTitle: "更新歷史",
    changelogSubtitle: "MIT 協議開源，所有原始碼與建置產物均可在 GitHub 公開審計。",
    releases: [
      {
        version: "v0.2.0-alpha.1",
        tag: "Pre-release",
        date: "2026-12-06",
        highlights: [
          "移植 0kzh/glisse 256 級 Squircle Bezel 與 Snell (IOR=1.5) 液態玻璃折射光學",
          "新增工作列動態語言圖示（日/中/EN/あ），支援左鍵單擊切換與隱藏懸浮窗",
          "新增 400+ 全量拼音音節表與動態規劃切分器，全面支援多字連續輸入",
          "新增 Apple 風格 3 步驟新手引導精靈與自訂 App 圖示"
        ]
      },
      {
        version: "v0.1.0",
        tag: "Initial Prototype",
        date: "2026-12-06",
        highlights: [
          "完成中→日直出、原生中文、原生英文、羅馬音四合一核心引擎",
          "實作純離線日語語法糾錯 Diff 浮窗與 6 面板設定中心"
        ]
      }
    ],
    footer: {
      privacyTitle: "100% 本機執行 · 隱私承諾",
      privacyDesc: "KotoFlow 基於 MIT 協議開源，所有輸入內容、詞頻學習與語法檢查均在本機完成，絕不上傳雲端。",
      sourceLink: "GitHub 倉庫",
      releasesLink: "發行版",
      issuesLink: "回報問題"
    }
  },
  en: {
    nav: {
      features: "Features",
      playground: "Studio",
      workflows: "Workflows",
      changelog: "Changelog",
      github: "GitHub",
      searchLangPlaceholder: "Filter language...",
      noLangMatch: "No matching language",
      themeLabel: "Toggle appearance"
    },
    hero: {
      badge: "v0.2.0-alpha.1 Pre-release · MIT · 0.5 MB",
      titleLine1: "Type Chinese. Output Natural Japanese.",
      titleLine2: "100% Offline. Zero GPU Required.",
      subtitle: "An Apple-inspired trilingual IME (Chinese, English, Japanese) for Windows. Instant bilingual glosses, offline grammar diff checks, dynamic taskbar indicator, and Glisse Liquid Glass.",
      downloadBtn: "Download v0.2.0-alpha.1",
      githubBtn: "GitHub Source",
      metaLine: "Runs 100% locally · Zero network dependency · Windows 10/11 (x64)"
    },
    playground: {
      title: "Interactive Input & Glass Studio",
      subtitle: "Switch modes, Japanese politeness registers, or glass materials to preview live candidates and grammar diffs.",
      modeZhJa: "Zh→Ja",
      modeZh: "Chinese",
      modeEn: "EN",
      modeJa: "あ Kana",
      tonePolite: "Polite",
      toneCasual: "Casual",
      toneBusiness: "Business",
      materialLabel: "Glass Material",
      frosted: "Frosted Glass",
      liquid: "Liquid Glass",
      grammarBtn: "Try Selection Grammar Check (Ctrl+Shift+G)",
      grammarTitle: "Offline Grammar Diff Preview",
      grammarExplain: "Detects particle misuse (を→が / を→へ) and redundant です after ます in milliseconds with zero network calls.",
      replaceBtn: "Replace Selection",
      replacedToast: "Simulated replacing selected Japanese text"
    },
    featuresTitle: "Engineered for Speed & Restraint",
    featuresSubtitle: "Featherweight native architecture—no bloated browser shell or GPU overhead.",
    features: [
      { tag: "Zh → Ja Direct", title: "Pinyin to Japanese with Furigana", desc: "Type continuous Pinyin sentences and get instant Japanese candidates with furigana readings, Chinese glosses, and tone tags." },
      { tag: "Trilingual", title: "Chinese, English & Japanese in One", desc: "Cycle modes via Ctrl+Space or Shift tap, toggle English with CapsLock, complete words, and convert Romaji to Kana/Kanji." },
      { tag: "Offline Diff", title: "Selection Grammar Correction", desc: "Select any Japanese paragraph and press Ctrl+Shift+G to inspect red/green diffs, explanations, and replace in place." },
      { tag: "Glisse Optics", title: "Frosted & Liquid Glass", desc: "Ports Glisse's 256-sample Squircle Bezel & Snell's Law (IOR 1.5) refraction with 30° directional rim shine." },
      { tag: "Taskbar Native", title: "Dynamic Language Tray Badge", desc: "Renders crisp 日 / 中 / EN / あ indicators directly in your Windows taskbar. Left-click to switch anytime." },
      { tag: "0.5 MB Portable", title: "Optional Local GGUF Bridge", desc: "Runs pure dictionaries by default (0 extra RAM); optionally attach a local GGUF model with CPU thread caps and idle auto-unload." }
    ],
    workflowsTitle: "Traditional Flow vs KotoFlow Local Workflow",
    workflowsSubtitle: "Eliminate app-switching to web translators and check grammar inline.",
    workflows: [
      {
        badge: "Cross-border Chat",
        title: "Output business keigo directly inside any chat box",
        before: "Before: Switch to a browser translator, paste Chinese, copy Japanese, switch back.",
        after: "KotoFlow: Type Pinyin right in place, pick polite or business keigo, and verify via furigana."
      },
      {
        badge: "Japanese Writing",
        title: "Catch particle and conjugation slips inline",
        before: "Before: Manually search example sentences when unsure about を vs が particles.",
        after: "KotoFlow: Select text, hit Ctrl+Shift+G, review the red/green diff, and press Enter."
      },
      {
        badge: "Ultrabook Friendly",
        title: "Always-on comfort without a discrete GPU",
        before: "Before: Heavy local LLM apps consume gigabytes of RAM and spin up fans constantly.",
        after: "KotoFlow: 0.5 MB binary with zero-overhead rules by default and optional idle-unloading GGUF."
      }
    ],
    changelogTitle: "Release History",
    changelogSubtitle: "Openly developed under the MIT license with reproducible builds on GitHub.",
    releases: [
      {
        version: "v0.2.0-alpha.1",
        tag: "Pre-release",
        date: "2026-12-06",
        highlights: [
          "Ported 0kzh/glisse 256-sample Squircle Bezel & Snell (IOR=1.5) Liquid Glass optics",
          "Added dynamic Windows taskbar language indicator (日 / 中 / EN / あ)",
          "Added 400+ full Pinyin syllable table & DP segmenter for continuous multi-word input",
          "Added 3-step Apple-style onboarding wizard and custom Squircle app icon"
        ]
      },
      {
        version: "v0.1.0",
        tag: "Initial Prototype",
        date: "2026-12-06",
        highlights: [
          "Built core Zh→Ja, Chinese, English, and Japanese Romaji engines",
          "Implemented offline grammar diff popup and 6-panel macOS-style Settings"
        ]
      }
    ],
    footer: {
      privacyTitle: "100% Local · Privacy First",
      privacyDesc: "KotoFlow is open-source under MIT. Keystrokes, adaptive word frequencies, and grammar checks never leave your machine.",
      sourceLink: "GitHub Repo",
      releasesLink: "Releases",
      issuesLink: "Report Issue"
    }
  },
  ja: {
    nav: {
      features: "主な機能",
      playground: "体験",
      workflows: "活用比較",
      changelog: "更新履歴",
      github: "GitHub",
      searchLangPlaceholder: "言語を検索...",
      noLangMatch: "該当する言語がありません",
      themeLabel: "外観を切り替え"
    },
    hero: {
      badge: "v0.2.0-alpha.1 プレリリース · MIT · 0.5 MB",
      titleLine1: "中国語ピンインから、自然な日本語へ。",
      titleLine2: "完全オフライン・GPU不要で軽快動作。",
      subtitle: "Apple スタイルの Windows 用日中英トライリンガル入力システム。ピンインからの即時日本語変換・ふりがな対照・選択範囲のオフライン文法校正・Glisse 液体ガラス表現を搭載。",
      downloadBtn: "v0.2.0-alpha.1 をダウンロード",
      githubBtn: "GitHub ソース",
      metaLine: "100% ローカル処理 · ネットワーク不要 · Windows 10/11 (x64)"
    },
    playground: {
      title: "インタラクティブ入力 & ガラス質感スタジオ",
      subtitle: "入力モード・敬語トーン・ガラス質感を切り替えて候補表示と Diff 校正をお試しください。",
      modeZhJa: "中→日",
      modeZh: "中国語",
      modeEn: "EN",
      modeJa: "あ かな",
      tonePolite: "丁寧体",
      toneCasual: "口語",
      toneBusiness: "ビジネス",
      materialLabel: "ガラス質感",
      frosted: "すりガラス",
      liquid: "液体ガラス",
      grammarBtn: "選択範囲の文法校正を試す (Ctrl+Shift+G)",
      grammarTitle: "オフライン文法 Diff 校正プレビュー",
      grammarExplain: "助詞の誤用（を→が / を→へ）や「ましたです」等の二重表現をローカルルールで瞬時に検出します。",
      replaceBtn: "原文を一括置換",
      replacedToast: "選択された日本語テキストの置換をシミュレートしました"
    },
    featuresTitle: "軽快さと美しさの両立",
    featuresSubtitle: "余分な常駐プロセスや GPU 負荷を排し、ノート PC でも快適に動作します。",
    features: [
      { tag: "中→日直訳", title: "ピンイン入力で日本語と対照表示", desc: "長文ピンインを自動分割し、日本語候補・ふりがな・中国語の意味・敬語タグを同時に表示します。" },
      { tag: "3言語統合", title: "中・英・日をシームレスに切替", desc: "Ctrl+Space や Shift タップでモード切替。英語補完・スペルチェック・ローマ字かな漢字変換に対応。" },
      { tag: "オフライン校正", title: "選択テキストを Diff で瞬時に添削", desc: "任意のアプリで文章を選択し Ctrl+Shift+G。赤緑 Diff と解説を表示し、Enter で一括置換。" },
      { tag: "Glisse 光学", title: "すりガラス & 液体ガラス", desc: "256 段階 Squircle ベゼルとスネルの法則 (IOR 1.5) による屈折と 30° 指向性ハイライトを再現。" },
      { tag: "タスクバー連携", title: "動的言語アイコン表示", desc: "タスクバー右下に「日 / 中 / EN / あ」を描画。クリックで切替でき、フローティングバーの非表示も可能。" },
      { tag: "0.5 MB 超軽量", title: "ローカル GGUF モデル拡張対応", desc: "標準は辞書とルールのみで追加メモリ 0。設定からローカル GGUF モデルをスレッド制限付きで接続可能。" }
    ],
    workflowsTitle: "従来の作業 vs KotoFlow ローカルワークフロー",
    workflowsSubtitle: "翻訳サイトへの切り替えや助詞チェックを、入力中のショートカット一つで完結。",
    workflows: [
      {
        badge: "越境コミュニケーション",
        title: "チャット欄から直接ビジネス敬語を入力",
        before: "従来：ブラウザの翻訳サイトを開いて貼り付け、結果をコピーして戻る。",
        after: "KotoFlow：その場でピンインを打ち、ふりがな対照付きで敬語候補を確定。"
      },
      {
        badge: "日本語執筆・学習",
        title: "助詞や敬体のミスをその場で校正",
        before: "従来：「を」と「が」の使い分けに迷うたびに検索して確認。",
        after: "KotoFlow：文章を選択して Ctrl+Shift+G を押し、Diff を確認して Enter で置換。"
      },
      {
        badge: "省電力ノート PC",
        title: "オンボード GPU でも常時オンで快適",
        before: "従来：大型ローカル AI アプリは数 GB のメモリを消費しファンが回る。",
        after: "KotoFlow：単体 0.5 MB。通常はルール動作で負荷ゼロ、任意モデルも自動休止。"
      }
    ],
    changelogTitle: "リリース履歴",
    changelogSubtitle: "MIT ライセンスで公開開発中。すべてのコードは GitHub で確認できます。",
    releases: [
      {
        version: "v0.2.0-alpha.1",
        tag: "Pre-release",
        date: "2026-12-06",
        highlights: [
          "0kzh/glisse の 256 段階 Squircle ベゼルとスネルの法則 (IOR=1.5) 液体ガラス光学を移植",
          "タスクバー動的言語アイコン（日 / 中 / EN / あ）を追加",
          "400+ 音節ピンイン表と DP 分割による連続長文入力に対応",
          "Apple 風 3 ステップ導入ウィザードとアプリアイコンを追加"
        ]
      },
      {
        version: "v0.1.0",
        tag: "Initial Prototype",
        date: "2026-12-06",
        highlights: [
          "中→日・中国語・英語・ローマ字の 4 モード統合エンジンを構築",
          "オフライン文法校正 Diff ポップアップと 6 パネル設定画面を実装"
        ]
      }
    ],
    footer: {
      privacyTitle: "100% ローカル処理 · プライバシー保護",
      privacyDesc: "KotoFlow は MIT ライセンスのオープンソースです。入力内容や学習データは一切外部へ送信されません。",
      sourceLink: "GitHub リポジトリ",
      releasesLink: "リリース",
      issuesLink: "バグ報告"
    }
  },
  ko: {
    nav: {
      features: "기능",
      playground: "체험",
      workflows: "워크플로우",
      changelog: "업데이트 기록",
      github: "GitHub",
      searchLangPlaceholder: "언어 검색...",
      noLangMatch: "일치하는 언어 없음",
      themeLabel: "테마 전환"
    },
    hero: {
      badge: "v0.2.0-alpha.1 프리릴리스 · MIT · 0.5 MB",
      titleLine1: "중국어 병음으로, 자연스러운 일본어를 바로 입력.",
      titleLine2: "완전 오프라인 · 외장 GPU 없이도 쾌적하게.",
      subtitle: "Apple 감성의 Windows용 중·영·일 3개국어 통합 입력기. 실시간 중일 대조, 선택 영역 오프라인 문법 교정, 작업 표시줄 동적 아이콘 및 Glisse 리퀴드 글래스를 제공합니다.",
      downloadBtn: "v0.2.0-alpha.1 다운로드",
      githubBtn: "GitHub 소스",
      metaLine: "100% 로컬 실행 · 네트워크 불필요 · Windows 10/11 (x64)"
    },
    playground: {
      title: "실시간 입력 & 글래스 스튜디오",
      subtitle: "입력 모드, 일본어 존댓말 어조 또는 글래스 재질을 전환해 보세요.",
      modeZhJa: "중→일",
      modeZh: "중국어",
      modeEn: "EN",
      modeJa: "あ 가나",
      tonePolite: "정중체",
      toneCasual: "구어체",
      toneBusiness: "비즈니스",
      materialLabel: "글래스 재질",
      frosted: "프로스트 글래스",
      liquid: "리퀴드 글래스",
      grammarBtn: "선택 문장 문법 교정 체험 (Ctrl+Shift+G)",
      grammarTitle: "오프라인 문법 Diff 교정 미리보기",
      grammarExplain: "조사 오류(を→が / を→へ)와 불필요한 です 중복을 로컬 규칙으로 즉시 교정합니다.",
      replaceBtn: "원문 일괄 교체",
      replacedToast: "선택한 일본어 텍스트 교체를 시뮬레이션했습니다"
    },
    featuresTitle: "속도와 절제를 위한 설계",
    featuresSubtitle: "불필요한 백그라운드 부하 없이 슬림 노트북에서도 가볍게 동작합니다.",
    features: [
      { tag: "중→일 직출", title: "병음 입력 즉시 일본어·후리가나 대조", desc: "긴 병음 문장을 자동 분할하여 일본어 후보, 후리가나, 중국어 뜻, 어조 태그를 함께 표시합니다." },
      { tag: "3개국어 통합", title: "중 / 영 / 일 원클릭 전환", desc: "Ctrl+Space 또는 Shift 탭으로 모드를 전환하고 영문 자동완성 및 로마자 가나 변환을 지원합니다." },
      { tag: "오프라인 교정", title: "드래그 후 단축키로 문법 Diff 확인", desc: "어느 앱에서든 Ctrl+Shift+G를 누르면 빨강/초록 Diff와 설명이 뜨며 Enter로 즉시 교체됩니다." },
      { tag: "Glisse 광학", title: "프로스트 & 리퀴드 글래스", desc: "256단계 Squircle 베젤과 스넬의 법칙(IOR 1.5) 굴절 곡선, 30° 지향성 하이라이트를 구현했습니다." },
      { tag: "작업 표시줄", title: "동적 언어 상태 아이콘", desc: "트레이에 日 / 中 / EN / あ 배지를 실시간 렌더링하며 클릭 전환과 플로팅 바 숨김을 지원합니다." },
      { tag: "0.5 MB 초경량", title: "선택적 로컬 GGUF 연동", desc: "기본은 순수 사전/규칙 기반으로 추가 메모리 0. 필요 시 로컬 GGUF 모델을 CPU 스레드 제한과 함께 연결할 수 있습니다." }
    ],
    workflowsTitle: "기존 방식 vs KotoFlow 로컬 워크플로우",
    workflowsSubtitle: "창 전환 없이 입력 중인 앱 안에서 번역과 문법 점검을 바로 끝내세요.",
    workflows: [
      {
        badge: "글로벌 소통",
        title: "채팅창에서 병음으로 비즈니스 일본어 바로 입력",
        before: "기존: 웹 번역기를 열어 중국어를 붙여넣고 일본어를 복사해 돌아오기.",
        after: "KotoFlow: 입력창에서 병음을 치고 후리가나 대조와 함께 정중체/비즈니스 후보 선택."
      },
      {
        badge: "일본어 작문",
        title: "조사와 경어 실수를 제자리에서 확인",
        before: "기존: を/が 조사 사용이 헷갈릴 때마다 예문을 검색해 대조.",
        after: "KotoFlow: 문장을 드래그해 Ctrl+Shift+G를 누르고 Diff 확인 후 Enter로 교체."
      },
      {
        badge: "울트라북 환경",
        title: "내장 그래픽 노트북에서도 상시 가동",
        before: "기존: 무거운 로컬 AI 도구는 수 GB 메모리를 점유해 발열과 팬 소음을 유발.",
        after: "KotoFlow: 0.5 MB 단일 파일로 평상시 부하 0, 선택적 로컬 모델 자동 절전."
      }
    ],
    changelogTitle: "업데이트 기록",
    changelogSubtitle: "MIT 라이선스로 GitHub에 투명하게 공개되어 있습니다.",
    releases: [
      {
        version: "v0.2.0-alpha.1",
        tag: "Pre-release",
        date: "2026-12-06",
        highlights: [
          "0kzh/glisse 256단계 Squircle 베젤 및 Snell(IOR=1.5) 리퀴드 글래스 광학 이식",
          "Windows 작업 표시줄 동적 언어 아이콘(日 / 中 / EN / あ) 추가",
          "400+ 전체 병음 음절표 및 다어절 연속 입력 분할기 추가",
          "Apple 스타일 3단계 온보딩 마법사 및 앱 아이콘 적용"
        ]
      },
      {
        version: "v0.1.0",
        tag: "Initial Prototype",
        date: "2026-12-06",
        highlights: [
          "중→일, 중국어, 영어, 일본어 로마자 통합 엔진 구축",
          "오프라인 문법 교정 팝업 및 6패널 설정 창 구현"
        ]
      }
    ],
    footer: {
      privacyTitle: "100% 로컬 실행 · 개인정보 보호",
      privacyDesc: "KotoFlow는 MIT 오픈소스이며 모든 입력과 학습 데이터는 로컬 기기에만 저장됩니다.",
      sourceLink: "GitHub 저장소",
      releasesLink: "릴리스",
      issuesLink: "이슈 제보"
    }
  },
  fr: {
    nav: {
      features: "Fonctionnalités",
      playground: "Studio",
      workflows: "Flux de travail",
      changelog: "Historique",
      github: "GitHub",
      searchLangPlaceholder: "Filtrer une langue...",
      noLangMatch: "Aucune langue trouvée",
      themeLabel: "Changer l'apparence"
    },
    hero: {
      badge: "v0.2.0-alpha.1 Pré-version · MIT · 0,5 Mo",
      titleLine1: "Tapez en chinois. Écrivez en japonais naturel.",
      titleLine2: "100 % hors ligne. Fluide sans GPU dédié.",
      subtitle: "Un IME trilingue (chinois, anglais, japonais) d'inspiration Apple pour Windows. Traduction directe avec furigana, correction grammaticale hors ligne par sélection, icône dynamique et verre liquide Glisse.",
      downloadBtn: "Télécharger v0.2.0-alpha.1",
      githubBtn: "Code GitHub",
      metaLine: "100 % local · Sans connexion · Windows 10/11 (x64)"
    },
    playground: {
      title: "Studio Interactif de Saisie & Verre",
      subtitle: "Testez les modes trilingues, les registres de politesse et les matériaux de verre.",
      modeZhJa: "Zh→Ja",
      modeZh: "Chinois",
      modeEn: "EN",
      modeJa: "あ Kana",
      tonePolite: "Poli",
      toneCasual: "Familier",
      toneBusiness: "Affaires",
      materialLabel: "Matériau",
      frosted: "Verre dépoli",
      liquid: "Verre liquide",
      grammarBtn: "Tester la correction grammaticale (Ctrl+Shift+G)",
      grammarTitle: "Aperçu Diff grammatical hors ligne",
      grammarExplain: "Corrige instantanément les particules (を→が / を→へ) et les redondances です sans connexion.",
      replaceBtn: "Remplacer la sélection",
      replacedToast: "Remplacement simulé du texte japonais sélectionné"
    },
    featuresTitle: "Conçu pour la légèreté",
    featuresSubtitle: "Aucune surcharge GPU ni moteur navigateur lourd en arrière-plan.",
    features: [
      { tag: "Zh → Ja", title: "Du pinyin au japonais avec furigana", desc: "Saisissez des phrases continues en pinyin et obtenez le japonais, la lecture kana et le sens chinois." },
      { tag: "Trilingue", title: "Chinois, anglais et japonais réunis", desc: "Basculez via Ctrl+Space ou Shift, complétion anglaise avec correction orthographique et rōmaji." },
      { tag: "Diff local", title: "Correction par simple sélection", desc: "Sélectionnez un texte japonais et appuyez sur Ctrl+Shift+G pour voir les différences et remplacer." },
      { tag: "Optique Glisse", title: "Verre dépoli & Verre liquide", desc: "Intègre la courbe de réfraction Snell (IOR 1,5) sur 256 niveaux et les reflets directionnels à 30°." },
      { tag: "Barre des tâches", title: "Indicateur dynamique de langue", desc: "Affiche 日 / 中 / EN / あ dans la zone de notification Windows. Un clic change de langue." },
      { tag: "0,5 Mo", title: "Pont GGUF local optionnel", desc: "Fonctionne par dictionnaire pur (0 Mo supplémentaire) avec prise en charge optionnelle de modèles GGUF." }
    ],
    workflowsTitle: "Flux classique vs KotoFlow local",
    workflowsSubtitle: "Évitez les allers-retours vers des traducteurs web et corrigez sur place.",
    workflows: [
      {
        badge: "Messagerie",
        title: "Saisir le japonais formel directement dans le chat",
        before: "Avant : ouvrir un traducteur web, coller le chinois, copier le japonais.",
        after: "KotoFlow : tapez le pinyin sur place et choisissez la formule polie ou business."
      },
      {
        badge: "Rédaction",
        title: "Vérifier les particules et conjugaisons sans quitter l'éditeur",
        before: "Avant : chercher des exemples à chaque doute entre を et が.",
        after: "KotoFlow : sélectionnez le texte, appuyez sur Ctrl+Shift+G et validez avec Entrée."
      },
      {
        badge: "Ultrabook",
        title: "Fluide au quotidien sans carte graphique dédiée",
        before: "Avant : les outils IA locaux lourds consomment plusieurs Go de RAM.",
        after: "KotoFlow : binaire de 0,5 Mo sans charge au repos, GGUF optionnel avec mise en veille."
      }
    ],
    changelogTitle: "Historique des versions",
    changelogSubtitle: "Développement transparent sous licence MIT sur GitHub.",
    releases: [
      {
        version: "v0.2.0-alpha.1",
        tag: "Pre-release",
        date: "2026-12-06",
        highlights: [
          "Portage de la réfraction Liquid Glass Glisse (IOR=1,5) et reflets à 30°",
          "Icône dynamique de langue dans la barre des tâches Windows",
          "Segmentation pinyin multi-mots (400+ syllabes) et assistant d'accueil en 3 étapes"
        ]
      },
      {
        version: "v0.1.0",
        tag: "Initial Prototype",
        date: "2026-12-06",
        highlights: [
          "Moteur trilingue initial et correcteur grammatical hors ligne avec vue Diff"
        ]
      }
    ],
    footer: {
      privacyTitle: "100 % Local · Confidentialité totale",
      privacyDesc: "KotoFlow est open-source sous licence MIT. Aucune frappe n'est jamais envoyée vers le cloud.",
      sourceLink: "Dépôt GitHub",
      releasesLink: "Versions",
      issuesLink: "Signaler un bug"
    }
  }
};
