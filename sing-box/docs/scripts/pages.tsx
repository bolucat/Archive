import { workerData, parentPort } from "node:worker_threads";
import { readFileSync, mkdirSync, writeFileSync } from "node:fs";
import { renderToStaticMarkup } from "react-dom/server";
import { llms } from "fumadocs-core/source";
import Mermaid from "../components/mermaid";
import { i18n } from "../lib/i18n";
import labels from "../lib/labels.json";
import {
  createLocaleLoader,
  hasTranslation,
  languagesWithHome,
} from "../lib/navigation";
import type { ArticleData } from "../lib/articles";
import { renderMarkdown, resolveLinks } from "./markdown";
import { translations } from "./translations";
import pages from "../.source/locales/pages.json";

function readPage(file: string) {
  const source = readFileSync(file, "utf8");
  const front = /^---\r?\n([\s\S]*?)\r?\n---\r?\n/.exec(source);
  if (!front) throw new Error("Missing front matter: " + file);
  const data = Bun.YAML.parse(front[1]) as {
    title: string;
    description?: string;
    full?: boolean;
  };
  return { ...data, markdown: source.slice(front[0].length) };
}

function diagram(chart: string) {
  return renderToStaticMarkup(<Mermaid chart={chart} />);
}

async function renderLocale(out: string, lang: string) {
  const strings = { ...labels.en, ...labels[lang as keyof typeof labels] };
  const files = pages.map(({ path, slugs, title }) => {
    const base = { type: "page" as const, path, locale: lang };
    if (!hasTranslation(slugs, lang))
      return {
        ...base,
        data: {
          title: strings[title as keyof typeof strings] ?? title,
          markdown: "",
        },
      };
    const english =
      lang === i18n.defaultLanguage ||
      (!slugs.length && !languagesWithHome.has(lang));
    const file = english
      ? "content/docs/" + path
      : "content/translations/" + path.replace(/\.(mdx?)$/, "." + lang + ".$1");
    return { ...base, data: readPage(file) };
  });
  const source = createLocaleLoader(lang, files, strings);
  const entries = files.map(({ path, data }) => ({ path, title: data.title }));
  // Only the navigation metadata belongs in the client module graph.
  writeFileSync(
    ".source/locales/" + lang + ".ts",
    `export const docs = null;
export const labels = ${JSON.stringify(strings)};
export const ui = ${JSON.stringify(translations.get(lang))};
export const fallbackPages = ${JSON.stringify(entries)};
`,
  );
  mkdirSync(out + "/" + lang, { recursive: true });
  const hashes: Record<string, string> = {};
  const articlesBySlug: Record<string, ArticleData> = {};
  const indexes = [];
  const aliases = new Map<string, string>();
  const articles = source
    .getPages(lang)
    .filter((page) => hasTranslation(page.slugs, lang))
    .map((page) => ({
      page,
      ...renderMarkdown(page.data.markdown, page.url, aliases, diagram),
    }));
  for (const { page, html, structuredData } of articles) {
    const { url, data, slugs } = page;
    const home = slugs.length === 0;
    const description = home
      ? strings["The universal proxy platform."]
      : data.description;
    const htmlWithLinks = resolveLinks(html, lang, aliases);
    const key = slugs.join("/");
    const article = {
      title: data.title,
      full: data.full,
      description,
      html: htmlWithLinks,
    };
    hashes[url] = Bun.hash(
      JSON.stringify(article),
      Bun.hash(data.markdown),
    ).toString(36);
    articlesBySlug[key] = article;
    indexes.push({
      id: url,
      url,
      title: data.title,
      description: data.description,
      structuredData,
    });
  }
  writeFileSync(
    ".source/pages/" + lang + ".json",
    JSON.stringify(articlesBySlug),
  );
  writeFileSync(out + "/" + lang + "/search.json", JSON.stringify(indexes));
  if (lang === i18n.defaultLanguage) {
    const docs = llms(source, {
      renderPage: (page) =>
        "# " +
        page.data.title +
        " (" +
        page.url +
        ")\n\n" +
        page.data.markdown.trim(),
    });
    writeFileSync(out + "/llms.txt", docs.index(lang));
    writeFileSync(out + "/llms-full.txt", await docs.full(lang));
  }
  return hashes;
}

const { out, languages } = workerData;
for (const lang of languages) {
  const pages = await renderLocale(out, lang);
  parentPort!.postMessage(pages);
}
