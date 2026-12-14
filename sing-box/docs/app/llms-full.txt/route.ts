import { readFile } from "node:fs/promises";
import { i18n } from "@/lib/i18n";
import { getDocsLlms } from "@/lib/llms";

export const revalidate = false;

export async function GET() {
  if (process.env.NODE_ENV === "production")
    return new Response(
      await readFile(
        /* turbopackIgnore: true */ ".source/static/llms-full.txt",
        "utf8",
      ),
    );
  return new Response(await (await getDocsLlms()).full(i18n.defaultLanguage));
}
