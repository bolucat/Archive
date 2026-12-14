import { readFileSync } from "node:fs";
import { i18n } from "./i18n";

export interface ArticleData {
  title: string;
  description?: string;
  full?: boolean;
  html: string;
}
const articles = new Map<string, Record<string, ArticleData>>();
export function getArticle(lang: string, slugs: string[]) {
  if (process.env.NODE_ENV !== "production" || !i18n.languages.includes(lang))
    return;
  let locale = articles.get(lang);
  if (!locale) {
    locale = JSON.parse(
      readFileSync(
        /* turbopackIgnore: true */ ".source/pages/" + lang + ".json",
        "utf8",
      ),
    ) as Record<string, ArticleData>;
    articles.set(lang, locale);
  }
  return locale[slugs.join("/")];
}
