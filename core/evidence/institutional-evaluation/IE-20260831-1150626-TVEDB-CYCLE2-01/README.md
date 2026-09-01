# 1150626 技專校務評鑑第二週期作業證據

## Metadata

- item_type: `execution-evidence`
- evidence_id: `IE-20260831-1150626-TVEDB-CYCLE2-01`
- status: `in-progress`
- current_gate: `G6-evidence-review-required`
- owner: `OpenData`
- created_at: `2026-08-31T12:03:50+08:00`
- source_chain:
  - [`execution-facts.json`](execution-facts.json)
  - [`source-profile.json`](source-profile.json)
  - [`transformation-receipt.json`](transformation-receipt.json)
  - [`db-preflight.json`](db-preflight.json)
  - [`json-prewrite-verification.json`](json-prewrite-verification.json)
  - [`container-g1-acceptance.json`](container-g1-acceptance.json)
  - [`production-replacement-rollback-preview.json`](production-replacement-rollback-preview.json)
  - [`production-replacement-commit.json`](production-replacement-commit.json)
  - [`production-replacement-post-commit-verification.json`](production-replacement-post-commit-verification.json)
  - [校務評鑑匯入與發布 Workflow](../../../operations/institutional-evaluation-import/README.md)

## 已確認

- OpenInfo 已修復並以 CIFS 3.1.1 掛載至 `/home/cys/mnt/openinfo`；指定檔可讀，並已保存至 `external/import/校務評鑑/115.08.28提供/`。
- 指定來源大小 17,425 bytes，SHA-256 為 `16edcf1b48afad0066c2a78738fb14d89bce0603e560d6bd3bfd1b3e85ab4fc1`；與掛載來源逐位元相同。
- 新檔為技專校院第二週期（113–117 學年度）73 校公開寬表。與 `114.11.05提供` 奉核檔的 73 校名單相同；20 校由「114學年度受評中」更新為實際結果，53 校不變。
- production 唯讀查核顯示目前 `TVEDB` 第二週期恰有 365 筆有效列，即 73 校 × 5 項，沒有重覆或缺漏。來源空白備註正規化為 `-` 後，差異精確為 20 校 × 5 項，共 100 個業務鍵。
- 已新增 contract 0.3.0 的 `tvedb-cycle2-1150626` profile，以 0.4.0 加入正式資料庫前的 Docker MSSQL G1、0.5.0 加入 G2 前的 live View 隔離條件、0.6.0 固定明示交易及 code page 驗證，並以 0.7.0 納入 production 全交易 rollback preview 與 SQL Server stored definition 正規化比對；舊 `hedb-cycle3-114h2` 仍為向後相容預設。校務評鑑 resolver 現在只接受唯一的 `ACTIVE=Y`、非舊校主檔列，校碼 `1036` 已可決定性解析。
- 受治理轉換器已產生 9,217 bytes、100 列的七欄匯入檔，SHA-256 為 `f3ecdedc35f0942b667d2ade6b02b607e7b75a8bf43908e23e31ec226dc755ae`；連續重跑位元組一致。
- JSON 預寫入成功：100／100／100、七階段完整、20 個唯一學校 key、69 筆通過、11 筆有條件通過、20 筆 `-` 備註、全部 `TVEDB` 與 `ACTIVE=N`，且 artifact 與機器匯入檔逐列順序相同。
- JSON 最終緊鄰查核前後皆為：`MAX(RPT_SEQ)=3886`、log 20、cycle active 365、inactive 0、`SEQ_RPT.NOW_VALUE=321699462`；本次 JSON 命令未改變這些值。較早的共用 sequence 漂移已保留為並行觀察，不歸因於 JSON provider。
- G1 已在 fresh `accounting-import-mssql / IPWEB_ACCOUNTING_IT` 執行真正的 `Test --target mssql`：先建立 365 筆舊有效基準，再新增 100 筆 `ACTIVE=N`；逐列與來源完全一致，舊 365 筆未改、log 0、`RPT_SEQ=365–464`、`SEQ_RPT=100`。
- 替換 SP 已只在測試容器部署並執行明確交易預演：交易內新 100 筆 `N→Y`、舊 100 筆 `Y→N`、audit 200；`ROLLBACK` 後完全回到預演前狀態。
- 主表、log 與 sequence 清空後，已重新套用 365 筆基準並完整重跑第二輪。兩輪基準 semantic SHA-256 同為 `8ccd5757753b7692b8439cb1439165d3bcdcfe07a86f8f3ffc758679d4365ffb`，新 100 筆同為 `8f5aa7f7cb70a2b910b527538f2095e421bf183424d13ef6d38ed9eebf82bb54`。
- 最終清場為主表 0、log 0、`SEQ_RPT=0`，`sql/90-verify.sql` 通過；專用 container、network 與 volume 已移除，其他 3 個既有容器未受影響。
- Python unittest 已由 G1 的 33/33 擴充為 production runner 後的 35/35 並全數通過；完整 CLI solution 188/188 通過，官方 Release build 0 diagnostics。
- 使用者先核准窄範圍 G2；執行前純 SELECT 證實未篩選的 View 會把 20 組 `ACTIVE=N` 候選一併輸出，使 live View 由 73 列立即變成 93 列，因此第一次 G2 已在寫入前停止。
- 使用者另行核准 View 安全修正及成功後沿用 G2。受治理 DDL 先在 production 明確交易中 `ROLLBACK` 預演，預演前、套用中與回滾後新連線皆為相同 73 列及相同語意 SHA-256；正式提交後新連線亦確認只有 `IE.active='Y'` 這項語意變更，主表與 log 均未異動。
- 第一次 View 正式提交嘗試因 driver 隱含交易造成 `@@TRANCOUNT=2`，在 commit 前停止並完整回滾；改用 autocommit connection 搭配 SQL 明示單一交易後，`@@TRANCOUNT` 由 1 提交為 0。
- G2 production CLI 已新增並提交 100 筆 `ACTIVE=N`，`RPT_SEQ=3887–3986`；新連線逐列驗證 20 校、五分類各 20、69 筆通過、11 筆有條件通過、20 筆 `-`，100 個目標 key 及來源順序完全一致。
- G2 完成後的 production 快照為 cycle active 365、inactive 100、log 20、View 73 列；當時 View 語意 SHA-256 為 `17469583991b0f368a286702c093d740cab6f72c8fb24ad747b9980a30f02a30`，啟用、舊列停用與替換 SP 均尚未執行。
- `NAME` 是 code page 950 的 `VARCHAR`；第一次 pymssql 文字讀取產生表面亂碼。SQL Server 端 `NVARCHAR` 轉換及 100 筆原始 CP950 bytes 比對均與來源完全一致，確認不是資料亂碼。
- 2026-09-01 已在 production 的單一明示交易中完成替換 rollback preview：交易內新 100 筆 `N→Y`、舊 100 筆 `Y→N`、200 筆 audit 均精確成立；View 仍為 73 列，其中 20 校符合新版來源、53 校完全不變。
- preview 已完整 `ROLLBACK`。同連線及新連線均證明候選仍為 100 筆 `ACTIVE=N`、舊目標仍為 100 筆 `ACTIVE=Y`、log 仍為 20、View 仍為原 73 列，替換 SP 不存在，持久 production 副作用為 0。
- 使用者以「正式切換」明確核准 G3／G4。2026-09-01 09:21:05（Asia/Taipei）在 `db-100/HEIP_114_PRODUCTION` 的單一明示交易提交：新版 100 筆 `N→Y`、舊版 100 筆 `Y→N`、200 筆 `Update` audit，`@@TRANCOUNT` 由 commit 前 1 回到 0。
- 正式切換後 cycle active／inactive 仍為 365／100；候選 `RPT_SEQ=3887–3986` 已全部有效，配對舊列全部失效。log 由 20 增至 220，正式 PatchId `IE-20260831-1150626-C2-REPLACE-001` 恰有 200 筆且逐筆為正確異動前快照。
- View 仍為 73 列且皆為 `ACTIVE=Y`；20 個目標校均符合新版候選值，交易中驗證 53 個非目標校完全不變。受治理 replacement SP 已持久部署，stored definition canonical hash 與資產一致。
- 交易內驗證後的第一個新連線與獨立程序第二次唯讀驗證皆通過；200 筆目標列、200 筆 Patch log、73 列 View 與 SP definition hash 均與 commit receipt 完全一致，transaction count 為 0。
- PR #316 的三項 GitHub review 意見已逐項仲裁為成立並由 commit `d65814d7a` 修正、回覆及 resolve；完整回歸為 .NET 190/190、Python 39/39、Release build 0 diagnostics。本次是 production 完成後的程式強化，未開啟 production 連線，也未改寫正式 commit／verification receipts。

## 核心產物

| 產物 | 用途 | 狀態 |
| --- | --- | --- |
| [`source-profile.json`](source-profile.json) | 73 校來源、20 校差異與逐校值 | confirmed |
| [`transformation-receipt.json`](transformation-receipt.json) | 寬表至 100 列長表的來源鏈與雜湊 | confirmed |
| [`json-prewrite.json`](json-prewrite.json) | G1 前的完整寫入計畫 | confirmed-no-database-write |
| [`json-prewrite-verification.json`](json-prewrite-verification.json) | 逐列、分布與緊鄰無副作用查核 | pass-for-G1 |
| [`container-g1-acceptance.json`](container-g1-acceptance.json) | 兩輪 Test MSSQL 實寫、rollback、清場與 teardown 總驗收 | pass |
| [`container-run-1-mssql-verification.json`](container-run-1-mssql-verification.json)／[`container-run-2-mssql-verification.json`](container-run-2-mssql-verification.json) | 兩輪新連線逐值與 aggregate 驗證 | pass-and-semantic-parity |
| [`container-run-1-replacement-rollback.json`](container-run-1-replacement-rollback.json)／[`container-run-2-replacement-rollback.json`](container-run-2-replacement-rollback.json) | 兩輪 200 筆 audit 交易預演與回滾 | pass |
| [`container-cleanup-verification.json`](container-cleanup-verification.json)／[`container-teardown-verification.json`](container-teardown-verification.json) | 空狀態、初始化驗證及測試資源移除 | pass |
| [`container-failures-and-recovery.json`](container-failures-and-recovery.json) | G1 中失敗嘗試、修正與無 production 副作用 | confirmed |
| [`g1-request.json`](g1-request.json) | 舊 gate 編號下的 production 請求原貌 | superseded-before-approval |
| [`g2-request.json`](g2-request.json) | production 100 筆 `ACTIVE=N` 核准、初始停止與完成範圍 | approved-and-executed-pass |
| [`g2-pre-execution-read-only.json`](g2-pre-execution-read-only.json) | G2 前最新正式庫狀態與 View 73→93 影響 | stop-before-write |
| [`production-view-rollback-preview.json`](production-view-rollback-preview.json)／[`production-view-deployment.json`](production-view-deployment.json) | View 安全修正的交易預演、提交與新連線驗證 | pass; output stayed 73 |
| [`g2-pre-execution-after-view.json`](g2-pre-execution-after-view.json) | View 修正後的 G2 來源、重覆、業務鍵與隔離重查 | pass |
| [`production-g2-mssql-receipt.json`](production-g2-mssql-receipt.json) | production CLI 七階段及 100 筆 commit | pass |
| [`production-g2-new-connection-verification.json`](production-g2-new-connection-verification.json) | 100 筆逐值、CP950 bytes、序號、aggregate 與 View 驗證 | pass; mismatches 0 |
| [`production-current-state-after-g2.json`](production-current-state-after-g2.json) | G2 封存前最終唯讀快照及 SP 未部署證明 | confirmed-no-write |
| [`g3-g4-replacement-preview-request.json`](g3-g4-replacement-preview-request.json) | production 原子替換的全交易 rollback 預演核准與結果 | approved-executed-pass-rolled-back |
| [`production-replacement-preview-preflight.json`](production-replacement-preview-preflight.json) | preview 前來源、目標配對、View、log 與 procedure 唯讀狀態 | pass-no-write |
| [`production-replacement-rollback-preview.json`](production-replacement-rollback-preview.json) | production 100／100／200 原子替換預演及同／新連線回滾驗證 | pass-rolled-back-no-persistent-side-effects |
| [`g3-g4-replacement-commit-request.json`](g3-g4-replacement-commit-request.json) | production 正式切換、SP 部署及 200 筆 audit 的明確核准與結果 | approved-executed-pass |
| [`g3-g4-replacement-commit-authorization.json`](g3-g4-replacement-commit-authorization.json) | commit 當下的不可變核准快照；SHA-256 與 preflight／commit receipt 相同 | confirmed-execution-input |
| [`production-replacement-commit-preflight.json`](production-replacement-commit-preflight.json) | 正式提交前最新來源、核准、目標配對、View、log 與 SP 唯讀狀態 | pass-no-write |
| [`production-replacement-commit.json`](production-replacement-commit.json) | G3／G4 單一交易 commit、200 筆 audit 與第一個新連線驗證 | pass-committed |
| [`production-replacement-post-commit-verification.json`](production-replacement-post-commit-verification.json) | 獨立程序第二次新連線唯讀驗證 | pass-no-additional-write |
| [`production-replacement-runner-test-receipt.json`](production-replacement-runner-test-receipt.json) | production 操作器聚焦 7/7 與完整 Python 35/35 測試 | pass-no-database-write |
| [`github-code-review-arbitration.json`](github-code-review-arbitration.json) | PR #316 三項 review 的證據比對、仲裁、修正 commit、紅綠測試與 thread resolution | accepted-3-resolved-3; no-database-write |
| [`test-receipt.json`](test-receipt.json) | test-first、聚焦與完整回歸結果 | pass |
| [`build-receipt.json`](build-receipt.json) | 正式 build runtime 結果 | pass |
| [`g1-container-test-receipt.json`](g1-container-test-receipt.json)／[`g1-container-build-receipt.json`](g1-container-build-receipt.json) | G1 完成後的完整回歸與 Release build | pass |
| [`db-preflight.json`](db-preflight.json) | schema、重覆、audit、學校 key 與 View 唯讀事實 | confirmed-at-observed-time |
| [`production-read-only-schema-addendum.json`](production-read-only-schema-addendum.json) | collation、log shape 與 73 組 NFKC 名稱唯讀核實 | confirmed-no-write |
| [`view-active-filter.candidate.sql`](view-active-filter.candidate.sql) | 原始非正式 View 候選及來源定義雜湊 | superseded-by-governed-DDL |
| [受治理 View DDL](../../../operations/database/institutional-evaluation/20260831_opendata_moe_institutional_evaluation_tvedb_cycle2_report_view_active_filter.sql) | production TVEDB 第二週期只輸出 `ACTIVE='Y'` | deployed-and-new-connection-verified |
| [原子替換 SP](../../../operations/database/institutional-evaluation/20260831_sird_institutional_evaluation_replace_active_batch.sql) | 新列啟用、舊列停用及雙側 audit | deployed-and-executed-in-production; canonical-definition-verified |

## 風險與作業邊界

- G0 核准來源保存與前置分析；使用者另明確要求先完成 Docker Test database 驗收，G1 已完成。G1 的 MSSQL 實寫只發生在已刪除的本機測試 volume。
- production 主表沒有 trigger；本次已用受治理 SP 在單一明確交易完成 100 筆新列 `N→Y`、100 筆舊列 `Y→N` 與 200 筆異動前 audit。未來修正仍不得繞過此原子 audit 邊界。
- `dbo.OPENDATA_MOE_INSTITUTIONAL_EVALUATION_TVEDB_CYCLE2_REPORT_VIEW` 已部署 `IE.active='Y'` 篩選；G2 後仍維持相同 73 列。此 View 安全修正不等於核准啟用或替換 100 筆候選。
- production replacement preview 先完整回滾；其後另依「正式切換」核准執行正式 commit。兩個 receipt 的 PatchId 與 transaction outcome 不同，不得混為同一次操作。
- 替換不配置 `RPT_SEQ`，所以共用 `SEQ_RPT` 的並行漂移只記為環境觀察，不作為替換成敗條件；正式閘門以 200 筆目標列、完整業務鍵、log、View 與交易狀態為準。
- 原始與衍生 Excel 位於未追蹤的 `external/import/`；在人工決定是否納入版本控制前，正式識別依 evidence 內的路徑、大小與 SHA-256。
- `aagp-audit governance status` 因 repo 缺少 `治理/state.json`，且工具失敗路徑使用目前 Python 不支援的 `datetime.UTC`，未能產生治理狀態；不得自行推定治理 gate。

## 下一個人工 gate

G3／G4 正式切換已完成且新連線驗證通過；本批不需要 G5 audit Backfill，因 200 筆雙側 audit 已在正式交易中同步建立。下一個 gate 僅為 G6 evidence review：由 reviewer 核對來源、核准、receipts、限制與外部檔案保存決策後，才可把本 evidence status 由 `in-progress` 改為 `complete`。

在新的獨立核准前，不得再次執行同一批次、變更這 200 筆目標列、修改 View 或進行 Backfill；正式 PatchId 已存在，受治理 SP 也會拒絕重複使用。
