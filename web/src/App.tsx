import { useEffect, useState } from "react";
import { MotionConfig, motion } from "motion/react";
import { Toaster, toast } from "sonner";
import { Button, Glass, Modal, SegmentedControl } from "glisse";
import {
  ArrowRight,
  CheckCircle2,
  Cpu,
  Download,
  ExternalLink,
  Languages,
  Layers,
  Monitor,
  Moon,
  Sparkles,
  Sun,
  Wand2
} from "lucide-react";
import { LanguageMenuSelect } from "./components/LanguageMenuSelect";
import { TRANSLATIONS, type LocaleCode } from "./i18n";

const GITHUB_REPO = "https://github.com/alqnOffical/KotoFlow";
const GITHUB_RELEASES = "https://github.com/alqnOffical/KotoFlow/releases/tag/v0.2.0-alpha.1";
const GITHUB_ISSUES = "https://github.com/alqnOffical/KotoFlow/issues";
const EASE_OUT_EMIL = [0.23, 1, 0.32, 1] as const;

function GitHubIcon() {
  return (
    <svg width="15" height="15" viewBox="0 0 24 24" fill="currentColor" aria-hidden="true">
      <path d="M12 .5C5.65.5.5 5.65.5 12c0 5.08 3.29 9.39 7.86 10.91.58.11.79-.25.79-.56 0-.28-.01-1.02-.02-2-3.2.7-3.88-1.54-3.88-1.54-.52-1.33-1.28-1.68-1.28-1.68-1.05-.72.08-.7.08-.7 1.16.08 1.77 1.19 1.77 1.19 1.03 1.77 2.7 1.26 3.36.96.1-.75.4-1.26.73-1.55-2.55-.29-5.23-1.28-5.23-5.68 0-1.25.45-2.28 1.19-3.08-.12-.29-.52-1.46.11-3.04 0 0 .97-.31 3.18 1.18a11.1 11.1 0 0 1 5.78 0c2.21-1.49 3.18-1.18 3.18-1.18.63 1.58.23 2.75.11 3.04.74.8 1.19 1.83 1.19 3.08 0 4.41-2.69 5.39-5.25 5.67.41.36.78 1.06.78 2.14 0 1.55-.01 2.8-.01 3.18 0 .31.21.68.8.56A11.51 11.51 0 0 0 23.5 12C23.5 5.65 18.35.5 12 .5Z" />
    </svg>
  );
}

type DemoMode = "zh-ja" | "zh" | "en" | "ja";
type DemoTone = "polite" | "casual" | "business";
type DemoMaterial = "regular" | "clear";

const DEMO_DATA: Record<
  DemoMode,
  {
    preedit: string;
    items: Record<DemoTone, Array<{ text: string; reading: string; meaning: string; tag: string }>>;
  }
> = {
  "zh-ja": {
    preedit: "jintianwoxihuanriyu",
    items: {
      polite: [
        { text: "今日私は日本語が好きです", reading: "きょうわたしはにほんごがすきです", meaning: "今天我喜欢日语", tag: "敬体" },
        { text: "今日は本当にいい天気ですね", reading: "きょうはほんとうにいいてんきですね", meaning: "今天天气真好", tag: "敬体" },
        { text: "ご確認のほどよろしくお願いいたします", reading: "ごかくにんのほどよろしくおねがいいたします", meaning: "请确认", tag: "商务" }
      ],
      casual: [
        { text: "今日俺、日本語が好きだよ", reading: "きょうおれ、にほんごがすきだよ", meaning: "今天我喜欢日语", tag: "口语" },
        { text: "今日めっちゃいい天気だね", reading: "きょうめっちゃいいてんきだね", meaning: "今天天气真好", tag: "口语" },
        { text: "確認してね", reading: "かくにんしてね", meaning: "请确认", tag: "口语" }
      ],
      business: [
        { text: "本日、わたくしは日本語を愛好しております", reading: "ほんじつ、わたくしはにほんごをあいこうしております", meaning: "今天我喜欢日语", tag: "商务" },
        { text: "本日は素晴らしいお天気ですね", reading: "ほんじつはすばらしいおてんきですね", meaning: "今天天气真好", tag: "商务" },
        { text: "ご確認のほどよろしくお願い申し上げます", reading: "ごかくにんのほどよろしくおねがいもうしあげます", meaning: "请确认", tag: "商务" }
      ]
    }
  },
  zh: {
    preedit: "jin'tian'wo'xi'huan'ri'yu",
    items: {
      polite: [
        { text: "今天我喜欢日语", reading: "jintianwoxihuanriyu", meaning: "整句联想", tag: "句" },
        { text: "今天", reading: "jintian", meaning: "分段选词", tag: "词" },
        { text: "毛玻璃", reading: "maoboli", meaning: "词组", tag: "拼" }
      ],
      casual: [
        { text: "今天我喜欢日语", reading: "jintianwoxihuanriyu", meaning: "整句联想", tag: "句" },
        { text: "貌似", reading: "maosi", meaning: "词组", tag: "拼" },
        { text: "液态玻璃", reading: "yetaiboli", meaning: "词组", tag: "拼" }
      ],
      business: [
        { text: "今天我喜欢日语", reading: "jintianwoxihuanriyu", meaning: "整句联想", tag: "句" },
        { text: "确认", reading: "queren", meaning: "词组", tag: "拼" }
      ]
    }
  },
  en: {
    preedit: "keyboad",
    items: {
      polite: [
        { text: "keyboard", reading: "", meaning: "Spell check (1-edit)", tag: "EN" },
        { text: "keyboards", reading: "", meaning: "Completion", tag: "EN" }
      ],
      casual: [{ text: "keyboard", reading: "", meaning: "Spell check (1-edit)", tag: "EN" }],
      business: [{ text: "keyboard", reading: "", meaning: "Spell check (1-edit)", tag: "EN" }]
    }
  },
  ja: {
    preedit: "konnichiha",
    items: {
      polite: [
        { text: "今日は", reading: "こんにちは", meaning: "你好", tag: "漢" },
        { text: "こんにちは", reading: "konnichiha", meaning: "平假名", tag: "あ" },
        { text: "コンニチハ", reading: "konnichiha", meaning: "片假名", tag: "ア" }
      ],
      casual: [{ text: "こんにちは", reading: "konnichiha", meaning: "平假名", tag: "あ" }],
      business: [{ text: "今日は", reading: "こんにちは", meaning: "你好", tag: "漢" }]
    }
  }
};

const FEATURE_ICONS = [
  <Languages size={18} stroke="currentColor" />,
  <Layers size={18} stroke="currentColor" />,
  <Wand2 size={18} stroke="currentColor" />,
  <Sparkles size={18} stroke="currentColor" />,
  <Monitor size={18} stroke="currentColor" />,
  <Cpu size={18} stroke="currentColor" />
];

export function App() {
  const [locale, setLocale] = useState<LocaleCode>("zh-CN");
  const [theme, setTheme] = useState<"light" | "dark">("light");
  const [demoMode, setDemoMode] = useState<DemoMode>("zh-ja");
  const [demoTone, setDemoTone] = useState<DemoTone>("polite");
  const [demoMaterial, setDemoMaterial] = useState<DemoMaterial>("clear");
  const [selectedCandidate, setSelectedCandidate] = useState(0);
  const [grammarOpen, setGrammarOpen] = useState(false);

  const t = TRANSLATIONS[locale];

  useEffect(() => {
    document.documentElement.setAttribute("data-theme", theme);
  }, [theme]);

  useEffect(() => {
    document.documentElement.lang = locale;
  }, [locale]);

  useEffect(() => {
    setSelectedCandidate(0);
  }, [demoMode, demoTone]);

  const activeCandidates = DEMO_DATA[demoMode].items[demoTone];

  return (
    <MotionConfig reducedMotion="user">
      <Toaster position="bottom-center" theme={theme} />

      <div className="relative min-h-screen">
        {/* Live Aurora Backdrop marked with data-glisse-backdrop so Glisse refracts it */}
        <div className="aurora-backdrop" data-glisse-backdrop="">
          <div className="aurora-orb orb-1" />
          <div className="aurora-orb orb-2" />
          <div className="aurora-orb orb-3" />
          <div className="aurora-grid" />
        </div>

        <div className="relative z-10">
          {/* Sticky Apple Liquid Glass Header */}
          <header className="sticky top-3.5 z-40 mx-auto max-w-[1120px] px-4 sm:px-6">
            <Glass style={{ borderRadius: 22, padding: "8px 14px" }}>
              <div className="flex items-center justify-between gap-4">
                <a
                  href="#top"
                  className="inline-flex items-center gap-2.5 text-[15.5px] font-bold tracking-tight text-inherit no-underline"
                >
                  <span
                    className="grid h-7 w-7 place-items-center rounded-[8px] text-[15px] font-bold text-white shadow-sm"
                    style={{ background: "linear-gradient(135deg, #3898ff, #5856d6)" }}
                  >
                    あ
                  </span>
                  <span>KotoFlow</span>
                </a>

                <nav className="hidden items-center gap-1 md:flex" aria-label="Primary">
                  <a className="rounded-full px-3 py-1.5 text-[13.5px] font-medium opacity-80 transition hover:bg-[var(--lg-hover)] hover:opacity-100" href="#playground">
                    {t.nav.playground}
                  </a>
                  <a className="rounded-full px-3 py-1.5 text-[13.5px] font-medium opacity-80 transition hover:bg-[var(--lg-hover)] hover:opacity-100" href="#features">
                    {t.nav.features}
                  </a>
                  <a className="rounded-full px-3 py-1.5 text-[13.5px] font-medium opacity-80 transition hover:bg-[var(--lg-hover)] hover:opacity-100" href="#workflows">
                    {t.nav.workflows}
                  </a>
                  <a className="rounded-full px-3 py-1.5 text-[13.5px] font-medium opacity-80 transition hover:bg-[var(--lg-hover)] hover:opacity-100" href="#changelog">
                    {t.nav.changelog}
                  </a>
                </nav>

                <div className="flex items-center gap-2">
                  <LanguageMenuSelect
                    value={locale}
                    onValueChange={setLocale}
                    searchPlaceholder={t.nav.searchLangPlaceholder}
                    emptyText={t.nav.noLangMatch}
                  />

                  <Button
                    size="md"
                    className="tactile-press cursor-pointer"
                    aria-label={t.nav.themeLabel}
                    icon={theme === "dark" ? <Sun size={15} stroke="currentColor" /> : <Moon size={15} stroke="currentColor" />}
                    onClick={() => setTheme((prev) => (prev === "dark" ? "light" : "dark"))}
                  />

                  <a href={GITHUB_REPO} target="_blank" rel="noreferrer" className="no-underline">
                    <Button size="md" className="tactile-press cursor-pointer" icon={<GitHubIcon />} aria-label={t.nav.github}>
                      <span className="hidden sm:inline">{t.nav.github}</span>
                    </Button>
                  </a>
                </div>
              </div>
            </Glass>
          </header>

          <main id="top" className="mx-auto max-w-[1120px] px-4 sm:px-6">
            {/* Screen 1: Hero (single focused entrance, Taste layout discipline) */}
            <section className="flex min-h-[calc(100vh-92px)] flex-col items-center justify-center py-12 text-center">
              <motion.div
                initial={{ opacity: 0, y: 12 }}
                animate={{ opacity: 1, y: 0 }}
                transition={{ duration: 0.28, ease: EASE_OUT_EMIL }}
                className="flex flex-col items-center"
              >
                <div className="mb-5">
                  <Glass style={{ borderRadius: 999, padding: "6px 14px" }}>
                    <span className="inline-flex items-center gap-1.5 text-xs font-semibold">
                      <Sparkles size={13} stroke="currentColor" className="text-[var(--lg-fill)]" />
                      {t.hero.badge}
                    </span>
                  </Glass>
                </div>

                <h1 className="mx-auto mb-5 max-w-4xl text-[38px] font-bold leading-[1.08] tracking-[-0.035em] sm:text-[56px]">
                  {t.hero.titleLine1}
                  <br />
                  {t.hero.titleLine2}
                </h1>

                <p className="mx-auto mb-8 max-w-2xl text-base leading-relaxed text-[var(--lg-muted)] sm:text-[18.5px]">
                  {t.hero.subtitle}
                </p>

                <div className="mb-4 flex flex-wrap items-center justify-center gap-3">
                  <a href={GITHUB_RELEASES} target="_blank" rel="noreferrer" className="no-underline">
                    <Button variant="filled" size="lg" className="tactile-press cursor-pointer" icon={<Download size={16} stroke="currentColor" />}>
                      {t.hero.downloadBtn}
                    </Button>
                  </a>
                  <a href={GITHUB_REPO} target="_blank" rel="noreferrer" className="no-underline">
                    <Button size="lg" className="tactile-press cursor-pointer" icon={<ExternalLink size={16} stroke="currentColor" />}>
                      {t.hero.githubBtn}
                    </Button>
                  </a>
                </div>

                <p className="text-xs text-[var(--lg-muted)]">{t.hero.metaLine}</p>
              </motion.div>
            </section>

            {/* Screen 2: Interactive Live App Frame & Liquid Glass Studio */}
            <section id="playground" className="py-16">
              <div className="mb-9 text-center">
                <h2 className="mb-2.5 text-[28px] font-bold tracking-[-0.028em] sm:text-[38px]">
                  {t.playground.title}
                </h2>
                <p className="mx-auto max-w-xl text-[15.5px] leading-relaxed text-[var(--lg-muted)]">
                  {t.playground.subtitle}
                </p>
              </div>

              <Glass variant={demoMaterial} style={{ borderRadius: 24, padding: 22 }}>
                <div className="mb-5 flex flex-wrap items-center justify-between gap-3">
                  <SegmentedControl
                    aria-label="Input Mode"
                    value={demoMode}
                    onValueChange={(v) => setDemoMode(v as DemoMode)}
                    items={[
                      { value: "zh-ja", label: t.playground.modeZhJa },
                      { value: "zh", label: t.playground.modeZh },
                      { value: "en", label: t.playground.modeEn },
                      { value: "ja", label: t.playground.modeJa }
                    ]}
                  />

                  <SegmentedControl
                    aria-label="Japanese Tone"
                    value={demoTone}
                    onValueChange={(v) => setDemoTone(v as DemoTone)}
                    items={[
                      { value: "polite", label: t.playground.tonePolite },
                      { value: "casual", label: t.playground.toneCasual },
                      { value: "business", label: t.playground.toneBusiness }
                    ]}
                  />

                  <SegmentedControl
                    aria-label={t.playground.materialLabel}
                    value={demoMaterial}
                    onValueChange={(v) => setDemoMaterial(v as DemoMaterial)}
                    items={[
                      { value: "regular", label: t.playground.frosted },
                      { value: "clear", label: t.playground.liquid }
                    ]}
                  />
                </div>

                <div className="flex flex-col gap-3">
                  <div className="flex flex-wrap items-center justify-between gap-2 border-b border-[var(--lg-separator)] pb-3">
                    <span
                      className="text-sm font-semibold"
                      style={{ fontFamily: "var(--apple-mono)" }}
                    >
                      {DEMO_DATA[demoMode].preedit}
                    </span>

                    <Button
                      size="sm"
                      className="tactile-press cursor-pointer"
                      icon={<Wand2 size={14} stroke="currentColor" />}
                      onClick={() => setGrammarOpen(true)}
                    >
                      {t.playground.grammarBtn}
                    </Button>
                  </div>

                  <div className="flex flex-col gap-1.5" role="listbox" aria-label="Candidates">
                    {activeCandidates.map((item, idx) => {
                      const active = idx === selectedCandidate;
                      return (
                        <button
                          key={`${item.text}-${idx}`}
                          type="button"
                          role="option"
                          aria-selected={active}
                          onClick={() => {
                            setSelectedCandidate(idx);
                            toast.success(item.text);
                          }}
                          className={`tactile-press flex w-full cursor-pointer items-center justify-between gap-3 rounded-xl px-3.5 py-2.5 text-left transition-colors ${
                            active
                              ? "bg-[var(--lg-fill)] text-white"
                              : "hover:bg-[var(--lg-hover)]"
                          }`}
                        >
                          <div className="flex flex-wrap items-baseline gap-2.5">
                            <span className="text-xs font-medium opacity-75">{idx + 1}.</span>
                            <span className="text-[16.5px] font-semibold">{item.text}</span>
                            {item.reading && (
                              <span className="text-[13px] opacity-80">[{item.reading}]</span>
                            )}
                            <span className="text-[13px] opacity-80">· {item.meaning}</span>
                          </div>
                          <span
                            className={`shrink-0 whitespace-nowrap rounded-full px-2.5 py-0.5 text-[11px] font-semibold ${
                              active ? "bg-white/25 text-white" : "bg-[var(--lg-within)]"
                            }`}
                          >
                            {item.tag}
                          </span>
                        </button>
                      );
                    })}
                  </div>
                </div>
              </Glass>
            </section>

            {/* Screen 3: Core Features Bento Grid (Lucide icons, zero emoji) */}
            <section id="features" className="py-16">
              <div className="mb-9 text-center">
                <h2 className="mb-2.5 text-[28px] font-bold tracking-[-0.028em] sm:text-[38px]">
                  {t.featuresTitle}
                </h2>
                <p className="mx-auto max-w-xl text-[15.5px] leading-relaxed text-[var(--lg-muted)]">
                  {t.featuresSubtitle}
                </p>
              </div>

              <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-3">
                {t.features.map((f, i) => (
                  <Glass key={f.title} interactive style={{ borderRadius: 22, padding: 22 }}>
                    <div className="mb-3 flex items-center justify-between">
                      <span className="text-xs font-semibold text-[var(--lg-fill)]">{f.tag}</span>
                      <span className="inline-flex h-8 w-8 items-center justify-center rounded-lg bg-[var(--lg-within)] text-[var(--lg-foreground)]">
                        {FEATURE_ICONS[i]}
                      </span>
                    </div>
                    <h3 className="mb-2 text-[17.5px] font-semibold tracking-tight">{f.title}</h3>
                    <p className="m-0 text-sm leading-relaxed text-[var(--lg-muted)]">{f.desc}</p>
                  </Glass>
                ))}
              </div>
            </section>

            {/* Screen 4: Real Workflow Comparison (alqn.cc.cd section coverage, zero fabricated metrics) */}
            <section id="workflows" className="py-16">
              <div className="mb-9 text-center">
                <h2 className="mb-2.5 text-[28px] font-bold tracking-[-0.028em] sm:text-[38px]">
                  {t.workflowsTitle}
                </h2>
                <p className="mx-auto max-w-xl text-[15.5px] leading-relaxed text-[var(--lg-muted)]">
                  {t.workflowsSubtitle}
                </p>
              </div>

              <div className="grid grid-cols-1 gap-4 lg:grid-cols-3">
                {t.workflows.map((w) => (
                  <Glass key={w.title} style={{ borderRadius: 22, padding: 22 }}>
                    <span className="mb-2 inline-block rounded-full bg-[var(--lg-within)] px-2.5 py-0.5 text-[11.5px] font-semibold text-[var(--lg-fill)]">
                      {w.badge}
                    </span>
                    <h3 className="mb-3 text-[17.5px] font-semibold tracking-tight">{w.title}</h3>
                    <p className="mb-2.5 text-[13.5px] leading-relaxed text-[var(--lg-muted)]">
                      {w.before}
                    </p>
                    <div className="flex items-start gap-2 rounded-xl bg-[var(--lg-within)] p-3 text-[13.5px] leading-relaxed">
                      <CheckCircle2 size={16} stroke="currentColor" className="mt-0.5 shrink-0 text-[var(--lg-on)]" />
                      <span>{w.after}</span>
                    </div>
                  </Glass>
                ))}
              </div>
            </section>

            {/* Screen 5: Changelog */}
            <section id="changelog" className="py-16">
              <div className="mb-9 text-center">
                <h2 className="mb-2.5 text-[28px] font-bold tracking-[-0.028em] sm:text-[38px]">
                  {t.changelogTitle}
                </h2>
                <p className="mx-auto max-w-xl text-[15.5px] leading-relaxed text-[var(--lg-muted)]">
                  {t.changelogSubtitle}
                </p>
              </div>

              <div className="mx-auto flex max-w-3xl flex-col gap-4">
                {t.releases.map((rel) => (
                  <Glass key={rel.version} style={{ borderRadius: 22, padding: 24 }}>
                    <div className="mb-3 flex flex-wrap items-center justify-between gap-2">
                      <div className="flex items-center gap-2.5">
                        <span className="text-xl font-bold tracking-tight">{rel.version}</span>
                        <span className="rounded-full bg-[var(--lg-within)] px-2.5 py-0.5 text-xs font-semibold">
                          {rel.tag}
                        </span>
                      </div>
                      <span className="text-xs text-[var(--lg-muted)]">{rel.date}</span>
                    </div>
                    <ul className="m-0 flex list-disc flex-col gap-1.5 pl-5 text-sm leading-relaxed text-[var(--lg-muted)]">
                      {rel.highlights.map((h) => (
                        <li key={h}>{h}</li>
                      ))}
                    </ul>
                  </Glass>
                ))}
              </div>
            </section>

            {/* Footer */}
            <footer className="pb-16 pt-8">
              <Glass style={{ borderRadius: 22, padding: "22px 24px" }}>
                <div className="flex flex-wrap items-center justify-between gap-4">
                  <div className="max-w-xl">
                    <div className="mb-1 text-[15px] font-bold">{t.footer.privacyTitle}</div>
                    <div className="text-[13.5px] leading-relaxed text-[var(--lg-muted)]">
                      {t.footer.privacyDesc}
                    </div>
                  </div>

                  <div className="flex flex-wrap items-center gap-2.5">
                    <a href={GITHUB_REPO} target="_blank" rel="noreferrer" className="no-underline">
                      <Button size="sm" className="tactile-press cursor-pointer" icon={<GitHubIcon />}>
                        {t.footer.sourceLink}
                      </Button>
                    </a>
                    <a href={GITHUB_RELEASES} target="_blank" rel="noreferrer" className="no-underline">
                      <Button size="sm" className="tactile-press cursor-pointer" icon={<ArrowRight size={14} stroke="currentColor" />}>
                        {t.footer.releasesLink}
                      </Button>
                    </a>
                    <a href={GITHUB_ISSUES} target="_blank" rel="noreferrer" className="no-underline">
                      <Button size="sm" className="tactile-press cursor-pointer">
                        {t.footer.issuesLink}
                      </Button>
                    </a>
                  </div>
                </div>
              </Glass>
            </footer>
          </main>
        </div>

        {/* Offline Grammar Check Modal Demo */}
        <Modal open={grammarOpen} onOpenChange={setGrammarOpen} size="md">
          <Modal.Header>
            <Modal.Title>{t.playground.grammarTitle}</Modal.Title>
          </Modal.Header>
          <Modal.Body>
            <div className="mb-3 rounded-xl bg-[var(--lg-within)] px-4 py-3.5 text-base leading-relaxed">
              <span>私は日本語</span>
              <span className="mx-0.5 text-[#ff453a] line-through">を</span>
              <span className="mx-0.5 font-semibold text-[#30d158]">が</span>
              <span>上手です、昨日学校</span>
              <span className="mx-0.5 text-[#ff453a] line-through">を</span>
              <span className="mx-0.5 font-semibold text-[#30d158]">へ</span>
              <span>行きました</span>
              <span className="mx-0.5 text-[#ff453a] line-through">です</span>
              <span>。</span>
            </div>
            <p className="m-0 text-sm leading-relaxed text-[var(--lg-muted)]">
              {t.playground.grammarExplain}
            </p>
          </Modal.Body>
          <Modal.Footer>
            <Button onClick={() => setGrammarOpen(false)} className="cursor-pointer">
              Esc
            </Button>
            <Button
              variant="filled"
              className="tactile-press cursor-pointer"
              onClick={() => {
                setGrammarOpen(false);
                toast.success(t.playground.replacedToast);
              }}
            >
              {t.playground.replaceBtn}
            </Button>
          </Modal.Footer>
        </Modal>
      </div>
    </MotionConfig>
  );
}
