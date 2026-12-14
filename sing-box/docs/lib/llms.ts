import { llms } from "fumadocs-core/source";
import { i18n } from "./i18n";
import { loadLocaleSource } from "./source";

export async function getDocsLlms() {
  const { source } = await loadLocaleSource(i18n.defaultLanguage);
  return llms(source, {
    renderPage: async (page) => `# ${page.data.title} (${page.url})

${await page.data.getText("processed")}`,
  });
}
