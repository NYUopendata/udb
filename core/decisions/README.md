# Core Decisions

`core/decisions/` 保存正式架構、治理或交付決策。

目前 `ADR` 採以下結構：

- `core/decisions/adr/index.md`
  - ADR 索引
  - 屬於投影層，不是逐筆決策的唯一事實來源
  - 由既有 `records/*.md` 後續整理產生，不屬於 `project_init` scaffold
- `core/decisions/adr/records/*.md`
  - 每一份 ADR 的正式文件
  - 是索引與後續引用的唯一事實來源

`ADR` 適用於會影響 `core/` 層語義、authority boundary、artifact taxonomy、驗證契約或跨多個下游 `spec / plan / tests` 的正式決策。
