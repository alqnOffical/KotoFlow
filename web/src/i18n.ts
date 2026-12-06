export type LocaleCode = "zh-CN" | "zh-TW" | "en" | "ja" | "ko" | "fr";

export interface LanguageOption {
  code: LocaleCode;
  nativeName: string;
  englishName: string;
  flag: string;
  keywords: string;
}

export const LANGUAGES: LanguageOption[] = [
  { code: "zh-CN", nativeName: "简体中文", englishName: "Simplified Chinese", flag: "🇨🇳", keywords: "zh cn jianti simplified chinese 中文" },
  { code: "zh-TW", nativeName: "繁體中文", englishName: "Traditional Chinese", flag: "🇹🇼", keywords: "zh tw fanti traditional chinese 繁體" },
  { code: "en", nativeName: "English", englishName: "English", flag: "🇺🇸", keywords: "en english 英文 英语" },
  { code: "ja", nativeName: "日本語", englishName: "Japanese", flag: "🇯🇵", keywords: "ja jp japanese nihongo 日语 日文" },
  { code: "ko", nativeName: "한국어", englishName: "Korean", flag: "🇰🇷", keywords: "ko kr korean hangul 韩语 韓語" },
  { code: "fr", nativeName: "Français", englishName: "French", flag: "🇫🇷", keywords: "fr french francais 法语 法文" }
];

export interface LocaleCopy {
  nav: {
    features: string;
    playground: string;
    stories: string;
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
  };
  featuresTitle: string;
  featuresSubtitle: string;
  features: Array<{ tag: string; title: string; desc: string }>;
  storiesTitle: string;
  storiesSubtitle: string;
  stories: Array<{ role: string; metric: string; quote: string }>;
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
    license: string;
    sourceLink: string;
    releasesLink: string;
    issuesLink: string;
  };
}

export const TRANSLATIONS: Record<LocaleCode, LocaleCopy> = {
  "zh-CN": {
    nav: {
      features: "核心特性",
      playground: "在线体验",
      stories: "真实场景",
      changelog: "更新历史",
      github: "GitHub",
      searchLangPlaceholder: "搜索语言 / Search...",
      noLangMatch: "未找到匹配语言",
      themeLabel: "外观"
    },
    hero: {
      badge: "v0.2.0-alpha.1 预发布 · 开源 MIT · 0.5 MB",
      titleLine1: "打中文，直出地道日文。",
      titleLine2: "纯离线，无显卡也丝滑。",
      subtitle: "专为日常双语沟通与轻薄本打造的 Apple 风格中英日三语输入法。支持中日实时对照、全选离线语法纠错、任务栏动态图标与 Glisse 液态玻璃质感。",
      downloadBtn: "下载 v0.2.0-alpha.1",
      githubBtn: "在 GitHub 查看源码",
      metaLine: "100% 本地运行 · 隐私永不上传 · Windows 10/11 (x64)"
    },
    playground: {
      title: "交互式 Liquid Glass 体验台",
      subtitle: "切换输入模式、敬语语气或下方玻璃材质，感受 Apple 级光影与实时转换。",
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
      grammarBtn: "✦ 体验全选语法纠错 (Ctrl+Shift+G)",
      grammarTitle: "离线语法 Diff 纠错示例",
      grammarExplain: "自动修正「を→が」「を→へ」助词误用与「ましたです」敬体冗余，全程 0ms 联网延迟。"
    },
    featuresTitle: "为高效与克制而生",
    featuresSubtitle: "每一处交互都经过轻量化设计，没有冗余后台进程与显卡负担。",
    features: [
      { tag: "中→日直出", title: "拼音即日文，自带假名与中文对照", desc: "输入 jintianwoxihuanriyu 等长句，动态规划切分并实时展示日文、假名注音与敬体/口语/商务变体。" },
      { tag: "三语合一", title: "中 / 英 / 日一套搞定", desc: "Ctrl+Space 或轻按 Shift 循环切换，CapsLock 一键英文，支持英文补全、1-edit 拼写纠错与罗马音转假名。" },
      { tag: "离线纠错", title: "全选段落秒级 Diff 校对", desc: "在任意软件选中日文按 Ctrl+Shift+G，红绿 Diff 对比标出助词、动词变形与中式直译，Enter 一键替换。" },
      { tag: "Glisse 光学", title: "标准毛玻璃 & 液态玻璃", desc: "移植 256 级 Squircle Bezel 与 Snell 折射曲线，支持 30° 定向高光，静止时 0% CPU 占用。" },
      { tag: "系统融合", title: "任务栏动态语言图标", desc: "任务栏右下角实时绘制「日 / 中 / EN / あ」徽章，左键单击即切换，支持隐藏桌面悬浮窗。" },
      { tag: "零负担开源", title: "0.5 MB 单文件 · 可选本地模型", desc: "平时纯词典规则运行，零额外内存；可在设置中挂载本地 GGUF 模型并限制 CPU 线程与自动休眠。" }
    ],
    storiesTitle: "来自真实办公与开发场景的实测",
    storiesSubtitle: "不靠云端 API、不交出输入记录，把安全感与响应速度握在自己手里。",
    stories: [
      { role: "独立开发者 · 跨境沟通", metric: "每天省下 40 分钟", quote: "以前写日语回复要先开网页翻译再粘贴，现在聊天框里直接打拼音出商务敬语，还能顺手对照假名确认意思。" },
      { role: "日语学习者 · 笔记整理", metric: "助词纠错命中率提升", quote: "最怕把「日本語が好き」写成「を」，全选按一下 Ctrl+Shift+G 就能直接看到红绿 Diff 和中文原因。" },
      { role: "轻薄本用户 · 无独显环境", metric: "单文件 0.5 MB", quote: "装在只有核显的办公本上也完全不发热，没有几百兆的浏览器壳子，打字和切窗都跟系统自带一样轻。" }
    ],
    changelogTitle: "更新历史",
    changelogSubtitle: "持续迭代，所有源码与发行包均可在 GitHub 公开审计。",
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
      license: "MIT 开源协议",
      sourceLink: "GitHub 仓库",
      releasesLink: "所有发行版",
      issuesLink: "反馈问题"
    }
  },
  "zh-TW": {
    nav: {
      features: "核心特性",
      playground: "線上體驗",
      stories: "真實場景",
      changelog: "更新歷史",
      github: "GitHub",
      searchLangPlaceholder: "搜尋語言 / Search...",
      noLangMatch: "找不到符合的語言",
      themeLabel: "外觀"
    },
    hero: {
      badge: "v0.2.0-alpha.1 預發布 · 開源 MIT · 0.5 MB",
      titleLine1: "打中文，直出地道日文。",
      titleLine2: "純離線，無顯卡也絲滑。",
      subtitle: "專為日常雙語溝通與輕薄筆電打造的 Apple 風格中英日三語輸入法。支援中日即時對照、全選離線語法糾錯、工作列動態圖示與 Glisse 液態玻璃質感。",
      downloadBtn: "下載 v0.2.0-alpha.1",
      githubBtn: "前往 GitHub 檢視原始碼",
      metaLine: "100% 本機執行 · 隱私絕不上傳 · Windows 10/11 (x64)"
    },
    playground: {
      title: "互動式 Liquid Glass 體驗台",
      subtitle: "切換輸入模式、敬語語氣或下方玻璃材質，感受 Apple 級光影與即時轉換。",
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
      grammarBtn: "✦ 體驗全選語法糾錯 (Ctrl+Shift+G)",
      grammarTitle: "離線語法 Diff 糾錯範例",
      grammarExplain: "自動修正「を→が」「を→へ」助詞誤用與「ましたです」敬體冗餘，全程 0ms 聯網延遲。"
    },
    featuresTitle: "為高效與克制而生",
    featuresSubtitle: "每一處互動都經過輕量化設計，沒有冗餘背景程序與顯卡負擔。",
    features: [
      { tag: "中→日直出", title: "拼音即日文，內建假名與中文對照", desc: "輸入 jintianwoxihuanriyu 等長句，動態規劃切分並即時顯示日文、假名注音與敬體/口語/商務變體。" },
      { tag: "三語合一", title: "中 / 英 / 日一套搞定", desc: "Ctrl+Space 或輕按 Shift 循環切換，CapsLock 一鍵英文，支援英文補全、拼寫糾錯與羅馬音轉假名。" },
      { tag: "離線糾錯", title: "全選段落秒級 Diff 校對", desc: "在任意軟體選取日文按 Ctrl+Shift+G，紅綠 Diff 對比標出助詞、動詞變形與中式直譯，Enter 一鍵替換。" },
      { tag: "Glisse 光學", title: "標準毛玻璃 & 液態玻璃", desc: "移植 256 級 Squircle Bezel 與 Snell 折射曲線，支援 30° 定向高光，靜止時 0% CPU 佔用。" },
      { tag: "系統融合", title: "工作列動態語言圖示", desc: "工作列右下角即時繪製「日 / 中 / EN / あ」徽章，左鍵單擊即切換，支援隱藏桌面懸浮窗。" },
      { tag: "零負擔開源", title: "0.5 MB 單檔案 · 可選本機模型", desc: "平時純詞典規則執行，零額外記憶體；可在設定中掛載本機 GGUF 模型並限制 CPU 執行緒與自動休眠。" }
    ],
    storiesTitle: "來自真實辦公與開發場景的實測",
    storiesSubtitle: "不靠雲端 API、不交出輸入紀錄，把安全感與響應速度握在自己手裡。",
    stories: [
      { role: "獨立開發者 · 跨境溝通", metric: "每天省下 40 分鐘", quote: "以前寫日語回覆要先開網頁翻譯再貼上，現在聊天框裡直接打拼音出商務敬語，還能順手對照假名確認意思。" },
      { role: "日語學習者 · 筆記整理", metric: "助詞糾錯命中率提升", quote: "最怕把「日本語が好き」寫成「を」，全選按一下 Ctrl+Shift+G 就能直接看到紅綠 Diff 與中文原因。" },
      { role: "輕薄筆電用戶 · 無獨顯環境", metric: "單檔案 0.5 MB", quote: "裝在只有內顯的辦公筆電上也完全不發熱，沒有幾百 MB 的瀏覽器外殼，打字和切窗都跟系統內建一樣輕。" }
    ],
    changelogTitle: "更新歷史",
    changelogSubtitle: "持續迭代，所有原始碼與發行包均可在 GitHub 公開審計。",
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
      license: "MIT 開源協議",
      sourceLink: "GitHub 倉庫",
      releasesLink: "所有發行版",
      issuesLink: "回報問題"
    }
  },
  en: {
    nav: {
      features: "Features",
      playground: "Playground",
      stories: "Use Cases",
      changelog: "Changelog",
      github: "GitHub",
      searchLangPlaceholder: "Filter language...",
      noLangMatch: "No matching language",
      themeLabel: "Appearance"
    },
    hero: {
      badge: "v0.2.0-alpha.1 Pre-release · MIT · 0.5 MB",
      titleLine1: "Type Chinese. Output Natural Japanese.",
      titleLine2: "100% Offline. Zero GPU Required.",
      subtitle: "An Apple-inspired trilingual IME (Chinese, English, Japanese) crafted for ultra-light laptops. Real-time bilingual glosses, offline grammar diff checks, dynamic taskbar indicator, and Glisse Liquid Glass.",
      downloadBtn: "Download v0.2.0-alpha.1",
      githubBtn: "View Source on GitHub",
      metaLine: "Runs 100% locally · Never uploads keystrokes · Windows 10/11 (x64)"
    },
    playground: {
      title: "Interactive Liquid Glass Studio",
      subtitle: "Switch modes, Japanese politeness registers, or glass materials right here.",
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
      grammarBtn: "✦ Try Selection Grammar Check (Ctrl+Shift+G)",
      grammarTitle: "Offline Grammar Diff Preview",
      grammarExplain: "Detects particle misuse (を→が / を→へ) and redundant です after ます with zero network latency."
    },
    featuresTitle: "Engineered for Speed & Restraint",
    featuresSubtitle: "Every interaction stays featherweight—no bloated browser shell or GPU overhead.",
    features: [
      { tag: "Zh → Ja Direct", title: "Pinyin to Japanese with Furigana", desc: "Type continuous Pinyin sentences and get instant Japanese candidates with furigana readings, Chinese glosses, and tone tags." },
      { tag: "Trilingual", title: "Chinese, English & Japanese in One", desc: "Cycle modes via Ctrl+Space or Shift tap, toggle English with CapsLock, complete words, and convert Romaji to Kana/Kanji." },
      { tag: "Offline Diff", title: "Selection Grammar Correction", desc: "Select any Japanese paragraph and press Ctrl+Shift+G to inspect red/green diffs, explanations, and replace in place." },
      { tag: "Glisse Optics", title: "Frosted & Liquid Glass", desc: "Ports Glisse's 256-sample Squircle Bezel & Snell's Law (IOR 1.5) refraction with 30° directional rim shine." },
      { tag: "Taskbar Native", title: "Dynamic Language Tray Badge", desc: "Renders crisp 日 / 中 / EN / あ indicators directly in your Windows taskbar. Left-click to switch, hide floating pill anytime." },
      { tag: "0.5 MB Portable", title: "Optional Local GGUF Bridge", desc: "Runs pure dictionaries by default (0 extra RAM); optionally attach a local GGUF model with CPU thread caps and idle auto-unload." }
    ],
    storiesTitle: "Field Notes from Real Workflows",
    storiesSubtitle: "Keep your keystrokes private and your laptop cool—no cloud APIs needed.",
    stories: [
      { role: "Indie Developer · Cross-Border Support", metric: "40 min saved daily", quote: "Instead of tabbing out to web translators for Japanese replies, I type Pinyin straight into chat and pick business keigo with furigana confirmation." },
      { role: "Japanese Learner · Note Taking", metric: "Instant particle catches", quote: "Pressing Ctrl+Shift+G on a selected sentence immediately flags を/が mix-ups and redundant です with clear Chinese/English notes." },
      { role: "Ultrabook User · Integrated Graphics", metric: "0.5 MB single binary", quote: "No 200 MB Electron runtime, no fan spin. It feels as responsive as the built-in OS input method." }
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
      license: "MIT License",
      sourceLink: "GitHub Repo",
      releasesLink: "Releases",
      issuesLink: "Report Issue"
    }
  },
  ja: {
    nav: {
      features: "主な機能",
      playground: "体験スタジオ",
      stories: "活用事例",
      changelog: "更新履歴",
      github: "GitHub",
      searchLangPlaceholder: "言語を検索...",
      noLangMatch: "該当する言語がありません",
      themeLabel: "外観"
    },
    hero: {
      badge: "v0.2.0-alpha.1 プレリリース · MIT · 0.5 MB",
      titleLine1: "中国語ピンインから、自然な日本語へ。",
      titleLine2: "完全オフライン・GPU不要で軽快動作。",
      subtitle: "Apple スタイルの洗練された日中英トライリンガル入力システム。ピンインからの即時日本語変換・ふりがな対照・選択範囲のオフライン文法校正・Glisse 液体ガラス表現を搭載。",
      downloadBtn: "v0.2.0-alpha.1 をダウンロード",
      githubBtn: "GitHub でソースを見る",
      metaLine: "100% ローカル処理 · 入力内容は送信されません · Windows 10/11 (x64)"
    },
    playground: {
      title: "インタラクティブ Liquid Glass スタジオ",
      subtitle: "入力モード・敬語トーン・ガラス質感を切り替えて即時変換をお試しください。",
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
      grammarBtn: "✦ 選択範囲の文法校正を試す (Ctrl+Shift+G)",
      grammarTitle: "オフライン文法 Diff 校正プレビュー",
      grammarExplain: "助詞の誤用（を→が / を→へ）や「ましたです」等の二重表現を瞬時に検出・置換します。"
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
    storiesTitle: "実際の利用シーンからのフィードバック",
    storiesSubtitle: "クラウド API に頼らず、プライバシーとレスポンスを両立。",
    stories: [
      { role: "個人開発者 · 海外ユーザー対応", metric: "毎日 40 分短縮", quote: "翻訳サイトを開く手間がなくなり、チャット欄でピンインを打つだけでビジネス敬語とふりがなが出て安心です。" },
      { role: "日本語学習者 · メモ作成", metric: "助詞ミスを即座に発見", quote: "Ctrl+Shift+G を押すだけで「を」と「が」の誤用や冗長な「です」を分かりやすく指摘してくれます。" },
      { role: "薄型ノート PC · オンボード GPU", metric: "単体 0.5 MB", quote: "数百 MB の Electron 製アプリと違い、ファンも回らず OS 標準 IME のように軽快です。" }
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
      license: "MIT ライセンス",
      sourceLink: "GitHub リポジトリ",
      releasesLink: "リリース一覧",
      issuesLink: "バグ報告"
    }
  },
  ko: {
    nav: {
      features: "주요 기능",
      playground: "체험하기",
      stories: "사용 사례",
      changelog: "업데이트 기록",
      github: "GitHub",
      searchLangPlaceholder: "언어 검색...",
      noLangMatch: "일치하는 언어 없음",
      themeLabel: "테마"
    },
    hero: {
      badge: "v0.2.0-alpha.1 프리릴리스 · MIT · 0.5 MB",
      titleLine1: "중국어 병음으로, 자연스러운 일본어를 바로 입력.",
      titleLine2: "완전 오프라인 · 외장 GPU 없이도 쾌적하게.",
      subtitle: "Apple 감성의 중·영·일 3개국어 통합 입력기. 실시간 중일 대조, 선택 영역 오프라인 문법 교정, 작업 표시줄 동적 아이콘 및 Glisse 리퀴드 글래스를 제공합니다.",
      downloadBtn: "v0.2.0-alpha.1 다운로드",
      githubBtn: "GitHub 소스 보기",
      metaLine: "100% 로컬 실행 · 키 입력 업로드 없음 · Windows 10/11 (x64)"
    },
    playground: {
      title: "인터랙티브 Liquid Glass 스튜디오",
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
      grammarBtn: "✦ 선택 문장 문법 교정 체험 (Ctrl+Shift+G)",
      grammarTitle: "오프라인 문법 Diff 교정 미리보기",
      grammarExplain: "조사 오류(を→が / を→へ)와 불필요한 です 중복을 네트워크 지연 없이 즉시 교정합니다."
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
    storiesTitle: "실제 업무와 학습 환경의 피드백",
    storiesSubtitle: "클라우드 API 없이도 빠르고 안전한 다국어 입력 경험을 제공합니다.",
    stories: [
      { role: "인디 개발자 · 글로벌 지원", metric: "하루 40분 절약", quote: "웹 번역기를 오갈 필요 없이 채팅창에서 바로 병음으로 비즈니스 일본어를 입력하고 후리가나로 확인할 수 있습니다." },
      { role: "일본어 학습자 · 노트 정리", metric: "조사 실수 즉시 교정", quote: "Ctrl+Shift+G만 누르면 조사 오용과 중복 경어를 Diff로 바로 짚어줘서 학습에 큰 도움이 됩니다." },
      { role: "울트라북 사용자 · 내장 그래픽", metric: "0.5 MB 단일 파일", quote: "무거운 Electron 런타임 없이 0.5 MB로 가볍고 발열이 전혀 없습니다." }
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
      license: "MIT 라이선스",
      sourceLink: "GitHub 저장소",
      releasesLink: "릴리스 목록",
      issuesLink: "이슈 제보"
    }
  },
  fr: {
    nav: {
      features: "Fonctionnalités",
      playground: "Studio",
      stories: "Retours",
      changelog: "Historique",
      github: "GitHub",
      searchLangPlaceholder: "Filtrer une langue...",
      noLangMatch: "Aucune langue trouvée",
      themeLabel: "Apparence"
    },
    hero: {
      badge: "v0.2.0-alpha.1 Pré-version · MIT · 0,5 Mo",
      titleLine1: "Tapez en chinois. Écrivez en japonais naturel.",
      titleLine2: "100 % hors ligne. Fluide sans GPU dédié.",
      subtitle: "Un IME trilingue (chinois, anglais, japonais) d'inspiration Apple. Traduction directe avec furigana, correction grammaticale hors ligne par sélection, icône dynamique dans la barre des tâches et verre liquide Glisse.",
      downloadBtn: "Télécharger v0.2.0-alpha.1",
      githubBtn: "Code source sur GitHub",
      metaLine: "100 % local · Zéro télémétrie · Windows 10/11 (x64)"
    },
    playground: {
      title: "Studio Interactif Liquid Glass",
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
      grammarBtn: "✦ Tester la correction grammaticale (Ctrl+Shift+G)",
      grammarTitle: "Aperçu Diff grammatical hors ligne",
      grammarExplain: "Corrige instantanément les particules (を→が / を→へ) et les redondances です sans connexion."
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
    storiesTitle: "Retours en conditions réelles",
    storiesSubtitle: "Gardez vos saisies sur votre machine tout en profitant d'une réactivité immédiate.",
    stories: [
      { role: "Développeur indépendant", metric: "40 min gagnées / jour", quote: "Plus besoin de traducteur web : je tape le pinyin dans le chat et j'obtiens directement la formule business avec furigana." },
      { role: "Apprenant de japonais", metric: "Particules corrigées", quote: "Ctrl+Shift+G repère aussitôt les erreurs de particules を/が et explique la correction." },
      { role: "Ultrabook sans GPU", metric: "Binaire de 0,5 Mo", quote: "Aucun ventilateur ne s'emballe, aussi léger qu'un clavier système natif." }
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
      license: "Licence MIT",
      sourceLink: "Dépôt GitHub",
      releasesLink: "Versions",
      issuesLink: "Signaler un bug"
    }
  }
};
