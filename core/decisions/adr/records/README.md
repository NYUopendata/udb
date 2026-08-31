# ADR Records

`core/decisions/adr/records/` 保存每一份 ADR 的正式 markdown 檔案。

每一份 ADR 都必須是單獨檔案，並具備最小核心 metadata。若後續建立 `../index.md`，其內容必須由各 ADR record 的 metadata 彙整產生；索引不是唯一事實來源，且在尚未產生前可以不存在。

## Required Minimum Metadata

- `item_type`: 固定為 `adr`
- `status`: 例如 `draft`、`reviewed`、`accepted`、`superseded`、`closed`
- `date`: 決策日期，格式 `YYYY-MM-DD`
- `decision`: 決策標題

建議另外補：

- `owner`
- `source`
- `depends_on`
- `supersedes`
- `affects`

## Suggested File Naming

建議格式：

- `YYYY-MM-DD-<decision-slug>.md`

例如：

- `2026-06-30-adr-derivation-and-index-authority.md`

## Suggested Skeleton

```md
# <ADR Title>

## Metadata

- item_type: `adr`
- status: `draft`
- date: `YYYY-MM-DD`
- decision: `<short decision title>`

## Context

## Decision

## Consequences

## Downstream Impact
```
