import dynamic from "next/dynamic";
import { Tab, Tabs } from "fumadocs-ui/components/tabs";
import defaultMdxComponents from "fumadocs-ui/mdx";
import type { MDXComponents } from "mdx/types";
import type { Label } from "@/lib/labels";
import { PasswordGenerator } from "./password-generator";

const Mermaid = dynamic(() => import("./mermaid"));

export function getMDXComponents(
  label: (key: Label) => string,
  components?: MDXComponents,
) {
  return {
    ...defaultMdxComponents,
    Tab,
    Tabs,
    Mermaid: ({ chart }: { chart: string }) => <Mermaid chart={chart} />,
    PasswordGenerator: ({ dual }: { dual?: boolean }) => (
      <PasswordGenerator
        dual={dual}
        refresh={label("Refresh")}
        password={label("Generate Password")}
        other={label("Other ciphers")}
      />
    ),
    ...components,
  } satisfies MDXComponents;
}

declare global {
  type MDXProvidedComponents = ReturnType<typeof getMDXComponents>;
}
