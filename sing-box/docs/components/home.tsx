import { slug as headingId } from "github-slugger";

import {
  ArrowUpRight,
  BookOpen,
  Boxes,
  Download,
  History,
  MonitorSmartphone,
  Route,
} from "lucide-react";
import Link from "next/link";
import type { Label } from "@/lib/labels";
import { appName } from "@/lib/shared";
import { pageUrl } from "@/lib/source";

const links = [
  ["Installation", "installation/package-manager", Download],
  ["Graphical Clients", "clients", MonitorSmartphone],
  ["Configuration", "configuration", Boxes],
  ["Manual", "manual/proxy/client", BookOpen],
  ["Migration", "migration", Route],
  ["Change Log", "changelog", History],
] as const;

export function Home({
  lang,
  label,
}: {
  lang: string;
  label: (key: Label) => string;
}) {
  return (
    <div className="home">
      <header>
        <h1 id={headingId(label("Home"))}>{appName}</h1>
        <p>{label("The universal proxy platform.")}</p>
      </header>
      <nav>
        {links.map(([name, path, Icon]) => (
          <Link key={path} href={pageUrl(path.split("/"), lang) + "/"}>
            <Icon strokeWidth={1.7} aria-hidden />
            <span>{label(name)}</span>
            <ArrowUpRight className="rtl:-scale-x-100" size={16} aria-hidden />
          </Link>
        ))}
      </nav>
    </div>
  );
}
