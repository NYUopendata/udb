# Core Decisions

`core/decisions/` 保存正式架構、治理或交付決策。

## ADR Records

- `core/decisions/adr/records/*.md`
  - 每一份 ADR 的正式文件
  - 是索引與後續引用的唯一事實來源

## 衍生索引

`core/decisions/adr/index.md` 是可選的衍生投影，不屬於 `project_init` scaffold；在尚未產生索引前，此檔案可以不存在。若後續建立索引，其內容必須由 `records/*.md` 的 metadata 彙整產生，且不得取代逐筆 ADR 作為唯一事實來源。

`ADR` 適用於會影響 `core/` 層語義、authority boundary、artifact taxonomy、驗證契約或跨多個下游 `spec / plan / tests` 的正式決策。
