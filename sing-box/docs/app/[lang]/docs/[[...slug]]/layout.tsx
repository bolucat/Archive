"use client";

import { use, useMemo } from "react";
import dynamic from "next/dynamic";
import {
  type SidebarProps,
  SidebarProvider,
  SidebarTrigger,
  SidebarCollapseTrigger,
  useSidebar,
} from "fumadocs-ui/layouts/notebook/slots/sidebar";
import { Provider } from "@/components/provider";
import { direction, i18n } from "@/lib/i18n";
import {
  getSectionTabs,
  hasArticles,
  hasLocale,
  readLocaleSource,
} from "@/lib/source";
import { DocsLayout } from "fumadocs-ui/layouts/notebook";
import { baseOptions } from "@/lib/layout.shared";

const LazySidebar = dynamic(
  () =>
    import("fumadocs-ui/layouts/notebook/slots/sidebar").then((m) => m.Sidebar),
  { ssr: false },
);
const slots = {
  sidebar: {
    provider: SidebarProvider,
    trigger: SidebarTrigger,
    collapseTrigger: SidebarCollapseTrigger,
    useSidebar,
    root: (props: SidebarProps) => <LazySidebar {...props} />,
  },
};

export default function Layout({
  params,
  children,
}: LayoutProps<"/[lang]/docs/[[...slug]]">) {
  const { lang, slug = [] } = use(params);
  const activeLang = hasLocale(lang) ? lang : i18n.defaultLanguage;
  const locale = readLocaleSource(activeLang);
  const base = baseOptions(activeLang);
  const tree = locale.source.getPageTree(activeLang);
  const tabs = useMemo(() => getSectionTabs(tree), [tree]);
  return (
    <Provider
      dir={direction(activeLang)}
      searchLocale={hasArticles(activeLang) ? activeLang : "en"}
      i18n={locale.i18n(slug)}
    >
      <DocsLayout
        {...base}
        nav={{ ...base.nav, mode: "top" }}
        tabMode="navbar"
        tabs={tabs}
        slots={slots}
        tree={tree}
      >
        {children}
      </DocsLayout>
    </Provider>
  );
}
