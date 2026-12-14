"use client";

import { useEffect, useState } from "react";
import { RefreshCw } from "lucide-react";

function randomPassword(size: number) {
  const bytes = crypto.getRandomValues(new Uint8Array(size));
  return btoa(String.fromCharCode(...bytes));
}

export function PasswordGenerator({
  dual,
  refresh,
  password,
  other,
}: {
  dual?: boolean;
  refresh: string;
  password: string;
  other: string;
}) {
  const [values, setValues] = useState<string[]>([]);
  const generate = () =>
    setValues(
      dual ? [randomPassword(16), randomPassword(32)] : [randomPassword(16)],
    );
  useEffect(() => {
    generate();
  }, [dual]);
  const labels = dual ? ["2022-blake3-aes-128-gcm", other] : [password];
  return (
    <div className="not-prose my-5 rounded-xl border bg-fd-card p-4">
      <div className="grid gap-3" aria-live="polite">
        {labels.map((name, i) => (
          <div key={name}>
            <div className="text-sm font-medium">{name}</div>
            <output
              dir="ltr"
              className="block min-h-6 select-all break-all font-mono text-sm"
            >
              {values[i]}
            </output>
          </div>
        ))}
      </div>
      <button
        type="button"
        onClick={generate}
        className="mt-3 inline-flex cursor-pointer items-center gap-2 rounded-md border bg-fd-background px-3 py-1.5 text-sm hover:bg-fd-accent"
      >
        <RefreshCw size={14} /> {refresh}
      </button>
    </div>
  );
}
