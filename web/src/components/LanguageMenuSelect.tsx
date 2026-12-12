import { useMemo, useState } from "react";
import * as Popover from "@radix-ui/react-popover";
import { AnimatePresence, motion } from "motion/react";
import { Button, Glass, SearchField } from "glisse";
import { Check, ChevronsUpDown, Globe } from "lucide-react";
import { LANGUAGES, type LocaleCode } from "../i18n";

interface LanguageMenuSelectProps {
  value: LocaleCode;
  onValueChange: (code: LocaleCode) => void;
  searchPlaceholder: string;
  emptyText: string;
}

const EASE_OUT_EMIL = [0.23, 1, 0.32, 1] as const;

/**
 * Fuses Select (compact trigger), Combobox (live SearchField filtering),
 * and Menu (Emil-calibrated 180ms ease-out origin-expand animation via Radix Popover).
 */
export function LanguageMenuSelect({
  value,
  onValueChange,
  searchPlaceholder,
  emptyText
}: LanguageMenuSelectProps) {
  const [open, setOpen] = useState(false);
  const [query, setQuery] = useState("");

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

  const handleOpenChange = (nextOpen: boolean) => {
    setOpen(nextOpen);
    if (!nextOpen) {
      setQuery("");
    }
  };

  return (
    <Popover.Root open={open} onOpenChange={handleOpenChange}>
      <Popover.Anchor asChild>
        <div className="inline-flex">
          <Button
            size="md"
            className="tactile-press cursor-pointer whitespace-nowrap"
            icon={<Globe size={15} stroke="currentColor" />}
            aria-label="Select language"
            aria-expanded={open}
            aria-haspopup="listbox"
            onClick={() => handleOpenChange(!open)}
          >
            <span className="inline-flex items-center gap-1 whitespace-nowrap">
              <span className="hidden sm:inline">{current.nativeName}</span>
              <span className="sm:hidden">{current.shortBadge}</span>
              <ChevronsUpDown size={13} stroke="currentColor" className="opacity-65" />
            </span>
          </Button>
        </div>
      </Popover.Anchor>

      <AnimatePresence>
        {open && (
          <Popover.Portal forceMount>
            <Popover.Content
              align="end"
              sideOffset={8}
              onOpenAutoFocus={(e) => e.preventDefault()}
              className="z-50 outline-none"
            >
              <motion.div
                initial={{ opacity: 0, scale: 0.94, y: -4 }}
                animate={{ opacity: 1, scale: 1, y: 0 }}
                exit={{ opacity: 0, scale: 0.96, y: -2 }}
                transition={{ duration: 0.18, ease: EASE_OUT_EMIL }}
                style={{ transformOrigin: "top right" }}
              >
                <Glass
                  variant="regular"
                  style={{
                    borderRadius: 18,
                    padding: 8,
                    width: 256,
                    boxShadow: "0 20px 48px rgba(0, 0, 0, 0.22)"
                  }}
                >
                  <div className="mb-1.5">
                    <SearchField
                      size="sm"
                      aria-label={searchPlaceholder}
                      placeholder={searchPlaceholder}
                      value={query}
                      onValueChange={setQuery}
                    />
                  </div>

                  <div role="listbox" aria-label="Languages" className="flex max-h-64 flex-col gap-0.5 overflow-y-auto">
                    {filtered.length === 0 ? (
                      <div className="px-3 py-3 text-center text-xs text-[var(--lg-muted)]">
                        {emptyText}
                      </div>
                    ) : (
                      filtered.map((lang) => {
                        const selected = lang.code === value;
                        return (
                          <button
                            key={lang.code}
                            type="button"
                            role="option"
                            aria-selected={selected}
                            onClick={() => {
                              onValueChange(lang.code);
                              handleOpenChange(false);
                            }}
                            className={`tactile-press flex w-full cursor-pointer items-center justify-between rounded-[10px] px-2.5 py-2 text-left transition-colors ${
                              selected ? "bg-[var(--lg-selection)]" : "hover:bg-[var(--lg-hover)]"
                            }`}
                          >
                            <span className="flex items-center gap-2.5">
                              <span className="inline-flex h-6 w-6 items-center justify-center rounded-md bg-[var(--lg-within)] text-[11px] font-semibold">
                                {lang.shortBadge}
                              </span>
                              <span className="flex flex-col">
                                <span className="text-[13.5px] font-semibold leading-tight">
                                  {lang.nativeName}
                                </span>
                                <span className="text-[11px] text-[var(--lg-muted)]">
                                  {lang.englishName}
                                </span>
                              </span>
                            </span>
                            {selected && (
                              <Check size={15} stroke="currentColor" className="text-[var(--lg-fill)]" />
                            )}
                          </button>
                        );
                      })
                    )}
                  </div>
                </Glass>
              </motion.div>
            </Popover.Content>
          </Popover.Portal>
        )}
      </AnimatePresence>
    </Popover.Root>
  );
}
