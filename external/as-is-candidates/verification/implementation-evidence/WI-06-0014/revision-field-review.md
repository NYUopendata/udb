# WI-06：FORM 版本欄位收斂

使用者詢問 `API_CONFIG_REVISION` 的用途。前輪 [V1 候選](../../local-db/legacy-minimal-core-candidate.sql)曾把它加在既有 `QA_OPENDATA_STAT_AUDIT_FORM`，原意是記新 API 對表冊設定的修改次數。查核後沒有獨立需求支持這個欄位，因此 [V2 候選](../../local-db/legacy-minimal-core-candidate-v2.sql)已移除；V1 保留為原輪歷史證據，不覆寫。

| 現有／候選欄位 | 已查明用途 | 設計判斷 |
| --- | --- | --- |
| `QA_OPENDATA_STAT_SERIAL_KEY` | 舊 ViewModel 標作「資料修改次數」，屬既有 FORM 列。舊 `Close` 路徑只改 `CHECK_STATUS`，沒有遞增它。 | 沿用為舊資料欄及舊相容顯示；目前不能當作所有寫入者可靠的 ETag。新 API 若要修改此欄，須在交易內明確定義遞增與舊站並行處理。 |
| 新 `ROW_VERSION` | SQL Server 在 FORM 列更新時自動改變二進位版本。 | 候選作為並行寫入偵測與 API ETag 的依據；寫入時 `WHERE ROW_VERSION=@expected`，影響列數為 0 回版本衝突。它只辨識列版本，不表達業務修改次數，也不代表來源資料版本。 |
| 已移除 `API_CONFIG_REVISION` | 曾預定作新 API 設定版次，但沒有獨立於上述兩者的業務生命週期或驗收條件。 | **不新增**，避免同一 FORM 有三種容易分歧的版本數。 |
| 新 `CLOSED_AT_UTC` | 記新 API 提前 Close 的實際時間。 | 保留；舊歷史列若為 NULL，不推測 Close 時間。 |

[V2 隔離探針](../../local-db/legacy-minimal-core-probe-v2.py)在固定 `VerificationLegacyEnhanced` v5 容器內交易暫套候選 DDL，以舊式 `UPDATE CHECK_STATUS='Finished'` 修改一筆 FORM：`ROW_VERSION` 改變、舊 `QA_OPENDATA_STAT_SERIAL_KEY` 仍為 1，且 `API_CONFIG_REVISION` 欄位不存在。原有有效業務 UK、FORM 子表、10×150 進度情境與交易回滾也重跑成功；[結果及腳本雜湊](checks.json)保存為本輪證據。現行資料庫未寫入，HTTP API／EF6 全路徑驗收未執行。

此修正不處理資料單位補正、正式加 UK、核章歷史及現行 HTTP Repository 接線。V1 的 SQL 和 HTML 是歷史設計快照；後續實作以 V2 作候選，且須先完成正式資料鍵衝突與部署目標審核。
