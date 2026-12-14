import { Fragment, jsx, jsxs } from "react/jsx-runtime";
import { toJsxRuntime } from "hast-util-to-jsx-runtime";
import { createHighlighterCore } from "shiki/core";
import { createJavaScriptRegexEngine } from "shiki/engine/javascript";

const highlighter = createHighlighterCore({
  themes: [
    import("shiki/themes/github-dark.mjs"),
    import("shiki/themes/github-light.mjs"),
  ],
  langs: [
    import("shiki/langs/jsonc.mjs"),
    import("shiki/langs/shellscript.mjs"),
    import("shiki/langs/yaml.mjs"),
    import("shiki/langs/toml.mjs"),
    import("shiki/langs/powershell.mjs"),
  ],
  engine: createJavaScriptRegexEngine(),
});

export async function highlight(code: string, lang: string) {
  const shiki = await highlighter;
  if (lang === "json") lang = "jsonc";
  if (!shiki.getLoadedLanguages().includes(lang)) return;
  const tree = shiki.codeToHast(code.replace(/\n$/, ""), {
    lang,
    themes: { dark: "github-dark", light: "github-light" },
    defaultColor: false,
  });
  return toJsxRuntime(tree, {
    Fragment,
    jsx,
    jsxs,
    components: { pre: ({ children }) => jsx(Fragment, { children }) },
  });
}
