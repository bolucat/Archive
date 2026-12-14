import {
  createGetUrl,
  loader,
  PathUtils,
  type PageData,
  type MetaData,
  type StaticSource,
  type VirtualFile,
} from "fumadocs-core/source";
import type * as PageTree from "fumadocs-core/page-tree";
import { i18n } from "./i18n";
import { docsRoute } from "./shared";
import navigation from "./navigation.json";
import meta from "@/.source/locales/meta.json";

const getUrl = createGetUrl(docsRoute, i18n);
const languagesWithArticles = new Set(meta.articles);
export const languagesWithHome = new Set(meta.hasHome);
const availability = new Map<
  string,
  { has?: Set<string>; missing?: Set<string> }
>(
  Object.entries(
    meta.availability as Record<string, { has?: string[]; missing?: string[] }>,
  ).map(([lang, entry]) => [
    lang,
    {
      has: entry.has ? new Set(entry.has) : undefined,
      missing: entry.missing ? new Set(entry.missing) : undefined,
    },
  ]),
);

export function hasLocale(locale: string) {
  return i18n.languages.includes(locale);
}

export function hasTranslation(slugs: string[], locale: string) {
  if (!slugs.length || locale === i18n.defaultLanguage) return true;
  const entry = availability.get(locale);
  if (!entry) return false;
  const key = slugs.join("/");
  if (entry.has) return entry.has.has(key);
  if (entry.missing) return !entry.missing.has(key);
  return false;
}

export function pageUrl(slugs: string[], locale = i18n.defaultLanguage) {
  return getUrl(
    slugs,
    hasTranslation(slugs, locale) ? locale : i18n.defaultLanguage,
  );
}

export function hasArticles(locale: string) {
  return languagesWithArticles.has(locale);
}

type NavEntry = {
  title?: string;
  root?: boolean;
  pages: string[];
};

export function createLocaleLoader<Data extends PageData>(
  lang: string,
  files: VirtualFile<{ pageData: Data; metaData: MetaData }>[],
  labels: Record<string, string>,
) {
  const navMeta: VirtualFile<{ pageData: Data; metaData: MetaData }>[] =
    Object.entries(navigation as Record<string, NavEntry>).map(
      ([folder, item]) => ({
        type: "meta" as const,
        path: PathUtils.joinPath(folder, `meta.${lang}.json`),
        data: {
          pages: item.pages,
          root: item.root,
          title: item.title ? (labels[item.title] ?? item.title) : "sing-box",
        },
      }),
    );
  const sourceInput: StaticSource<{
    pageData: Data;
    metaData: MetaData;
  }> = {
    files: [...files, ...navMeta],
  };
  return loader({
    baseUrl: docsRoute,
    url: pageUrl,
    i18n: {
      defaultLanguage: i18n.defaultLanguage,
      languages:
        lang === i18n.defaultLanguage
          ? [i18n.defaultLanguage]
          : [i18n.defaultLanguage, lang],
    },
    source: sourceInput,
    pageTree: {
      transformers: [
        {
          root(node) {
            const homeChildren: PageTree.Node[] = [];
            const sections: PageTree.Node[] = [];
            for (const child of node.children) {
              if (child.type === "folder" && child.root) {
                sections.push(child);
              } else {
                homeChildren.push(child);
              }
            }
            if (homeChildren.length > 0) {
              const homeFolder: PageTree.Folder = {
                type: "folder",
                $id: `${this.locale ?? lang}:home`,
                name: labels.Home ?? "Home",
                root: true,
                children: homeChildren,
              };
              node.children = [homeFolder, ...sections];
            }
            return node;
          },
        },
      ],
    },
  });
}
