# 學術專長審查 CLI 契約（W08）

依 D07–D09、D14–D16 與 AC16。命令入口為 `ulist expertise-review`。W08a 實作 prepare／run／status，W08b 接入 export，W11k 接入 import-python report／commit 及歷史 status／export；正式承接仍須另驗。

| 命令 | 參數與結果 |
|---|---|
| prepare | 必填 `--year`、`--section`、`--source`、`--batch`、`--expected-count`、`--actor`、`--connection-env`。batch 為逗號分隔明確批次，去重後核對；回傳 RUN_ID、RUN_KEY、實際方法／模型及案例、job 摘要。 |
| run | 必填 `--run-key`、`--actor`、`--artifact-dir`、`--connection-env`；選填 `--retry-unknown <confirmation.json>`。artifact-dir 須為已存在、無符號連結的絕對目錄，沿用既有收據安全檢查。使用 RUN 快照，回傳終態及案例／job 計數；不重載部署設定。 |
| status | 必填 `--run-key`、`--connection-env`。唯讀回傳狀態、凍結設定、Cases／CompletedCases、DecisionJobs／RemarkJobs／SuccessfulJobs、Attempts、UnknownCostAttempts、KnownCosts（依幣別）。不取得執行鎖，不呼叫 API。 |
| export | 必填 `--run-key`、`--connection-env`；選填 `--output <review.xlsx>` 與無值開關 `--overwrite`。預設檔名「自動化學術專長審查結果.xlsx」，明示覆寫才備份後發布；零 HTTP，只提供內部 review 格式。 |
| import-python report | 必填 `--artifact-dir`、`--manifest`、`--connection-env`；manifest 為受控 artifact 目錄內相對路徑。回傳 Status=Reported 及 Report（含 ManifestHash、ReportHash、Eligible、Exceptions）；零 HTTP、零寫入。 |
| import-python commit | 必填上述三參數及 `--manifest-hash`、`--report-hash`、`--actor`；兩個 hash 使用 report 結果，須為 64 位小寫 SHA256。回傳 Status=Imported 及 Receipt，Imported 為累計、Added 為本次、Imported + Exceptions = Total；零 HTTP，只寫 AI 表。 |

部署設定沿用 `ULIST_REVIEW_SETTINGS_FILE` 或程式目錄 `config/expertise-review.json`。準則包使用 `ULIST_REVIEW_RULES_FILE` 或 `config/expertise-review-rules.json`，格式為既有 ReviewRules schemaVersion 1。缺檔、無效／重複／未知欄位拒絕；不得猜模型或準則。API 金鑰讀 `OPENAI_API_KEY`，不接受命令列密鑰。非空未完成 RUN 缺金鑰須在寫 Started 前拒絕。

`--run-key` 為 prepare 回傳的 64 位小寫 SHA256；actor 沿用既有 12 個 UTF-16 單位容量。禁止四個分類／備註方法／模型開關、學期與預算開關；未知、重複、缺值參數均拒絕。未知重試確認檔為陣列，每項含 attempt（job 的 resultId／stage／optionCode 及 number）、reason、acknowledgePossibleDuplicateCost；確認不能沿用到下一次 Unknown。

| 退出碼 | 意義 |
|---|---|
| 0 | prepare／status／export 成功、run Completed、import-python 無例外或 help。 |
| 2 | run Partial，或 import-python report／commit 有例外。 |
| 3 | InvalidArguments、ConfigurationUnavailable 或 LegacyRunNotExecutable；不回顯輸入原文。 |
| 4 | OperationFailed、run Failed 或 CommitOutcomeUnknown；不可由失敗推論未提交。 |
| 5 | ReportPending：報表未發布；原檔保留，可重建。 |
| 6 | RunBusy、RunLeaseLost、ReviewConflict 或 ExportExists。 |
| 130 | Cancelled；已發出呼叫仍先保存可取得的證據。 |

非 help stdout 僅一份 JSON，屬性沿用 CLI 的 PascalCase。prepare／status 為同一摘要結構；run 另含 Result 計數及 Settings，狀態列舉輸出文字。stderr 僅穩定診斷，不含原文、連線字串、金鑰或原始例外。費用未具報價時為未知；KnownCosts 不代表完整帳單，不新增自動預算停止。

W08c 以獨立 CLI 程序、隔離 SQL 與本機合成 TLS 服務驗證非空 RUN：完成後續跑零 HTTP；Ctrl+C／強制終止後 Unknown 不自動重送，明示確認才新增 attempt；回應落檔後中斷可恢復且不重送分類。401／403 結束為 Failed（4），429／503 新增 attempt 後完成（0），拒答／無效回應保持 Partial（2）。不信任憑證時不能進入應用 HTTP；關閉憑證驗證的負向控制確實失敗。此證據不涵蓋真實供應商、Windows、正式批次或全量驗收。

歷史 RUN 的 status 額外標示 Origin=LegacyPython、ManifestCases 與 Exceptions；Cases 是已承接數，CompletedCases 另按分類／備註狀態計算。原始重試歷程缺失，Attempts、EstimatedCost 為 null，KnownCosts 為空；UnknownCostCases 與 CostStatus=Incomplete 明列，不能把資料庫零 ATTEMPT 解讀為零費用。缺備註設定時 Settings.Remarks／RemarkJobs 為 null，不猜模型或 job 數。

歷史 status／export 只讀保存的快照，不依賴原 artifact、部署設定或 API 金鑰。export 使用原生凍結姓名、學校、單位及原文，保留歷史備註，標示歷史來源；匯入時已過期者標黃並列原因，不宣稱是現行建議。run 遇到歷史 RUN 回 LegacyRunNotExecutable（3），不能重新派工。report 後檔案／目標變更回 ReviewConflict（6）；提交不明回 CommitOutcomeUnknown（4）及 RunKey，須先查核再重送。
