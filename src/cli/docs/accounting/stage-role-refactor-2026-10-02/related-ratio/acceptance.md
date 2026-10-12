# 財1-5／SH01-RelatedRatio 驗收

範圍只含新 .NET CLI `related-ratio`。基線 `a01e3800a8057868cd6c34789d9d00c9185ce864`；import／persistence contract 2.0.0。其他四條 Shape pipeline 與 HP01／QL01／MT01／DOC01 不因本項通過而完成。

## 來源與隔離

- 原始來源：`/home/cys/external/plan-work/115/會計處/(2階)(會計國立-昱宏)財1-4至財1-6-給二科(115.04.20).xlsx`，sheet `財1-5`；原始檔唯讀，重播後 SHA256 仍為 `838297b9046a6fdd6b10f18651b0204e45952ed187485829e9971f8e2d28dc6a`。
- 共用 normalization 的資料 checksum：`7dffe95f23d26734fafc5173a49152a51a014a1ddf4413d0bee7abc95ad6f796`；46來源列、九欄header、四類比率。
- 容器：`udb-acceptance-accounting-sh01`；連線僅 `127.0.0.1:14337`；資料庫 `IPWEB_ACCOUNTING_SH01_RELATED_RATIO`。使用 `core/operations/import-acceptance-db` 建立，不寫正式庫。
- Reference：既有正式 snapshot 的 SYS_B_UNIVERSITY、OPENDATA_B_SBRD_UNIVERSITY_MTL、SYS_SEQ；另外四表為bootstrap readiness依賴。Target DDL：文件化 production ERD `Docs/ERD/HEIP_114_PRODUCTION/tables/ACCOUNTING_RELATED_RATIO.md`，不是本次重新擷取的 production schema。
- Bootstrap SQL hash `951d924c6fdf80825e035c1187c10938d6af5db555adf333fbb7d2a94bb9d59a`；snapshot payload 是既有受信任本地來源，SQL hash不是payload來源等價的獨立證明。
- Evidence tier：直接 normalized workbook-to-DB；摘要見 [acceptance-facts.json](acceptance-facts.json)。原始資料、SQL seed、local config與密碼不提交。

## Before／After

| 項目 | Before | After |
| --- | --- | --- |
| Rules／Shape | 46→184／184→184 | 46→46／46→184 |
| JSON 業務及write-plan內容 | 基準 | 排除輸出artifactPath後全部相同，DB 0列／SEQ0 |
| 第一輪 SQL | 184列、SEQ184 | 184列、SEQ184，逐12欄一致 |
| 第二輪 SQL（中間不reset） | PK碰撞，回滾至184／184 | 368列、SEQ368，兩批逐12欄一致 |
| 第一輪 RPT_SEQ／百分比加總 | 16836／22844.56 | 16836／22844.56 |
| 兩輪 RPT_SEQ／百分比加總 | 未成功 | 67528／45689.12 |
| TRX_DATE | 時鐘產生 | 368列全部19字、可解析；不是固定來源值 |

刻意差異：SQL RPT_SEQ改為同交易配置key減1，保留JSON的batch-local序號；公開trace改反映來源粒度／Shape展開。Lookup predicate、必要欄位／lookup／parse順序、錯誤收集、百分比rounding及固定欄值不變。底層共用查詢服務與allocator未修改。

## Schema 與失敗驗證

ERD／contract／container皆13欄：4個INT、8個VARCHAR與DECIMAL(15,5)，全部NOT NULL。DataModel constructor與DataTable欄名、欄序、CLR type、nullable metadata逐項測試；字串長度依序為12／12／12／40／1／1／19／12。DataTable對decimal只表達CLR decimal，SQL負責precision／scale容量；不聲稱DataColumn能原生表達DECIMAL(15,5)。

真實交易測試在指定隔離DB執行，前後比較完整全欄row JSON及SYS_SEQ，不只筆數：

- 配號後第二列學校key超長：materialization失敗，無部分bulk／commit，rows與SEQ不變。
- 真實配號後由測試替身只替換第二列key製造既有PK衝突：SqlException 2627／2601，先前bulk列與配號共同回滾。
- Adapter Int32邊界另以fake allocator測試。共用allocator現有unchecked Int32溢位未修，不能由此宣稱allocator支援完整邊界。

## 重現入口與證據

`plan/reviews/migration-batch-closeout/2026-10-02-related-ratio-bootstrap.py` 準備slice bootstrap；依core operation README建立本地DB。`2026-10-02-related-ratio-replay.py --phase after --reset` 僅對固定本批DB清target／歸零SEQ一次，然後連續兩輪；不可套用到production或其他slice。Before紀錄來自基線runtime，不可用after DLL重寫。

測試使用正式test skill；SQL rollback需設定 `IPWEB_RELATED_RATIO_TEST_CONNECTION` 為上述local config的連線字串，不把密碼放命令列。`.NET`完整1637 passed、0 failed、1 skipped（舊學生formal lookup連線未設定；本批兩個真實DB測試均執行）。Python完整224 passed。編譯後red有8項預期失敗；正式oracle另2項Python red後修正。Build PASS；fresh Roslyn 0 semantic errors、7 binding不變，獨立架構審查PASS，見 [architecture.md](architecture.md)。

本地原始runner事件：`/tmp/udb-related-ratio-red`、`/tmp/udb-related-ratio-final-green`、`/tmp/udb-related-ratio-oracle-red`、`/tmp/udb-related-ratio-python-green` 的 `events/root/2026-10-02/events.json`。Review與修正過程見 `plan/reviews/migration-batch-closeout/2026-10-02-related-ratio-sop-preflight.md`。

## 後續限制

共用allocator容量問題歸後續共享基礎設施owner：先以真實SQL交易建立邊界red，審查跨importer影響後獨立修正。此批不擴大至共用allocator、不執行production更新、不推送遠端。下一slice建議PrivateAllIncomes，仍須自己的完整SOP與來源驗收。
