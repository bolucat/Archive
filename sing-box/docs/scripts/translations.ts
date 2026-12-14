import { zhCN } from "@fumadocs/language/zh-cn";
import { zhTW } from "@fumadocs/language/zh-tw";
import { uiTranslations } from "fumadocs-ui/i18n";
import { i18n } from "../lib/i18n";
import uiStrings from "../lib/translations.json";

export const translations = i18n
  .translations()
  .extend(uiTranslations())
  .add(uiStrings)
  .add({ "zh-Hans": zhCN().value, "zh-Hant": zhTW().value });
