import { renderMermaidSVG } from "beautiful-mermaid";

export default function Mermaid({ chart }: { chart: string }) {
  const svg = renderMermaidSVG(chart, {
    bg: "var(--color-fd-card)",
    fg: "var(--color-fd-foreground)",
    accent: "var(--color-fd-primary)",
    font: "system-ui",
  });
  return (
    <div
      dir="ltr"
      className="diagram"
      dangerouslySetInnerHTML={{ __html: svg }}
    />
  );
}
