import { readFileSync } from "node:fs";
import { getArticle } from "@/lib/articles";
import type { Metadata } from "next";
import { notFound } from "next/navigation";
import { i18n } from "@/lib/i18n";
import { hasLocale, hasTranslation, loadLocaleSource } from "@/lib/source";
import { Article } from "@/components/article";
import enSlugs from "@/.source/locales/en-slugs.json";

type Props = PageProps<"/[lang]/docs/[[...slug]]">;

export default async function Page({ params }: Props) {
  const { lang, slug = [] } = await params;
  return <Article lang={lang} slug={slug} article={getArticle(lang, slug)} />;
}

export function generateStaticParams() {
  if (process.env.DOCS_STAGING) {
    return JSON.parse(
      readFileSync(/* turbopackIgnore: true */ ".source/paths.json", "utf8"),
    ) as { lang: string; slug: string[] }[];
  }
  return i18n.languages.flatMap((lang) =>
    (enSlugs as string[][])
      .filter((slug) => hasTranslation(slug, lang))
      .map((slug) => ({ lang, slug })),
  );
}

export async function generateMetadata({ params }: Props): Promise<Metadata> {
  const { slug = [], lang } = await params;
  if (!hasLocale(lang)) notFound();
  const { source, label } = await loadLocaleSource(lang);
  const page = source.getPage(slug, lang);
  if (!page || !hasTranslation(page.slugs, lang)) notFound();
  const data = getArticle(lang, slug) ?? page.data;
  return {
    title: data.title,
    description: page.slugs.length
      ? data.description
      : label("The universal proxy platform."),
    alternates: {
      canonical: page.url + "/",
    },
  };
}
