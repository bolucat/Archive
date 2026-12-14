import { defineI18n } from "fumadocs-core/i18n";
import languages from "./locales.json";

export const i18n = defineI18n({ defaultLanguage: "en", languages });

export function direction(lang: string) {
  return ["ar", "fa", "he", "ur"].includes(lang) ? "rtl" : "ltr";
}
