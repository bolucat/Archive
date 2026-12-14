"use client";

import {
  SearchDialog,
  SearchDialogClose,
  SearchDialogContent,
  SearchDialogHeader,
  SearchDialogIcon,
  SearchDialogInput,
  SearchDialogList,
  SearchDialogOverlay,
  type SharedProps,
} from "fumadocs-ui/components/dialog/search";
import { experimental_useSearch as useSearch } from "fumadocs-core/search/client";
import type { AdvancedIndex } from "fumadocs-core/search/server";
import { useCallback } from "react";

async function loadIndex(api: string) {
  const [{ initAdvancedSearch }, response] = await Promise.all([
    import("fumadocs-core/search/server"),
    fetch(api),
  ]);
  if (!response.ok) throw new Error("Failed to load search index");
  const indexes: AdvancedIndex[] = await response.json();
  return initAdvancedSearch({ indexes });
}

let cached: { api: string; index: ReturnType<typeof loadIndex> } | undefined;

function searchIndex(api: string) {
  if (cached?.api === api) return cached.index;
  const index = loadIndex(api).catch((error) => {
    if (cached?.index === index) cached = undefined;
    throw error;
  });
  cached = { api, index };
  return index;
}

export default function DefaultSearchDialog({
  api = "/en/search.json",
  ...props
}: SharedProps & { api?: string }) {
  const search = useSearch(
    useCallback(async (query) => (await searchIndex(api)).search(query), [api]),
  );

  return (
    <SearchDialog {...search} {...props}>
      <SearchDialogOverlay />
      <SearchDialogContent>
        <SearchDialogHeader>
          <SearchDialogIcon />
          <SearchDialogInput />
          <SearchDialogClose />
        </SearchDialogHeader>
        <SearchDialogList />
      </SearchDialogContent>
    </SearchDialog>
  );
}
