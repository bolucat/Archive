import { browserLanguage } from "@/lib/browser-language";
import { i18n } from "@/lib/i18n";
import { docsRoute } from "@/lib/shared";

const redirect = `
${browserLanguage}
const lang = ["#home", "#license"].includes(location.hash) ? "en" : preferred;
location.replace("/" + lang + ${JSON.stringify(docsRoute)} + "/" + location.search + location.hash);
`;

export default function RootPage() {
  return (
    <>
      <script dangerouslySetInnerHTML={{ __html: redirect }} />
      <noscript>
        <meta
          httpEquiv="refresh"
          content={`0;url=/${i18n.defaultLanguage}${docsRoute}/`}
        />
      </noscript>
    </>
  );
}
