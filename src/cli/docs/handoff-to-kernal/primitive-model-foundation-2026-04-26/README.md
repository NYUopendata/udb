# Primitive Model Handoff To kernal

**目的**：將本輪在 `IP_Web.Git/src/cli` 形成的 primitive model / Roslyn 治理討論，整理成可移交給 `kernal` 基礎建設專案的文件包。  
**主體方法論**：以 `contract-driven` 為主，不預設套用 DDD 架構詞。  
**日期**：2026-04-26

## 建議目標位置

本資料夾已鏡射 `kernal/docs/` 的桶位：

- `context/`
- `worklog/`
- `handoff-next/`

建議移入後對應如下：

- `context/primitive-model-contract-driven-foundation-2026-04-26.md`
  -> `kernal/docs/context/primitive-model-contract-driven-foundation-2026-04-26.md`
- `worklog/worklog-2026-04-26-primitive-model-foundation.md`
  -> `kernal/docs/worklog/worklog-2026-04-26-primitive-model-foundation.md`
- `handoff-next/handoff-2026-04-26-primitive-model-foundation.md`
  -> `kernal/docs/handoff-next/handoff-2026-04-26-primitive-model-foundation.md`

## 文件分工

- `context/`
  - 正式技術報告
  - 術語定義
  - attribute / interface / analyzer 規格
  - 實作範例
- `worklog/`
  - 本輪討論摘要
  - 形成的決策與產出
- `handoff-next/`
  - 下一步落地順序
  - 風險
  - 驗收條件

## 搬移腳本

若當前環境對 `kernal` repo 具有寫入權限，可直接執行：

```bash
./move-to-kernal.sh
```

此腳本會把三份正式文件複製到 `kernal/docs/context/`、`docs/worklog/`、`docs/handoff-next/`。

## 專案歸屬

這批內容應由 **基礎建設專案** 承接，原因：

- primitive model 是跨 feature 的底層語意治理，不是單一報表需求
- Roslyn analyzer、boundary governance、canonical factory 與 contract shape 都屬於 infrastructure concern
- 若留在單一業務專案內演化，容易再次退化成局部 wrapper，而不是可治理的共用方法
