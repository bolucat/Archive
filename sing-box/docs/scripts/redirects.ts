import { existsSync } from "node:fs";
import { mkdir, readFile, writeFile } from "node:fs/promises";
import { join } from "node:path";
import { browserLanguage } from "../lib/browser-language";
import { direction, i18n } from "../lib/i18n";
import { appName, docsRoute, site } from "../lib/shared";
import locales from "../lib/locales.json";
import anchors from "./legacy-anchors.json";
import { translations } from "./translations";

const redirects = new Map<string, string>();
const sitemap = await readFile("out/sitemap.xml", "utf8");
const pages = new Set(
  Array.from(
    sitemap.matchAll(/<loc>([^<]+)<\/loc>/g),
    ([, url]) => new URL(url).pathname,
  ),
);

function resolve(lang: string, slug: string) {
  const url = lang + docsRoute + "/" + slug;
  return pages.has("/" + url) ? url : "en" + docsRoute + "/" + slug;
}

const prefix = "/en" + docsRoute + "/";
for (const page of pages) {
  if (!page.startsWith(prefix)) continue;
  const slug = page.slice(prefix.length);
  if (slug) redirects.set(slug, resolve("en", slug));
  redirects.set("zh/" + slug, resolve("zh-Hans", slug));
}

for (const [alias, client] of Object.entries({
  sfa: "android",
  sfi: "apple",
  sfm: "apple",
  sft: "apple",
  sfl: "desktop",
})) {
  const slug = `clients/${client}/`;
  redirects.set(`installation/clients/${alias}/`, resolve("en", slug));
  redirects.set(`zh/installation/clients/${alias}/`, resolve("zh-Hans", slug));
}

for (const lang of locales) {
  for (const slug of ["changelog/", "configuration/"]) {
    const path = lang + docsRoute + "/" + slug;
    const to = resolve(lang, slug);
    if (to !== path) redirects.set(path, to);
  }
}

for (const [from, to] of redirects) {
  const target = "/" + to;
  const aliases = anchors[("/" + from) as keyof typeof anchors];
  for (const alias of Object.values(aliases ?? {})) {
    if (alias.startsWith("/") && !pages.has(alias)) {
      throw new Error(`Missing redirect destination ${alias}`);
    }
  }
  const rewrite = aliases
    ? `const aliases = ${JSON.stringify(aliases)};
try {
  const key = decodeURIComponent(hash.slice(1));
  if (Object.hasOwn(aliases, key)) {
    const alias = aliases[key];
    if (alias.startsWith("/")) {
      target = alias;
      hash = "";
    } else {
      hash = "#" + alias;
    }
  }
} catch {}`
    : "";
  if (!pages.has(target) || !existsSync(join("out", to, "index.html"))) {
    throw new Error(`Missing redirect destination ${target}`);
  }
  await mkdir(join("out", from), { recursive: true });
  await writeFile(
    join("out", from, "index.html"),
    `<!doctype html>
<meta charset="utf-8">
<title>sing-box</title>
<link rel="canonical" href="${site}${target}">
<script>
let target = ${JSON.stringify(target)};
let hash = location.hash;
${rewrite}
location.replace(target + location.search + hash);
</script>
<noscript><meta http-equiv="refresh" content="0;url=${target}"></noscript>
<a href="${target}">sing-box</a>
`,
  );
}

const title = "Page Not Found";
const description =
  "The page you are looking for might have been removed, had its name changed, or is temporarily unavailable.";
const home = "Back to Home";
const messages = Object.fromEntries(
  locales.map((lang) => {
    const ui = translations.get(lang);
    return [
      lang,
      {
        dir: direction(lang),
        title: ui[`${title}(404 not found page)`] ?? title,
        description: ui[`${description}(404 not found page)`] ?? description,
        home: ui[`${home}(404 not found page)`] ?? home,
      },
    ];
  }),
);
const notFound = `<!doctype html>
<html lang="${i18n.defaultLanguage}">
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<meta name="robots" content="noindex">
<title>${title} · ${appName}</title>
<style>
html { color-scheme: light dark; font: 1rem/1.5 system-ui, sans-serif; }
body { display: grid; place-items: center; min-height: 100vh; margin: 0; }
main { max-width: 30rem; text-align: center; padding: 1.5rem; }
</style>
<main>
  <h1>404</h1>
  <h2>${title}</h2>
  <p>${description}</p>
  <a href="/${i18n.defaultLanguage}${docsRoute}/">${home}</a>
</main>
<script>
${browserLanguage}
const prefix = location.pathname.split("/")[1];
const lang = supported.includes(prefix) ? prefix : prefix === "zh" ? "zh-Hans" : preferred;
const message = ${JSON.stringify(messages).replaceAll("<", "\\u003c")}[lang];
document.documentElement.lang = lang;
document.documentElement.dir = message.dir;
document.title = message.title + " · ${appName}";
document.querySelector("h2").textContent = message.title;
document.querySelector("p").textContent = message.description;
const link = document.querySelector("a");
link.textContent = message.home;
link.href = "/" + lang + "${docsRoute}/";
</script>
</html>
`;
await writeFile("out/404.html", notFound);
await writeFile("out/404/index.html", notFound);
