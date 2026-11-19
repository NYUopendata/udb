# FORM 設定必要欄位增強

本輪在固定 VerificationLegacyConsolidated 套用 form-config-1，維持 31 張表、0 個外鍵；只增強既有 FORM 與 FORM_LOG，沒有新增 ID 對照表。

| 欄位 | 用途與必要性 |
|---|---|
| RESOURCE_ID varchar(63) | 容納建立 API 允許呼叫端指定的資源 ID；與 12 字元舊主鍵不同，不是重複版本欄位。FORM 為 NOT NULL、二進位 collation、格式 CHECK；UK `(PERIOD_KEY,RESOURCE_ID)` 包含停用列，防止歷史名稱被重用。 |
| DISPLAY_ORDER int nullable | 本期表冊排序；不能使用跨期共用目錄的 REPORT_SEQ。未知歷史值保留 NULL。 |
| CREATED_AT_UTC datetime2(7) nullable | 設定建立時間。舊列未知保留 NULL；新列預設 SQL UTC，新 API 後續須同交易明確保存。 |
| UPDATED_AT_UTC datetime2(7) nullable | 設定更新時間。舊列未知保留 NULL；新增預設 SQL UTC，往後每次變更仍須由寫入流程更新，DEFAULT 不會自動追蹤 UPDATE。 |

FORM_LOG 增加同名可空欄位，供歷史回應保存設定快照；不猜造未知歷史排序或時間。舊主鍵、serial、有效業務 UK 均保留。

既有 FORM／LOG 的 RESOURCE_ID 由原 QA_OPENDATA_STAT_KEY 按前輪 UTF-16LE 規則產生，保持舊 API 候選名稱；新 FORM 在未指定 RESOURCE_ID 時用 32 字元 GUID 預設值，支援舊寫入者不提供新欄位。新 API 可明確提供合法 63 字元 ID；UK 防止碰撞，未截短舊主鍵或用客戶端 ID 塞入舊鍵。

## 升版與驗證

legacy-form-config-upgrade.py 要求既有 form-audit feature，使用相同 transaction-owned migration applock。DDL、資料回填、feature digest 與 schema fingerprint 同交易提交；重複執行先核對現有 schema／腳本雜湊再回 ALREADY_APPLIED。base verifier 已辨識 form-config digest；沒有自動修復漂移或破壞性 down。

執行 `python3 /tmp/wi0638-probe.py`（原樣保存 schema-probe.py）驗證：

- 暫套升版後，合成舊列名稱不變，未知時間／排序仍 NULL、serial 不變；新 LOG 欄位可保存快照。
- 注入 THROW 51038 並回滾後，schema fingerprint 回復升版前值。
- 正式套用到隔離庫成功，再次套用 ALREADY_APPLIED。
- 63 字元資源 ID／排序可保存，新列時間有預設值；同一期重複資源 ID 由 UK 拒絕，非法格式由 CHECK 拒絕。

結果及前後指紋見 checks.json。schema-probe.py 是此次前 feature 基線的升版探針，**不得在已套用 feature 後直接重跑或自動降版**；目前重驗使用 `python3 external/as-is-candidates/verification/local-db/legacy-form-config-upgrade.py` 與 base verify。首次探針的稽核必填欄位問題及原碼見 ../test-problem-sources/WI-06-0038/README.md。

`dotnet build src/verification/Verification.Sql.slnx --no-restore -m:1 --verbosity quiet`、`python3 src/verification/tools/run_consolidated_sql_tests.py` 均 exit 0，見 build.log、sql.log；後者清理及完整 schema verify 通過。兩個 Python 模組 py_compile 通過。本輪沒有 C# 變更，未重跑 CSR/CTR；沿用前輪未變更範圍的結果，不宣稱新掃描。

## 接線尚未完成

本輪交付隔離 schema feature；現有 .NET reader 仍以舊鍵編碼查詢、Close writer 尚未填寫新增快照欄位，因此不能宣稱客戶端 63 字元 ID 已可經 API 使用。下一輪將讀取、Close 及 LOG 回應重播接到 RESOURCE_ID／排序／時間，再進行 Create 交易。正式庫唯讀、帶真實資料升版與獨立複核尚未驗收。WI-06 PARTIAL。
