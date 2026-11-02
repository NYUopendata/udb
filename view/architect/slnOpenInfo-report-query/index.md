# slnOpenInfo Report Query Artifact

> 範圍：`slnOpenInfo/Controllers/Report`、`slnOpenInfo/Controllers/ReportBase`
> 模式：`多檔`
> template 來源：`view/architect/templates/feature-analysis-artifact-template.example.json`

## Overview

- 這份 artifact 分析的不是單一報表，而是 `slnOpenInfo` 對外公開報表查詢子系統。
- 核心入口包含：
  - `ReportController`：報表目錄與分類導引
  - `ReportBaseController<TViewModel>`：148 支報表 controller 的共通查詢 / 分頁 / 匯出框架
  - `StatStudentStatisticsController`、`TourStatStudentStatisticsController`：舊式 `FilterBaseController` 家族的例外入口
- 你特別要求的「深度繼承與外部 DLL 相依鏈」已獨立整理在 [dependencies.md](./dependencies.md)。

## 檔案導引

| 檔案 | 內容 |
|---|---|
| [context.md](./context.md) | 子系統定位、責任、邊界、成果與約束 |
| [flows.md](./flows.md) | 報表目錄、標準查詢、匯出、舊式查詢流程 |
| [structure.md](./structure.md) | controller 家族、抽象基底、共通契約與分類結構 |
| [rules.md](./rules.md) | 查詢、分頁、匯出、安全驗證、例外與限制 |
| [dependencies.md](./dependencies.md) | controller → base → service → domain → repository/data 的完整相依鏈 |
| [dependency-matrix.json](./dependency-matrix.json) | 全部 150 支 report controller 的機器可讀相依矩陣 |
| [inventory.md](./inventory.md) | 全部報表 controller 與分類盤點 |

## 第二層類別 Artifact

| 類別 | 數量 | 入口 |
|---|---:|---|
| 校務評鑑 | 5 | [evaluation](./evaluation/index.md) |
| 財務類 | 19 | [finance](./finance/index.md) |
| 研究類 | 13 | [research](./research/index.md) |
| 校務類 | 19 | [school](./school/index.md) |
| 學生類 | 53 | [student](./student/index.md) |
| 教職類 | 39 | [teacher](./teacher/index.md) |
| 根層入口 | 2 | [root](./root/index.md) |

## 閱讀順序

1. 先看 [context.md](./context.md) 了解這份 artifact 把什麼視為「報表查詢子系統」。
2. 再看 [flows.md](./flows.md) 掌握報表目錄、標準查詢、匯出、Tour/Legacy 路線。
3. 接著看 [structure.md](./structure.md) 對照具體 controller 家族與基底抽象。
4. 深入相依時看 [dependencies.md](./dependencies.md) 與 [dependency-matrix.json](./dependency-matrix.json)。
5. 要往單一類別下鑽時，直接進第二層類別 artifact。
6. 最後以 [inventory.md](./inventory.md) 回查全部報表入口。

*最後更新：2026-07-09*
