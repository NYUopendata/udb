# 共用報表遷移 SOP 變更紀錄

## 2.1.0 / 2026-11-03

- 每張表預設收集並輸出可定位的錯誤及警告原列；零筆不產生空白錯誤資料檔，無法定位的批次錯誤另行記錄。
- 將 Legacy 負值檢核、診斷與完整錯誤列交付列為逐表 migration 必備等價性檢查。
- 明確區分警告後繼續、略過與整批拒絕，要求依實際呼叫及解析／四捨五入順序保存既有行為。
- 加入診斷傳遞、來源原列追溯、邊界測試及最終錯誤資料產物驗收；缺證不得標記完成。

## 2.0.0 / 2026-10-05

- 共用流程收斂為契約、骨架與測試基準、實作與架構驗證、資料驗收及交付，適用於各類報表遷移。
- 移除主文中的對話及執行指示、重複規則、個案歷史與特定系列範例；文件版本紀錄集中於本檔。
- 重複匯入結果依各表契約判定；連續驗收不得清空或重設，identity 空號與業務序號交易規則分開處理。
- 保留既有架構驗證章節錨點，維持既有文件連結。

## 1.20.0 / 2026-10-03

- 更正 RPT_SEQ 與 SYS_SEQ 職責：IDENTITY 由資料庫產生，不從業務 key 推算。
- 加入獨立 identity oracle、兩輪舊列保持、回滾容許 identity gap，以及離線 schema 假設不得冒充正式 metadata 的驗收守則。

## 1.19.1 / 2026-10-03

- 精準附加Behavior RED證據gate：build／discovery成功、指定tests實際執行、完整log／TRX、逐項assertion原因review後才fill；generic失敗不得升格RED。
- 原歷史缺證與隔離stub補救驗證分欄保存，不以事後mutation或green改写歷史test-first。此修訂以本分支1.19.0為基線，未引入其他分支identity改動。

## 1.18.0 / 2026-10-01

- 加入使用者授權模擬reference的建置設定邊界與正式SQL新庫重播、actualkeys／numeric驗收條件；禁止把模擬簽核當正式對照驗收。
- 補充Excel numeric文字表示的binary equality驗證；identifier/文字不得放寬，不使用容差改寫來源。

## 1.17.0 / 2026-10-01

- 在實作填充完成後、完整 green／acceptance 前加入 Roslyn 架構掃描與設計符合性 gate，必要工作流程調整為 25 步。
- 定義預期／實際節點、七階段泛型接線、職責／依賴／效果、額外擴充與維護性檢查及差異證據。
- 以核准設計與擴充必要性判定漂移；不以 static／可見性單獨判錯，允許有證據的設計限制或壞味道提出變更並先完成 review。
- 加入 gate 判定、影響架構時重跑、每張 sheet 完成條件及已知錯誤；同步 Seed 專用 SOP 引用，釐清 direct stage 與核准 adapter 過渡模式。

## 1.16.0 / 2026-06-05

- 在 `必要工作流程` 收尾階段補上 review 作業過程整理。
- 新增結束前重新確認 / 補充條件式高風險守則、注意事項與已知錯誤的要求。
- 補上 closeout 階段若仍有異常時必須啟動或更新 COE 的明確步驟與連結。

## 1.15.0 / 2026-06-05

- 將 `migration-sop.md` 主文改為繁體中文。
- 將原本內嵌於主文的 changelog 明細移出為獨立檔案。
- 主文 metadata 僅保留 changelog 檔案連結，不再內嵌版本明細。

## 1.14.0 / 2026-06-03

- 將近期 student slice 萃取出的五類高風險條件式 guardrail 正式提升到共用 SOP，並要求每張 slice 必須逐條標記 `apply` 或 `skip`。

## 1.13.0 / 2026-05-26

- 將 handoff / checklist / next-migration 確認移入明確的 SOP session-start 順序。

## 1.12.0 / 2026-05-26

- 在正式 commit 與 handoff 之前，新增明確的 closeout 步驟，要求先更新 active migration checklist。

## 1.11.0 / 2026-05-26

- 將最後的 closeout 拆成明確的 commit 與 handoff 兩步，再進入下一張 sheet。

## 1.10.0 / 2026-05-21

- 文件目錄改名為 `shared-workbook-normalization/`，並將 accounting 保留為第一階段 rollout 的實證案例，而非唯一適用範圍。

## 1.9.0 / 2026-05-21

- 將已實作的 shared acceptance DB bootstrap renderer 定位為標準 MSSQL container bootstrap 路徑。

## 1.8.0 / 2026-05-20

- 納入 shared acceptance DB bootstrap 治理、dependency inventory、source fixture evidence tier，以及來自 school17 pilot 的 bootstrap completeness gate。

## 1.7.0 / 2026-05-20

- 釐清本文是適用於所有系列的 shared CLI report-migration SOP；accounting 只是第一個 reference rollout 與目前最具體的 board。

## 1.6.0 / 2026-04-27

- 新增 `Infrastructure.Seed.DataPipeline` adapter-mode policy，以及 legacy pipeline / test removal gate。

## 1.5.0 / 2026-04-27

- 補充 shared-table source profile 的治理：同一 importer command 可依 contract 宣告的 profile 切換 default 與 special row expansion，同時維持 shared persistence boundary。

## 1.4.0 / 2026-04-27

- 新增 Python preprocessor 的 normalized filename policy 與 data-row preservation / declared-transform gate。

## 1.3.0 / 2026-04-27

- 釐清 cross-repo primitive model governance 由 `kernal` 負責；同步強化 importer SOP 對 schema type / length 驗證與 checklist 同步的要求。

## 1.2.0 / 2026-04-24

- 補記 cash-flow baseline 已提升到完整 normalized-corpus MSSQL acceptance evidence，不再只是 smoke-level acceptance。

## 1.1.0 / 2026-04-24

- 釐清所有 CLI report import command 都必須消費 accounting Excel preprocessor 產生的 normalized workbook。

## 1.0.0 / 2026-04-23

- 首次整理 cash-flow migration session 中累積的 migration strategy、required workflow、caution 與 known mistake。

2026-10-01 實際套用：境外生修正commit `392ab8e8b7debefb44f0cf9ba3912a56593f196f`，架構gate、561 CLI／39 Python／488766筆與113 buckets三方驗收通過；review、schema、checklist、worklog、handoff已補齊。root legacy hook Linux範圍限制保存COE，未宣稱legacy full-solution或remote CI green。

## 1.19.0 / 2026-10-01

學生role重審實證同表第二profile PK碰撞、部分school seed coverage、schema nullable model及SQLCMD錯庫風險；補同表兩輪/rollback、完整snapshotcoverage、三方nullable與DB_NAME gate。重申oracle nullable省略限定與先contract/red修correctness，不放寬business值政策。
