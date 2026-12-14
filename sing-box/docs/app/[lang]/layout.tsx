import type { Metadata } from "next";
import { direction } from "@/lib/i18n";
import { appName, site } from "@/lib/shared";
import "../global.css";

export const metadata: Metadata = {
  metadataBase: new URL(site),
  title: { default: appName, template: `%s · ${appName}` },
  icons: { icon: "/icon.svg" },
};

export default async function Layout({
  params,
  children,
}: LayoutProps<"/[lang]">) {
  const { lang } = await params;
  return (
    <html lang={lang} dir={direction(lang)} suppressHydrationWarning>
      <body className="flex flex-col min-h-screen">{children}</body>
    </html>
  );
}
