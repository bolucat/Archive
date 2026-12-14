import type { MetadataRoute } from "next";
import { i18n } from "@/lib/i18n";
import { hasTranslation, pageUrl } from "@/lib/source";
import { site } from "@/lib/shared";
import enSlugs from "@/.source/locales/en-slugs.json";

export const dynamic = "force-static";

export default function sitemap(): MetadataRoute.Sitemap {
  return i18n.languages.flatMap((language) =>
    (enSlugs as string[][])
      .filter((slug) => hasTranslation(slug, language))
      .map((slug) => ({ url: site + pageUrl(slug, language) + "/" })),
  );
}
