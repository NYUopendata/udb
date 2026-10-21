# Accounting EF01 review

批次基準：master 00bbda94f，工作分支 refactor/accounting。

本批只修改 Accounting 十個 ApplyBusinessRules stage 的 Pure／Effect metadata；runtime contract 1.2.2 定義唯讀 query 屬 Effect。保持所有方法內容、查詢 SQL、展列、Seed 接線與交易不變。其他未提交的學生／文件修正、AGENTS.md、external/import、view/architect 不在批次內。

先審 contract／設計／QA：新增十個 metadata red，六十個 stage controls，inventory count guard；實作後 fresh Roslyn 與 full-source identity（僅還原十處 attribute）驗證，檢查 runtime 不讀取 governance attribute，再執行 CLI 測試。此批允許 metadata-only source／DB replay 豁免，但禁止聲稱正式重播完成。

獨立 review 要求：檢查風險、語意等價、測試盲點與 batch 邊界，具體列 findings／行號；無 findings 仍列限制。設計 review 在程式修改前完成；final review 在驗證後另行進行。五條 Shape 展列、十個 helper、虛假 lookup 選項與多表 materialization 仍 open。本次不做其餘重構或外部資料庫操作。
