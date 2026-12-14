import {
  copyFile,
  cp,
  mkdir,
  readdir,
  readFile,
  rm,
  writeFile,
} from "node:fs/promises";
import { join } from "node:path";
import { getSlugs } from "fumadocs-core/source";
import { i18n } from "../lib/i18n";
import labelsData from "../lib/labels.json";
import { translations } from "./translations";

await mkdir("content/docs", { recursive: true });
await copyFile("changelog.md", "content/docs/changelog.md");
await mkdir("public/assets", { recursive: true });
await copyFile("schema.json", "public/schema.json");
await copyFile("CNAME", "public/CNAME");
await copyFile("assets/icon.svg", "public/assets/icon.svg");
await copyFile("assets/icon.svg", "public/icon.svg");
await cp("installation/tools", "public/installation/tools", {
  recursive: true,
});

async function listMarkdown(dir: string): Promise<string[]> {
  let entries: string[];
  try {
    entries = await readdir(dir, { recursive: true });
  } catch {
    return [];
  }
  return entries
    .map((entry) => entry.replaceAll("\\", "/"))
    .filter((entry) => /\.(?:mdx|md)$/.test(entry))
    .sort();
}

function parseFrontmatterTitle(content: string, fallback: string): string {
  const match = /^---\r?\n([\s\S]*?)\r?\n---/.exec(content);
  if (!match) return fallback;
  const titleLine = /^title:\s*(.+?)\s*$/m.exec(match[1]);
  if (!titleLine) return fallback;
  const raw = titleLine[1];
  if (raw.startsWith('"') && raw.endsWith('"')) {
    try {
      return JSON.parse(raw);
    } catch {
      return raw.slice(1, -1);
    }
  }
  if (raw.startsWith("'") && raw.endsWith("'")) {
    return raw.slice(1, -1).replaceAll("''", "'");
  }
  return raw;
}

async function writeIfChanged(path: string, content: string) {
  try {
    if ((await readFile(path, "utf8")) === content) return;
  } catch {}
  await writeFile(path, content);
}

const enFiles = await listMarkdown("content/docs");
const enPages = await Promise.all(
  enFiles.map(async (file) => {
    const slugs = getSlugs(file);
    const title = parseFrontmatterTitle(
      await readFile(join("content/docs", file), "utf8"),
      slugs.at(-1) ?? "Home",
    );
    return { path: file, slugs, key: slugs.join("/"), title };
  }),
);
const enPageKeys = new Set(enPages.map((page) => page.key));

const translatedFiles = await listMarkdown("content/translations");
const localeSet = new Set(i18n.languages);
const translatedByLang = new Map<string, Set<string>>();
const translatedFileCount = new Map<string, number>();
const languagesWithArticles = new Set<string>([i18n.defaultLanguage]);
const languagesWithHome = new Set<string>([i18n.defaultLanguage]);

for (const file of translatedFiles) {
  const match = /^(.*)\.([^.]+)\.mdx?$/.exec(file);
  if (!match || !localeSet.has(match[2])) {
    throw new Error(`Invalid locale in ${file}`);
  }
  const [, base, lang] = match;
  const key = getSlugs(base + ".mdx").join("/");
  let set = translatedByLang.get(lang);
  if (!set) {
    set = new Set();
    translatedByLang.set(lang, set);
  }
  set.add(key);
  translatedFileCount.set(lang, (translatedFileCount.get(lang) ?? 0) + 1);
  if (base === "index") languagesWithHome.add(lang);
  else languagesWithArticles.add(lang);
}

const defaultUi = translations.get(i18n.defaultLanguage) ?? {};
const localesDir = ".source/locales";
await mkdir(localesDir, { recursive: true });

const availability: Record<string, { has?: string[]; missing?: string[] }> = {};
const allLabels = labelsData as Record<string, Partial<typeof labelsData.en>>;
const expectedFiles = new Set([
  "meta.json",
  "en-slugs.json",
  "pages.json",
  "index.ts",
]);

for (const lang of i18n.languages) {
  const ui = translations.get(lang) ?? defaultUi;
  const mergedLabels = { ...labelsData.en, ...allLabels[lang] };
  const fileName = `${lang}.ts`;
  expectedFiles.add(fileName);

  if (lang === i18n.defaultLanguage) {
    if (process.argv.includes("--export")) continue;
    const code = `import { defineCollections } from "fumadocs-mdx/macro";
import { pageSchema } from "fumadocs-core/source/schema";

export const docs = defineCollections({
  type: "doc",
  dir: "content/docs",
  async: true,
  schema: pageSchema,
  postprocess: {
    includeProcessedMarkdown: true,
  },
});

export const ui = ${JSON.stringify(ui)} as Record<string, string>;
export const labels = ${JSON.stringify(mergedLabels)} as Record<string, string>;
export const fallbackPages: readonly { path: string; title: string }[] = [];
`;
    await writeIfChanged(join(localesDir, fileName), code);
    continue;
  }

  const present = translatedByLang.get(lang) ?? new Set<string>();
  const nonHomePresent = [...present].filter((key) => key !== "").sort();
  const missing = enPages
    .filter((page) => page.key !== "" && !present.has(page.key))
    .map((page) => page.key)
    .sort();
  const missingPages = enPages
    .filter((page) => page.key !== "" && !present.has(page.key))
    .map(({ path, title }) => ({ path, title }));

  if (nonHomePresent.length <= missing.length) {
    availability[lang] = { has: nonHomePresent };
  } else {
    availability[lang] = { missing };
  }

  if (process.argv.includes("--export")) continue;
  const hasFiles = (translatedFileCount.get(lang) ?? 0) > 0;
  const code = hasFiles
    ? `import { defineCollections } from "fumadocs-mdx/macro";
import { pageSchema } from "fumadocs-core/source/schema";

export const docs = defineCollections({
  type: "doc",
  dir: "content/translations",
  files: [${JSON.stringify(`**/*.${lang}.mdx`)}, ${JSON.stringify(`**/*.${lang}.md`)}],
  async: true,
  schema: pageSchema,
});

export const ui = ${JSON.stringify(ui)} as Record<string, string>;
export const labels = ${JSON.stringify(mergedLabels)} as Record<string, string>;
export const fallbackPages: readonly { path: string; title: string }[] = ${JSON.stringify(missingPages)};
`
    : `export const docs = null;
export const ui = ${JSON.stringify(ui)} as Record<string, string>;
export const labels = ${JSON.stringify(mergedLabels)} as Record<string, string>;
export const fallbackPages: readonly { path: string; title: string }[] = ${JSON.stringify(missingPages)};
`;
  await writeIfChanged(join(localesDir, fileName), code);
}

const meta = {
  locales: i18n.languages.map((code) => ({
    locale: code,
    name: translations.get(code)?.displayName ?? "English",
  })),
  articles: i18n.languages.filter((lang) => languagesWithArticles.has(lang)),
  hasHome: i18n.languages.filter((lang) => languagesWithHome.has(lang)),
  availability,
};
await writeIfChanged(join(localesDir, "meta.json"), JSON.stringify(meta));

await writeIfChanged(join(localesDir, "pages.json"), JSON.stringify(enPages));

const allSlugs = enPages.map((page) => page.slugs);
for (const [, keys] of translatedByLang) {
  for (const key of keys) {
    if (!enPageKeys.has(key)) {
      allSlugs.push(key ? key.split("/") : []);
      enPageKeys.add(key);
    }
  }
}
await writeIfChanged(
  join(localesDir, "en-slugs.json"),
  JSON.stringify(allSlugs),
);

const indexCode = `export type LocaleModule = {
  docs: {
    toFumadocsSource: () => { files: unknown[] };
  } | null;
  ui: Record<string, string>;
  labels: Record<string, string>;
  fallbackPages: readonly { path: string; title: string }[];
};

export const localeModules: Record<string, () => Promise<LocaleModule>> = {
${i18n.languages
  .map(
    (lang) =>
      `  ${JSON.stringify(lang)}: () => import(${JSON.stringify(`./${lang}`)}),`,
  )
  .join("\n")}
};
`;
await writeIfChanged(join(localesDir, "index.ts"), indexCode);

for (const entry of await readdir(localesDir)) {
  if (!expectedFiles.has(entry)) {
    await rm(join(localesDir, entry), { force: true, recursive: true });
  }
}
