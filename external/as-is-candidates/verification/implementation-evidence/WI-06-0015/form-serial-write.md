# WI-06：沿用 FORM 修改次數並修正新 API 寫入規則

使用者補正：「舊程式不一定遞增是過去的事，你可以在本次修好」。因此不把舊站缺陷當作新 API 的規格。前輪移除 `API_CONFIG_REVISION` 的決定維持；新 API 修改既有 FORM 時應遞增 `QA_OPENDATA_STAT_SERIAL_KEY`。這是既有欄位，**不增加資料表或重複的設定版次欄**。

## 欄位責任與交易規則

| 欄位 | 責任 |
| --- | --- |
| `QA_OPENDATA_STAT_SERIAL_KEY` | FORM 的業務修改次數；新建列沿用初始值 1，往後每次實際修改 FORM 設定或狀態加 1。相同值的無效更新不加；達 `int` 上限時明確失敗，不環繞。 |
| `ROW_VERSION` | SQL Server 自動變更的並行寫入 token；API 更新使用預期值比對，避免覆蓋其他寫入者。舊站即使沒有遞增 serial，它的 UPDATE 仍會改變 rowversion。 |

[候選參數化 UPDATE](../../local-db/legacy-form-serial-write.sql)將狀態、備註、舊稽核欄與 `SERIAL_KEY+1` 放在**同一列、同一 SQL 更新**；以 FORM 精確鍵、預期 `ROW_VERSION`、有效列和未達上限作前置條件。影響列數為 0 時，呼叫端須在交易內重新讀取並區分版本衝突、無變更、已停用或上限，不能直接宣稱成功或重試覆寫。FORM 新增、Close、重新開啟及其他設定更新接線時均應遵守同一規則；子表內單一學校檢核或來源重驗不改 FORM 設定，仍使用其各自版本。稽核與冪等回執須與 FORM 更新同交易提交。

[隔離探針](../../local-db/legacy-form-serial-probe.py)在固定 v5 SQL Server 容器以交易暫套 V2 FORM 候選及合成資料，驗證兩次新式更新各加 1 且 rowversion 改變；舊 etag 被拒絕；舊式只改備註但不加 serial 的寫入也使新式舊 etag 失效；相同內容與上限更新不加 1。全部 rollback 並確認 v5 指紋恢復。[檢查結果與雜湊](checks.json)記錄實際命令及限制。現行庫未連線寫入。

**尚未完成：**現行 HTTP 的 FORM 設定寫入仍連到隔離原型，這份 SQL 是下一步接線的寫入契約，不能宣稱正式 API 已修好。舊站並行期間仍可能有不加 serial 的寫入，故 serial 不可單獨作 ETag；正式切換須把所有新 API FORM 寫入接到此規則，並驗證舊站並行衝突、稽核、重送與資料補正。其後才可把本輪子成果升格為實作驗收。WI-06 保持 PARTIAL。
