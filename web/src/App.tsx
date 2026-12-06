import { useEffect, useState } from "react";
import { Button, Glass, Modal, SegmentedControl } from "glisse";
import { Download, ExternalLink, Moon, Sparkles, Sun } from "lucide-react";
import { LanguageMenuSelect } from "./components/LanguageMenuSelect";
import { TRANSLATIONS, type LocaleCode } from "./i18n";

function GitHubIcon() {
  return (
    <svg width="16" height="16" viewBox="0 0 24 24" fill="currentColor" aria-hidden="true">
      <path d="M12 .5C5.65.5.5 5.65.5 12c0 5.08 3.29 9.39 7.86 10.91.58.11.79-.25.79-.56 0-.28-.01-1.02-.02-2-3.2.7-3.88-1.54-3.88-1.54-.52-1.33-1.28-1.68-1.28-1.68-1.05-.72.08-.7.08-.7 1.16.08 1.77 1.19 1.77 1.19 1.03 1.77 2.7 1.26 3.36.96.1-.75.4-1.26.73-1.55-2.55-.29-5.23-1.28-5.23-5.68 0-1.25.45-2.28 1.19-3.08-.12-.29-.52-1.46.11-3.04 0 0 .97-.31 3.18 1.18a11.1 11.1 0 0 1 5.78 0c2.21-1.49 3.18-1.18 3.18-1.18.63 1.58.23 2.75.11 3.04.74.8 1.19 1.83 1.19 3.08 0 4.41-2.69 5.39-5.25 5.67.41.36.78 1.06.78 2.14 0 1.55-.01 2.8-.01 3.18 0 .31.21.68.8.56A11.51 11.51 0 0 0 23.5 12C23.5 5.65 18.35.5 12 .5Z" />
    </svg>
  );
}

const GITHUB_REPO = "https://github.com/alqnOffical/KotoFlow";
const GITHUB_RELEASES = "https://github.com/alqnOffical/KotoFlow/releases/tag/v0.2.0-alpha.1";
const GITHUB_ISSUES = "https://github.com/alqnOffical/KotoFlow/issues";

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
      casual: [
        { text: "keyboard", reading: "", meaning: "Spell check (1-edit)", tag: "EN" }
      ],
      business: [
        { text: "keyboard", reading: "", meaning: "Spell check (1-edit)", tag: "EN" }
      ]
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
      casual: [
        { text: "こんにちは", reading: "konnichiha", meaning: "平假名", tag: "あ" }
      ],
      business: [
        { text: "今日は", reading: "こんにちは", meaning: "你好", tag: "漢" }
      ]
    }
  }
};

export function App() {
  const [locale, setLocale] = useState<LocaleCode>("zh-CN");
  const [theme, setTheme] = useState<"light" | "dark">("light");
  const [demoMode, setDemoMode] = useState<DemoMode>("zh-ja");
  const [demoTone, setDemoTone] = useState<DemoTone>("polite");
  const [demoMaterial, setDemoMaterial] = useState<DemoMaterial>("clear");
  const [grammarOpen, setGrammarOpen] = useState(false);

  const t = TRANSLATIONS[locale];

  useEffect(() => {
    document.documentElement.setAttribute("data-theme", theme);
  }, [theme]);

  useEffect(() => {
    document.documentElement.lang = locale;
  }, [locale]);

  const activeCandidates = DEMO_DATA[demoMode].items[demoTone];

  return (
    <div className="app-root">
      {/* Backdrop marked with data-glisse-backdrop so Glisse bends & refracts it in every browser */}
      <div className="aurora-backdrop" data-glisse-backdrop="">
        <div className="aurora-orb orb-1" />
        <div className="aurora-orb orb-2" />
        <div className="aurora-orb orb-3" />
        <div className="aurora-grid" />
      </div>

      <div className="page-shell">
        {/* Floating Apple Liquid Glass Header */}
        <header className="topbar-wrap">
          <Glass style={{ borderRadius: 24, padding: "8px 14px" }}>
            <div className="topbar-inner">
              <a href="#top" className="brand-link">
                <span className="brand-squircle">あ</span>
                <span>KotoFlow</span>
              </a>

              <nav className="nav-links" aria-label="Primary">
                <a className="nav-link" href="#features">{t.nav.features}</a>
                <a className="nav-link" href="#playground">{t.nav.playground}</a>
                <a className="nav-link" href="#stories">{t.nav.stories}</a>
                <a className="nav-link" href="#changelog">{t.nav.changelog}</a>
              </nav>

              <div className="nav-actions">
                <LanguageMenuSelect
                  value={locale}
                  onValueChange={setLocale}
                  searchPlaceholder={t.nav.searchLangPlaceholder}
                  emptyText={t.nav.noLangMatch}
                />

                <Button
                  size="md"
                  aria-label={t.nav.themeLabel}
                  icon={theme === "dark" ? <Sun stroke="currentColor" /> : <Moon stroke="currentColor" />}
                  onClick={() => setTheme((prev) => (prev === "dark" ? "light" : "dark"))}
                />

                <a href={GITHUB_REPO} target="_blank" rel="noreferrer" style={{ textDecoration: "none" }}>
                  <Button size="md" icon={<GitHubIcon />} aria-label={t.nav.github}>
                    {t.nav.github}
                  </Button>
                </a>
              </div>
            </div>
          </Glass>
        </header>

        {/* Hero */}
        <main id="top" className="container">
          <section className="hero">
            <div className="hero-badge">
              <Glass style={{ borderRadius: 999, padding: "6px 14px" }}>
                <span>✨ {t.hero.badge}</span>
              </Glass>
            </div>

            <h1 className="hero-title">
              {t.hero.titleLine1}
              <br />
              {t.hero.titleLine2}
            </h1>

            <p className="hero-subtitle">{t.hero.subtitle}</p>

            <div className="hero-cta">
              <a href={GITHUB_RELEASES} target="_blank" rel="noreferrer" style={{ textDecoration: "none" }}>
                <Button variant="filled" size="lg" icon={<Download stroke="currentColor" />}>
                  {t.hero.downloadBtn}
                </Button>
              </a>
              <a href={GITHUB_REPO} target="_blank" rel="noreferrer" style={{ textDecoration: "none" }}>
                <Button size="lg" icon={<ExternalLink stroke="currentColor" />}>
                  {t.hero.githubBtn}
                </Button>
              </a>
            </div>

            <div className="hero-meta">{t.hero.metaLine}</div>
          </section>

          {/* Interactive Liquid Glass Playground */}
          <section id="playground" className="section">
            <div className="section-head">
              <h2 className="section-title">{t.playground.title}</h2>
              <p className="section-subtitle">{t.playground.subtitle}</p>
            </div>

            <Glass
              variant={demoMaterial}
              style={{ borderRadius: 26, padding: 22 }}
            >
              <div className="studio-controls">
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

              <div className="studio-ime-box">
                <div className="preedit-row">
                  <span className="preedit-code">{DEMO_DATA[demoMode].preedit}</span>
                  <Button
                    size="sm"
                    icon={<Sparkles stroke="currentColor" />}
                    onClick={() => setGrammarOpen(true)}
                  >
                    {t.playground.grammarBtn}
                  </Button>
                </div>

                <div className="candidate-list">
                  {activeCandidates.map((item, idx) => (
                    <div key={`${item.text}-${idx}`} className={`candidate-row ${idx === 0 ? "is-active" : ""}`}>
                      <div className="candidate-left">
                        <span style={{ opacity: 0.72, fontSize: 13 }}>{idx + 1}.</span>
                        <span className="candidate-main">{item.text}</span>
                        {item.reading && <span className="candidate-sub">[{item.reading}]</span>}
                        <span className="candidate-sub">· {item.meaning}</span>
                      </div>
                      <span className="candidate-tag">{item.tag}</span>
                    </div>
                  ))}
                </div>
              </div>
            </Glass>
          </section>

          {/* Features Bento Grid */}
          <section id="features" className="section">
            <div className="section-head">
              <h2 className="section-title">{t.featuresTitle}</h2>
              <p className="section-subtitle">{t.featuresSubtitle}</p>
            </div>

            <div className="bento-grid">
              {t.features.map((f) => (
                <Glass key={f.title} interactive style={{ borderRadius: 22, padding: 22 }}>
                  <span className="bento-tag">{f.tag}</span>
                  <h3 className="bento-title">{f.title}</h3>
                  <p className="bento-desc">{f.desc}</p>
                </Glass>
              ))}
            </div>
          </section>

          {/* Real-world Stories (inspired by alqn.cc.cd's real-workflow content) */}
          <section id="stories" className="section">
            <div className="section-head">
              <h2 className="section-title">{t.storiesTitle}</h2>
              <p className="section-subtitle">{t.storiesSubtitle}</p>
            </div>

            <div className="bento-grid">
              {t.stories.map((s) => (
                <Glass key={s.role} style={{ borderRadius: 22, padding: 22 }}>
                  <div className="story-metric">{s.metric}</div>
                  <h3 className="bento-title">{s.role}</h3>
                  <p className="bento-desc">“{s.quote}”</p>
                </Glass>
              ))}
            </div>
          </section>

          {/* Changelog / Release History */}
          <section id="changelog" className="section">
            <div className="section-head">
              <h2 className="section-title">{t.changelogTitle}</h2>
              <p className="section-subtitle">{t.changelogSubtitle}</p>
            </div>

            <div className="changelog-stack">
              {t.releases.map((rel) => (
                <Glass key={rel.version} style={{ borderRadius: 22, padding: 24 }}>
                  <div className="release-head">
                    <div style={{ display: "flex", alignItems: "center", gap: 10 }}>
                      <span className="release-version">{rel.version}</span>
                      <span className="release-badge">{rel.tag}</span>
                    </div>
                    <span style={{ fontSize: 13, color: "var(--lg-muted)" }}>{rel.date}</span>
                  </div>
                  <ul className="release-list">
                    {rel.highlights.map((h) => (
                      <li key={h}>{h}</li>
                    ))}
                  </ul>
                </Glass>
              ))}
            </div>
          </section>

          {/* Footer */}
          <footer className="footer">
            <Glass style={{ borderRadius: 22, padding: "22px 24px" }}>
              <div className="footer-inner">
                <div style={{ maxWidth: 560 }}>
                  <div style={{ fontWeight: 700, fontSize: 15, marginBottom: 4 }}>{t.footer.privacyTitle}</div>
                  <div style={{ fontSize: 13.5, color: "var(--lg-muted)", lineHeight: 1.5 }}>{t.footer.privacyDesc}</div>
                </div>

                <div className="footer-links">
                  <a href={GITHUB_REPO} target="_blank" rel="noreferrer" style={{ textDecoration: "none" }}>
                    <Button size="sm" icon={<GitHubIcon />}>{t.footer.sourceLink}</Button>
                  </a>
                  <a href={GITHUB_RELEASES} target="_blank" rel="noreferrer" style={{ textDecoration: "none" }}>
                    <Button size="sm">{t.footer.releasesLink}</Button>
                  </a>
                  <a href={GITHUB_ISSUES} target="_blank" rel="noreferrer" style={{ textDecoration: "none" }}>
                    <Button size="sm">{t.footer.issuesLink}</Button>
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
          <div className="diff-box">
            <span>私は日本語</span>
            <span className="diff-del">を</span>
            <span className="diff-add">が</span>
            <span>上手です、昨日学校</span>
            <span className="diff-del">を</span>
            <span className="diff-add">へ</span>
            <span>行きました</span>
            <span className="diff-del">です</span>
            <span>。</span>
          </div>
          <p style={{ margin: 0, fontSize: 14, color: "var(--lg-muted)", lineHeight: 1.6 }}>
            {t.playground.grammarExplain}
          </p>
        </Modal.Body>
        <Modal.Footer>
          <Button variant="filled" onClick={() => setGrammarOpen(false)}>OK</Button>
        </Modal.Footer>
      </Modal>
    </div>
  );
}
