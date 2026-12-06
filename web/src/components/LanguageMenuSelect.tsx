import { useEffect, useMemo, useRef, useState } from "react";
import { Button, Glass, SearchField } from "glisse";
import { Check, ChevronsUpDown, Globe } from "lucide-react";
import { LANGUAGES, type LocaleCode } from "../i18n";

interface LanguageMenuSelectProps {
  value: LocaleCode;
  onValueChange: (code: LocaleCode) => void;
  searchPlaceholder: string;
  emptyText: string;
}

/**
 * Fuses Glisse Select (compact trigger showing current choice),
 * Combobox (live type-to-filter SearchField), and Menu (spring origin-expand animation).
 */
export function LanguageMenuSelect({
  value,
  onValueChange,
  searchPlaceholder,
  emptyText
}: LanguageMenuSelectProps) {
  const [open, setOpen] = useState(false);
  const [query, setQuery] = useState("");
  const containerRef = useRef<HTMLDivElement>(null);

  const current = useMemo(
    () => LANGUAGES.find((l) => l.code === value) ?? LANGUAGES[0],
    [value]
  );

  const filtered = useMemo(() => {
    const q = query.trim().toLowerCase();
    if (!q) return LANGUAGES;
    return LANGUAGES.filter(
      (l) =>
        l.nativeName.toLowerCase().includes(q) ||
        l.englishName.toLowerCase().includes(q) ||
        l.code.toLowerCase().includes(q) ||
        l.keywords.toLowerCase().includes(q)
    );
  }, [query]);

  useEffect(() => {
    if (!open) {
      setQuery("");
      return;
    }

    const onDocPointerDown = (e: PointerEvent) => {
      if (containerRef.current && !containerRef.current.contains(e.target as Node)) {
        setOpen(false);
      }
    };

    const onKeyDown = (e: KeyboardEvent) => {
      if (e.key === "Escape") {
        setOpen(false);
      }
    };

    document.addEventListener("pointerdown", onDocPointerDown);
    document.addEventListener("keydown", onKeyDown);
    return () => {
      document.removeEventListener("pointerdown", onDocPointerDown);
      document.removeEventListener("keydown", onKeyDown);
    };
  }, [open]);

  return (
    <div ref={containerRef} className="lang-menu-anchor">
      <Button
        size="md"
        icon={<Globe stroke="currentColor" />}
        aria-label="Select language"
        aria-expanded={open}
        aria-haspopup="listbox"
        onClick={() => setOpen((prev) => !prev)}
      >
        <span className="lang-trigger-label">
          <span>{current.nativeName}</span>
          <ChevronsUpDown size={13} stroke="currentColor" style={{ opacity: 0.65 }} />
        </span>
      </Button>

      <div className={`lang-menu-popover ${open ? "is-open" : ""}`} aria-hidden={!open}>
        <Glass
          variant="regular"
          style={{
            borderRadius: 18,
            padding: 8,
            width: 248,
            boxShadow: "0 20px 50px rgba(0, 0, 0, 0.22)"
          }}
        >
          <div style={{ marginBottom: 6 }}>
            <SearchField
              size="sm"
              aria-label={searchPlaceholder}
              placeholder={searchPlaceholder}
              value={query}
              onValueChange={setQuery}
            />
          </div>

          <div role="listbox" aria-label="Languages" className="lang-menu-list">
            {filtered.length === 0 ? (
              <div className="lang-menu-empty">{emptyText}</div>
            ) : (
              filtered.map((lang) => {
                const selected = lang.code === value;
                return (
                  <button
                    key={lang.code}
                    type="button"
                    role="option"
                    aria-selected={selected}
                    className={`lang-menu-option ${selected ? "is-selected" : ""}`}
                    onClick={() => {
                      onValueChange(lang.code);
                      setOpen(false);
                    }}
                  >
                    <span className="lang-option-main">
                      <span className="lang-flag">{lang.flag}</span>
                      <span className="lang-names">
                        <span className="lang-native">{lang.nativeName}</span>
                        <span className="lang-en">{lang.englishName}</span>
                      </span>
                    </span>
                    {selected && <Check size={15} stroke="currentColor" className="lang-check" />}
                  </button>
                );
              })
            )}
          </div>
        </Glass>
      </div>
    </div>
  );
}
