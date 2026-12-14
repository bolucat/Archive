import type * as PageTree from "fumadocs-core/page-tree";
import type { LayoutTab } from "fumadocs-ui/layouts/shared";

import { use } from "react";
import type { MetaData, VirtualFile } from "fumadocs-core/source";
import {
  createLocaleLoader,
  languagesWithHome,
  hasTranslation,
} from "./navigation";
export { hasLocale, hasArticles, hasTranslation, pageUrl } from "./navigation";
import type { I18nProviderProps } from "fumadocs-ui/contexts/i18n";
import type { MDXContent } from "mdx/types";
import type { TOCItemType } from "fumadocs-core/toc";
import type { StructuredData } from "fumadocs-core/mdx-plugins";
import { i18n } from "./i18n";
import type { Label } from "./labels";
import meta from "@/.source/locales/meta.json";
import { localeModules } from "@/.source/locales";

export interface DocPageData {
  title: string;
  description?: string;
  full?: boolean;
  load: () => Promise<{
    body: MDXContent;
    toc: TOCItemType[];
  }>;
  structuredData: () => Promise<StructuredData>;
  getText: (type: "raw" | "processed") => Promise<string>;
}

type LocaleVirtualFile = VirtualFile<{
  pageData: DocPageData;
  metaData: MetaData;
}>;

export interface LocaleBundle {
  source: ReturnType<typeof createLocaleLoader<DocPageData>>;
  label: (key: Label) => string;
  i18n: (slug: string[]) => I18nProviderProps;
}

type TrackedPromise<T> = Promise<T> & {
  status: "pending" | "fulfilled" | "rejected";
  value?: T;
  reason?: unknown;
};

function track<T>(promise: Promise<T>): TrackedPromise<T> {
  const tracked = promise as TrackedPromise<T>;
  tracked.status = "pending";
  promise.then(
    (value) => {
      tracked.status = "fulfilled";
      tracked.value = value;
    },
    (reason) => {
      tracked.status = "rejected";
      tracked.reason = reason;
    },
  );
  return tracked;
}

const bundleCache = new Map<string, TrackedPromise<LocaleBundle>>();

async function buildLocaleBundle(lang: string): Promise<LocaleBundle> {
  const loadMod = localeModules[lang];
  if (!loadMod) throw new Error(`Unknown locale: ${lang}`);
  const mod = await loadMod();
  const files: LocaleVirtualFile[] = [];

  for (const item of mod.fallbackPages) {
    files.push({
      type: "page" as const,
      path: item.path,
      data: {
        title:
          process.env.NODE_ENV === "production"
            ? item.title
            : (mod.labels[item.title] ?? item.title),
        load: () => {
          throw new Error(`Fallback page cannot be loaded: ${item.path}`);
        },
        structuredData: () => {
          throw new Error(`Fallback page has no structuredData: ${item.path}`);
        },
        getText: () => {
          throw new Error(`Fallback page has no text: ${item.path}`);
        },
      },
    });
  }

  if (mod.docs) {
    files.push(...(mod.docs.toFumadocsSource().files as LocaleVirtualFile[]));
  }

  if (
    process.env.NODE_ENV === "development" &&
    lang !== i18n.defaultLanguage &&
    !languagesWithHome.has(lang)
  ) {
    const enMod = await localeModules[i18n.defaultLanguage]();
    const enFiles = (enMod.docs?.toFumadocsSource().files ??
      []) as LocaleVirtualFile[];
    const home = enFiles.find((file) => file.path === "index.mdx");
    if (!home || home.type !== "page") {
      throw new Error("Missing documentation home page");
    }
    files.push({
      ...home,
      path: `index.${lang}.mdx`,
      data: { ...home.data, title: mod.labels.Home ?? "Home" },
    });
  }

  const source = createLocaleLoader(lang, files, mod.labels);
  return {
    source,
    label: (key: Label) => mod.labels[key] ?? key,
    i18n: (slug: string[]): I18nProviderProps => ({
      locale: lang,
      defaultLanguage: i18n.defaultLanguage,
      translations: mod.ui,
      locales: meta.locales.filter(({ locale }) =>
        hasTranslation(slug, locale),
      ),
    }),
  };
}

export function loadLocaleSource(lang: string): TrackedPromise<LocaleBundle> {
  let promise = bundleCache.get(lang);
  if (!promise) {
    promise = track(
      buildLocaleBundle(lang).catch((error) => {
        if (bundleCache.get(lang) === promise) bundleCache.delete(lang);
        throw error;
      }),
    );
    bundleCache.set(lang, promise);
  }
  return promise;
}

export function readLocaleSource(lang: string): LocaleBundle {
  const promise = loadLocaleSource(lang);
  return promise.status === "fulfilled"
    ? promise.value!
    : use(promise as Promise<LocaleBundle>);
}

function firstPageUrl(nodes: PageTree.Node[]): string | undefined {
  for (const node of nodes) {
    if (node.type === "page") return node.url;
    if (node.type === "folder") {
      if (node.index) return node.index.url;
      const nested = firstPageUrl(node.children);
      if (nested) return nested;
    }
  }
}

export function getSectionTabs(tree: PageTree.Root): LayoutTab[] {
  const tabs: LayoutTab[] = [];
  for (const node of tree.children) {
    if (node.type !== "folder" || !node.root) continue;
    const url = node.index?.url ?? firstPageUrl(node.children);
    if (!url) continue;
    tabs.push({
      title: node.name,
      icon: node.icon,
      description: node.description,
      url,
      $folder: node,
    });
  }
  return tabs;
}
