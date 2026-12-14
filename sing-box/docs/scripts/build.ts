import {
  cpSync,
  statSync,
  existsSync,
  mkdirSync,
  readFileSync,
  renameSync,
  rmSync,
  writeFileSync,
} from "node:fs";
import { Worker } from "node:worker_threads";
import { i18n } from "../lib/i18n";

type Pages = Record<string, string>;
interface Cache {
  key: string;
  buildId: string;
  pages: Pages;
}

async function preparePages() {
  const pages: Pages = {};
  mkdirSync(".source/pages", { recursive: true });
  const count = Math.min(3, i18n.languages.length);
  await Promise.all(
    Array.from(
      { length: count },
      (_, i) =>
        new Promise<void>((resolve, reject) => {
          const languages = i18n.languages.filter((_, n) => n % count === i);
          const worker = new Worker(new URL("./pages.tsx", import.meta.url), {
            workerData: { out: ".source/static", languages },
          });
          let remaining = languages.length;
          worker.on("message", (batch: Pages) => {
            Object.assign(pages, batch);
            remaining--;
          });
          worker.on("error", reject);
          worker.on("exit", (code) => {
            if (code || remaining)
              reject(new Error("Failed to prepare documentation"));
            else resolve();
          });
        }),
    ),
  );
  return pages;
}

// Reuse a compiled Next app only while its code, navigation and dependencies
// are identical. Rendered articles are data and are hashed separately.
function fingerprint() {
  const hash = new Bun.CryptoHasher("sha256");
  hash.update(Bun.version);
  for (const pattern of [
    "app/**",
    "components/**",
    "lib/**",
    "scripts/**",
    ".source/locales/**",
    "public/**",
    "*.mjs",
    "package.json",
    "bun.lock",
    "tsconfig.json",
  ]) {
    const files = new Bun.Glob(pattern).scanSync({
      dot: true,
      onlyFiles: true,
    });
    for (const file of [...files].sort())
      hash.update(file).update(readFileSync(file));
  }
  return hash.digest("hex");
}

const manifest = ".source/export.json";
const buildId = ".next/BUILD_ID";
const pages = await preparePages();
const cached: Cache | undefined = existsSync(manifest)
  ? JSON.parse(readFileSync(manifest, "utf8"))
  : undefined;
const key = fingerprint();
const urls = Object.keys(pages).sort();
const incremental =
  cached?.key === key &&
  existsSync(buildId) &&
  readFileSync(buildId, "utf8") === cached.buildId &&
  existsSync("out/_next") &&
  existsSync("out/sitemap.xml") &&
  existsSync(".next/server/app") &&
  Object.keys(cached.pages).every((url) => url in pages);
const changed = urls.filter(
  (url) =>
    !incremental ||
    cached.pages[url] !== pages[url] ||
    !existsSync("out" + url + "/index.html") ||
    !existsSync("out" + url + "/index.txt"),
);
console.log("Rendering", changed.length, "of", urls.length, "pages");
if (!changed.length) process.exit(0);

const paths = changed.map((url) => {
  const [, lang, , ...slug] = url.split("/");
  return { lang, slug };
});
writeFileSync(".source/paths.json", JSON.stringify(paths));
const command = ["node", "node_modules/next/dist/bin/next", "build"];
if (incremental) {
  // Next loads the previous route manifest before generateStaticParams
  // runs. Let it recreate the manifest for just this export.
  rmSync(".next/prerender-manifest.json", { force: true });
  command.push("--experimental-build-mode", "generate");
}
const proc = Bun.spawn(command, {
  stdout: "inherit",
  stderr: "inherit",
  env: { ...process.env, DOCS_STAGING: "1" },
});
if ((await proc.exited) !== 0) throw new Error("Documentation build failed");

// Next exports to build/ so that a partial export never clears the site.
rmSync(manifest, { force: true });
if (incremental) {
  cpSync("build", "out", {
    recursive: true,
    filter: (from, to) =>
      !existsSync(to) ||
      statSync(from).isDirectory() ||
      !readFileSync(from).equals(readFileSync(to)),
  });
  rmSync("build", { recursive: true });
} else {
  rmSync("out", { recursive: true, force: true });
  renameSync("build", "out");
}
writeFileSync("out/.nojekyll", "");
await import("./redirects");

writeFileSync(
  manifest,
  JSON.stringify({ key, buildId: readFileSync(buildId, "utf8"), pages }),
);
