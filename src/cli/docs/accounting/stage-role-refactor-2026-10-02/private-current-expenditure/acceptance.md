# 財2-7 PrivateCurrentExpenditure 驗收

基線 `48ff43153`；import／persistence 2.0。使用者明示核准本張百分比恢復 legacy ToEven。範圍為新 .NET CLI，不寫正式資料庫、不 push。

## 來源與環境

115 W3 原始 workbook SHA-256 `4afde92c00242274c0fecb009f433f42ee45aed645855a77e5fa0bc14d831e63`，本次重新使用 shared preprocessor，來源 hash 未變。財2-7 的第2–4列 header materialize 為25欄、102來源列，normalization validation 全通過。完整 manifest/checksum、before DLL 與 JSON 保留於 `src/cli/.local/accounting-sh01-private-current-expenditure`；原始資料不提交。

固定 container `udb-acceptance-accounting-current`／`127.0.0.1:14339`／`IPWEB_ACCOUNTING_SH01_PRIVATE_CURRENT_EXPENDITURE`。八表 bootstrap readiness PASS；依賴見 [inventory](dependency-inventory.md)。References 使用既有 formal snapshot，target 使用 documented ERD，不宣稱本次 live capture。Before 由凍結 DLL 執行，after reset 只清此固定驗收庫；兩輪之間不 reset。

## 結果

Before：JSON 102→1020；SQL 首輪1020列／SEQ1020，十四欄 source parity PASS；第二輪 PK 碰撞，rows／SEQ 維持1020。

After：兩輪各102→1020，累積2040列／SEQ2040。每輪及累積十四欄值全符；累積 RPT_SEQ sum 2079780、NT sum 472842884、EXPENDITURE_PERCENT sum 40799.96，來源與 DB 一致。兩輪皆使用 source XLSX 推導 expected，第二輪加入非零 offset 後與首輪合併比全表，evidence tier A。

JSON before／after 只排除 `persistence.artifactPath`，其餘全部一致。真實來源沒有造成差異的中點值；正負1.225／1.235以獨立案例驗證 ToEven，NT 第五位保留另測。TOTAL 第十組保留來源值，測試 fixture 刻意不等於九類合計。

十五欄 SQL type／length／nullability／order 符合 documented DDL，RPT_SEQ 非 identity PK；NT decimal(15,5)、EXPENDITURE_PERCENT decimal(12,4)。每列 TRX_DATE 均為合法19字 timestamp。DataModel constructor、CLR types、NOT NULL、九字串 MaxLength 與合法長度邊界另由 C10 驗證。

真實 SQL 的 late materialization 與 late PK collision 兩案例均 Passed，前後完整 ordered rows JSON 與 SEQ 完全相同；不是只比較筆數。

## 檢查與限制

.NET 完整 solution：1684 passed、0 failed、1 skipped。唯一 skip 為既有學生 formal lookup 未配置連線；本張及前兩張六個 rollback 案例皆執行。Python 全套238 passed。Build skill SUCCESS，存在既有 compiler/analyzer warnings；fresh Roslyn 三 compilation 零 errors，七 binding 不變，獨立架構 review PASS 先於完整 green。

Compiled red：unit10、functional1、Python2 項 assertion failure，均於 runtime 修改前取得；Python 的 interpreter 缺套件曾阻止收集，修正執行環境後才計算 red。契約三輪先於 red，QA 結果與過程見 [SOP review](../../../../../../plan/reviews/migration-batch-closeout/2026-10-02-private-current-expenditure-sop-review.md)。Native TRX hashes、before／after parity 與 bootstrap facts 見 [acceptance-facts.json](acceptance-facts.json)。

共用 allocator 的 unchecked Int32 容量仍另批處理，fake-key adapter 上界不能證明 shared allocator 已修正。本張核准不延伸財2-8。下一張 PrivateCapitalExpenditure 仍須完整 SOP；SH01 尚有兩張，HP01／QL01／MT01／DOC01 未完成。
