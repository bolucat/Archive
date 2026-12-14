import { readFile } from "node:fs/promises";
import type { AdvancedIndex } from "fumadocs-core/search/server";
import { i18n } from "@/lib/i18n";
import {
  hasArticles,
  hasLocale,
  hasTranslation,
  loadLocaleSource,
} from "@/lib/source";

export const dynamic = "force-static";

export function generateStaticParams() {
  return i18n.languages.filter(hasArticles).map((lang) => ({ lang }));
}

export async function GET(
  _: Request,
  context: RouteContext<"/[lang]/search.json">,
) {
  const { lang } = await context.params;
  if (!hasLocale(lang)) return new Response("Not Found", { status: 404 });
  if (process.env.NODE_ENV === "production")
    return new Response(
      await readFile(
        /* turbopackIgnore: true */ ".source/static/" + lang + "/search.json",
        "utf8",
      ),
      { headers: { "Content-Type": "application/json" } },
    );
  const { source } = await loadLocaleSource(lang);
  const indexes: AdvancedIndex[] = await Promise.all(
    source
      .getPages(lang)
      .filter((page) => hasTranslation(page.slugs, lang))
      .map(async ({ url, data }) => ({
        id: url,
        url,
        title: data.title,
        description: data.description,
        structuredData: await data.structuredData(),
      })),
  );
  return Response.json(indexes);
}
