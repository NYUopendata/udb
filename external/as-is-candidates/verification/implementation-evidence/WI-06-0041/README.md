# 建立表冊的既有稽核限制修正

WI-06 子成果，尚未完成 CreateAsync／POST 建立入口。固定隔離庫 VerificationLegacyConsolidated，正式資料庫未存取。

既有 form-audit-1 的 CHECK 要求每筆現代稽核都有 CLOSE_REASON、BEFORE_VERSION、REQUEST_ID，無法表示建立表冊。建立沒有異動前版本或關閉原因，且既有建立 API 契約的 requestId 可省略；不能填假的零版本或假原因來通過限制。

本輪 form-create-audit-1 只調整 FORM_LOG 的 CK_QA_FORM_LOG_ACTOR，沒有增加表或欄位：

- 沿用 TRX_MODE='Add' 表示建立：serial=1、Processing、完整資源／排序／時間快照與主體、AFTER_VERSION、發生時間；BEFORE_VERSION、CLOSE_REASON 必須 NULL；REQUEST_ID 可選。
- 其他現代異動仍要求 request、非空原因、互異的前後版本。
- 全部新增稽核欄位皆 NULL 的 legacy 歷史列仍可保留，不能據此推論歷史主體或版本。
- CLOSE_REASON 繼續只承載關閉原因，未改名為泛用容器，也不拿來存 catalogue revision。

原 form-audit.sql／form-config.sql 保持原雜湊。新增 upgrade 沿用 transaction-owned migration applock；限制變更、feature hash、schema fingerprint 同交易；WITH CHECK 驗證現存列。base verifier 偵測新 feature 腳本漂移。回退採交易失敗回滾，沒有會刪除新寫入的自動 down。

## 驗證證據

- `python3 external/as-is-candidates/verification/implementation-evidence/WI-06-0041/schema-probe.py` exit 0，輸出 checks.json：舊限制拒絕合法建立快照（有效 RED）、暫套限制後可寫入、注入升版失敗後指紋回復、套用與重複套用、requestId 可選、缺少前版本與原因的更新仍拒絕。資料全為合成且交易回滾。
- schema-probe.py 是本次升版前基線的單次探針，已套 feature 時明確拒絕重跑；目前重驗用 upgrade.py 與 base verify，不自動降版。
- `dotnet build src/verification/Verification.Sql.slnx --no-restore -m:1 --verbosity quiet` exit 0，見 build.log。
- `python3 src/verification/tools/run_consolidated_sql_tests.py` exit 0，見 sql.log。涵蓋既有 Close 主表／稽核一致、HTTP 同請求並行重送、注入稽核失敗回滾、撤權拒絕重播及序號隔離情境；合成資料精確清理，完整 schema 檢查通過。
- 本輪僅 SQL／Python 變更，C# 未改；CSR／CTR 本輪 NOT_RUN，沿用 WI-06-0040 未變更 C# 範圍的證據，不宣稱新掃描。

仍為 31 表、0 FK。升版後指紋見 checks.json。未修改或刪除既有測試原碼。

## 後續

接入原子取號、目錄與階段交易內驗證、FORM 新增與 LOG 快照同交易，實作按主體及期程定位的建立冪等回執。還須驗證 POST 正式入口、故障原子性與獨立複核；本輪不代表 WI-06 驗收。
