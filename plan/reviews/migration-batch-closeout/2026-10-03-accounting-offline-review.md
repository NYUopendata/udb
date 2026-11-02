# Accounting 離線 identity 驗證 review

## 範圍與基準

Contract：`2026-10-03-accounting-offline-contract.md` v1.0.0。
本批只有 task-scoped prepare/replay 與進度／證據文件，沒有修改 .NET runtime、長期測試、原始 Excel 或既有 ERD。
既有錯誤 nonidentity baseline 保留在 `accounting-full-20261002/verified-baseline`，其六個第二輪 PK failure 不是正式 writer 缺陷的證明。
先完成 contract／QA review，再建立腳本、postfill review、build／tests、source acceptance。
沒有 runtime 行為修改，因此不新增 runtime red case、不重做 Roslyn；不能把本批當成四個 writer 清理已完成。

## 獨立審查

Reviewer：`/root/related_ratio_sop_review`，由 migration-batch-closeout 的第二 agent gate 啟動。
Contract／QA review 要求：明訂 profile 間 TRUNCATE、兩輪不 reset、identity rollback gap、LOG 自有 identity 集合、兩模式各自的執行矩陣。均已補入契約。
Postfill 找到 settings Path+str 錯誤，以及 LOG 配號誤依 business-key 排序的假設，皆在 DB replay 前修正。
複查 PASS：LOG 按業務鍵核快照；identity 模式另核 1001+7*n 完整集合，不以 actual 反填 expected。
Final review PASS：獨立核對兩模式 raw facts SHA、binary hash、各 13 組 CLI 結果及各 22 份 parity artifacts；全部通過。9 個 staged 檔案未混入 runtime／長期 fixture；board 保持 NOT_COMPLETE，未過度簽核。

## 高風險 guardrails

- Header matrix：apply，重新使用既有 normalization config，校验 manifest data checksum／source hash。
- Verification-only totals：skip 新規則，未變更既有 oracle／商業展開語意；所有既有 numeric sums 照驗。
- Companion summary：skip，沒有新增 writer／來源。
- Identifier parity：apply，現有 source oracle、實際 historical reference map 逐碼對照，未更動 lookup predicate。
- Bootstrap precedence：apply，新 localhost 14343／14344、精確 DB 名稱與明示 CLI override。
- Source completeness：13 已實作 profiles，四份原始 workbook 不變；尚需追蹤名單為 DOMAIN_DECISION，不冒列完成。

## Acceptance

兩種 LOG 模式各 13 JSON、13 首輪 SQL、13 第二輪 SQL 全部通過。
每模式公私網址不 reset 連續匯入，150 列、SYS_SEQ 37→187，identity 101+3*n；既有列全欄保持。
三份財務來源各 22／21／100 列，兩模式 update／LOG 逐欄及數值加總通過。
Main／LOG 共 11 表的型別、長度、精度、nullability、順序、PK、identity flag／seed／increment 與**重建 schema**一致。
core operation 的 `formal-snapshot` 僅表示既有 reference manifest 格式；target schema 明確是 offline hypothesis，並非正式 metadata。
完整數值、來源 hash、binary hash、raw facts hash：`src/cli/docs/accounting/stage-role-refactor-2026-10-02/offline-acceptance-facts.json`。

Build skill collect／execute PASS，`/tmp/build-log-fre0mcst.json`。
Build 仍有既有測試 nullability warnings；未修改相關程式，不宣稱 zero-warning。完整 diagnostics 見 facts 指向的檔案。
Test skill：.NET 1873 passed／0 failed／1 formal lookup skipped；Python 246 passed。
建置與 .NET 測試依序執行。兩個新驗收 DB 與 integration test-owned DB 隔離。

## 限制與剩餘交付

本批 PASS_OFFLINE_HYPOTHESES，不恢復 formal schema equivalence 或 whole SOP signoff。
沒有在新 identity fixture 注入交易失敗；既有 17 SQL integration tests 通過仍是原 fixture 的證據，不得混為新 schema rollback 證明。
四個 expanded writer 手動衍生 RPT_SEQ、長期 identity-aware fixture／oracle 與 Web 年度加總修正留待下一獨立 SOP 批次。
LOG 两種模式都通過不表示已辨識正式 LOG 設定。
不連正式 DB，不 push，不 stage 使用者既有 AGENTS／學生／report-migration／external／view 變更。
