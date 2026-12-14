"use client";

import { slug as headingId } from "github-slugger";
import { notFound } from "next/navigation";
import { use, useMemo } from "react";
import { decodeHTML } from "entities";
import { StaticBody } from "./static-body";
import type { ArticleData } from "@/lib/articles";
import {
  DocsBody,
  DocsDescription,
  DocsPage,
  DocsTitle,
} from "fumadocs-ui/layouts/notebook/page";
import Link from "fumadocs-core/link";
import { Home } from "@/components/home";
import { getMDXComponents } from "@/components/mdx";
import { site } from "@/lib/shared";
import {
  hasLocale,
  hasTranslation,
  pageUrl,
  readLocaleSource,
} from "@/lib/source";

export function Article({
  lang,
  slug,
  article,
}: {
  lang: string;
  slug: string[];
  article?: ArticleData;
}) {
  if (!hasLocale(lang)) notFound();
  const { source, label } = readLocaleSource(lang);
  const page = source.getPage(slug, lang);
  if (!page || !hasTranslation(page.slugs, lang)) notFound();

  const mdx = article ? null : use(page.data.load());
  const toc = useMemo(
    () =>
      mdx?.toc ??
      Array.from(
        article!.html.matchAll(/<h(\d) id="([^"]+)">([\s\S]*?)<\/h\1>/g),
        ([, depth, id, text]) => ({
          depth: Number(depth),
          url: "#" + decodeHTML(id),
          title: decodeHTML(text.replace(/<[^>]*>/g, "")),
        }),
      ),
    [mdx, article],
  );
  const data = article ?? page.data;
  const home = page.slugs.length === 0;
  const titleId = headingId(data.title);
  const content = mdx ? (
    <mdx.body
      components={getMDXComponents(label, {
        ...(home && {
          h2: () => (
            <h2 id={toc[0]?.url.slice(1) || "license"}>{label("License")}</h2>
          ),
        }),
        a: ({ href, ...props }) => {
          let url = href && source.resolveHref(href, page);
          if (url?.startsWith(site + "/")) url = url.slice(site.length);
          if (
            url &&
            /^\/(?:zh\/)?(?:$|(?:configuration|installation|manual|clients|migration|deprecated|changelog|support|sponsors)(?:[/?#]|$))/.test(
              url,
            ) &&
            !url.startsWith("/installation/tools/")
          ) {
            const { pathname, search, hash } = new URL(url, site);
            const slugs = pathname
              .replace(/^\/zh\//, "/")
              .split("/")
              .filter(Boolean);
            url = pageUrl(slugs, lang) + "/" + search + hash;
          }
          return <Link href={url} {...props} />;
        },
      })}
    />
  ) : (
    <StaticBody html={article!.html} label={label} />
  );

  return (
    <DocsPage
      toc={toc}
      full={home || data.full}
      breadcrumb={{ enabled: !home }}
      footer={{ enabled: !home }}
    >
      {home ? (
        <Home lang={lang} label={label} />
      ) : (
        <>
          <DocsTitle
            id={
              toc.some((item) => item.url === "#" + titleId)
                ? undefined
                : titleId
            }
          >
            {data.title}
          </DocsTitle>
          <DocsDescription>{data.description}</DocsDescription>
        </>
      )}
      <DocsBody>{content}</DocsBody>
    </DocsPage>
  );
}
