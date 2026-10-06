# 校10／11 來源分流與正式結構修訂驗收

本次依使用者確認的來源分工與既有正式唯讀快照，完成契約 0.4 的隔離驗收。原始 113 學年度第 1 學期資料合計 1,700 筆；本次修訂沒有連線或寫入正式資料庫。

| Profile／來源 | 原列／選取 | 輸出筆數 | 人數合計 | 教育部經費 | 學校自籌經費 |
| --- | --- | ---: | ---: | ---: | ---: |
| higher-a／高教司 A | 67 | 134 | 13,023 | 244,999,844 | 0 |
| higher-non-a／高教資料庫非 A | 374 | 748 | 266,736 | 813,217,123 | 3,407,452,065 |
| technical-a／技職司 A | 73 | 146 | 12,493 | 0 | 0 |
| technical-non-a／技專資料庫非 A | 7,329 排除 1,876 A，5,453 明細加總 336 組 | 672 | 64,316 | 289,970,349 | 980,185,240 |

A 類最後 DATA_SOURCE 依體系為 HEDB／TVEDB。缺學期以明示 113/1 批次補入，缺金額 0 均記於 manifest；技專「校內住宿優惠」映射 D。原件與 normalized 逐 cell 驗證，alias 及補入欄例外明列，沒有修改原始 Excel。來源 manifest 的原件、輸出、SHA、sector、profile、period 由 runtime 驗證。

正式唯讀調查已確認全部 113 年 1,700 筆與上述來源組合相符；這是事前既有快照證據，安全彙總保留於本次封存 `formal-source-db-comparison-summary.json`。本次離線參照鍵是 146 校 synthetic keys 與 RPTMST1131，不能宣稱正式參照 lookup 已重演。

## SQL 驗收

新 `127.0.0.1:14382`／`IPWEB_SCHOOL1011_CORRECTION_20261006`。16 欄、型別、nullable、CP950、RPT_SEQ identity(1,1)、PK及五欄唯一約束依正式唯讀 schema，業務 key 仍由 shared SEQ_RPT 配置。schema／keys／refs 在驗收前後一致。

四個 profile 各完成 JSON、首次 Female CHECK 故障回滾、移除該測試 constraint 後成功重試，再同庫重複匯入由 unique constraint 拒絕。每次失敗 rows 與 SEQ 完全不變，identity 空號保留。另驗 synthetic 新 key 在前＋已存在 key 在後的整批回滾，以及 non-A profile 全 A 被排除後的 JSON 空 plan／SQL no-op。

最終 1,701 rows（1,700＋1 sentinel）、SEQ_RPT=1,701、identity last_value=4,259；沒有 reset／reseed。主 agent 以獨立原件 oracle 覆核全部 1,700 筆，並直接唯讀查隔離庫核實最終 1,701 筆。逐欄比較 JSON 15 欄及 SQL 16 欄，audit 時間在 process window 且每批一致，既存列／sentinel不變。

## 驗證與限制

- 新行為 56 個 .NET assertion RED＋1正控制、14 Python RED，先核可才 fill；歷史 remediation 不倒填。
- .NET 完整五專案 2,921 通過／1既有略過；Python 496 tests＋28 subtests＝524 通過。
- 真 Roslyn 33 types／7 bindings／427 calls，0 errors；Expected hash 鎖定。
- 本次只驗指定 113/1 四原件及合成故障案例，其他年度須明示批次及來源檢核。
- SQL 重複匯入政策為整批拒絕，沒有 upsert 或自動刪除／更新。裸 HEDB／TVEDB僅 JSON 相容，SQL 必須 current profile＋manifest；MOE 已拒絕。
- 校3維持 CLI_PENDING／舊匯入，未修改。

[Receipt](correction-acceptance-receipt.json)、[正式 schema 投影](formal-schema-projection-2026-10-06.json)、[契約修訂](correction-contract-2026-10-06.md)、[Behavior RED](correction-behavior-red-2026-10-06.md)、[C 覆核與舊斷言差異](correction-c-review-2026-10-06.md)、[D 計畫](correction-gate-d-plan-2026-10-06.md)。舊三來源 nonidentity／append 驗收僅為[歷史記錄](acceptance-2026-10-06.md)，不作現行語意。

[主 agent 獨立覆核](root-independent-correction-review.json)、[本次封存](evidence/correction-manifest.json)。
