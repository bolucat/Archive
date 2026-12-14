import labels from "./labels.json";

export type Label = keyof typeof labels.en;

export function label(locale: string, key: Label): string {
  const strings: Record<string, Partial<Record<Label, string>>> = labels;
  return strings[locale]?.[key] ?? labels.en[key];
}
