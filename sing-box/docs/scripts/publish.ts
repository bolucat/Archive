import { $ } from "bun";
import { existsSync } from "node:fs";
import { resolve } from "node:path";

const branch = "refs/heads/docs";
const root = resolve("out");
for (const name of [
  "index.html",
  "sitemap.xml",
  "404.html",
  ".nojekyll",
  "CNAME",
]) {
  if (!existsSync(resolve(root, name)))
    throw new Error("Incomplete documentation export: " + name);
}

// Reuse a separate Git index for the export. Git notices deletions itself,
// without spawning git rm with tens of thousands of command line arguments.
const gitDir = (await $`git rev-parse --absolute-git-dir`.text()).trim();
const env = {
  ...process.env,
  GIT_DIR: gitDir,
  GIT_WORK_TREE: root,
  GIT_INDEX_FILE: resolve(".source/deploy.index"),
};
const remote = (await $`git ls-remote origin ${branch}`.text()).split(/\s/)[0];
await $`git -c core.compression=1 add -A -f -- .`.env(env).cwd(root);
const tree = (await $`git write-tree`.env(env).cwd(root).text()).trim();
if (remote) {
  const previous = await $`git rev-parse --verify --quiet ${remote}^{tree}`
    .quiet()
    .nothrow();
  if (previous.exitCode === 0 && previous.text().trim() === tree) {
    console.log("Documentation is up to date.");
    process.exit(0);
  }
}
// Preserve the single-commit docs branch and avoid overwriting a concurrent release.
const commit = (
  await $`git commit-tree -S -m "Update documentation" ${tree}`.text()
).trim();
await $`git -c pack.window=0 push --force-with-lease=${branch}:${remote} origin ${commit}:${branch}`;
