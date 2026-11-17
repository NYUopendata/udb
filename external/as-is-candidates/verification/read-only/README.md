# WI-01 現行來源唯讀擷取

status: PARTIAL；round: `WI-01-0007`。來源為 legacy `slnOpenInfo/Web.config` 的 `IP_Conn`，與 IPEntities 同為 `IP_114_PRODUCTION`；Release／Debug transform 未另行覆寫連線。已以 DB_NAME 實際核對連線目標。這證明本次讀取的來源，不單憑 repository 設定宣告現行部署已由維護方確認。

依使用者裁定，現行資料庫只執行唯讀查詢。本輪 **328 個 SELECT，327 個成功、1 個權限拒絕；現行 DB 寫入為 0，個人資料明細匯出為 0**。查詢結果在 [snapshot.json](snapshot.json)，執行時間、資料來源、查詢雜湊及失敗紀錄均在其中。查詢是各自執行，不是交易一致的全庫快照。

## Schema 比對成果

- 已找到並擷取 29 張表及 2 個 View。對 29 張表比對欄位存在性、型別、長度、NULL、IDENTITY 與 PK 欄位／順序，與既有 SSDL 模型無差異。
- **無差異只涵蓋上述欄位與 PK**。現行 DB 有 28 個非 PK 的 unique constraint，原本 container 模型庫未建立這些約束；不能將兩個庫稱為完整等價。
- 本範圍 catalog 顯示未設定 FK 與 table trigger。範圍限這 31 個物件，且 DB VIEW DEFINITION 權限已確認；不推定整個資料庫或外部工作沒有約束／副作用。
- 兩個 View 的現行定義已讀取並保存雜湊；完整 definition 留在本機私有證據中。既有 ERD SQL 可供逐行比對，不能只由欄位相同推定 View 語意相同。
- catalog 找到 10 個 referencing 對象，其中包含本來的 2 個 View，以及額外 Qa 統計 View、共用 Ulist View 與 `SYS_B_NOTICE_READ` procedure。此輪只列依賴，不宣稱已完成其遞移分析或動態 SQL／全部外部寫入者清冊。

幾個直接影響遷移的實際唯一約束：

| 表 | 非 PK 唯一欄位組合 | 意義 |
|---|---|---|
| QA_OPENDATA_STAT_AUDIT_FORM | PERIOD_KEY、SECTION、FORM_KEY、CHECK_STATUS | 同期／階段／表冊可因 CHECK_STATUS 不同而多筆，與新資源身分的設計須分開。 |
| QA_OPENDATA_STAT_AUDIT_RESULT | AUDIT_RESULT_KEY、AUDIT_RESULT_SERIAL_KEY、QA_OPENDATA_STAT_KEY、ERROR_ID | 不是「學校＋表冊」唯一，不能據此假定符合 M01 的當次有效回報。 |
| QA_OPENDATA_STAT_AUDIT_SIGNATURE | PERIOD_KEY、UNIVERSITY_KEY、SECTION | SECTION 的 NULL 與歷史階段映射仍須處理。 |
| SYS_B_FILE | DATA_KEY、FILE_ID、FILE_NAME、FILE_PATH | 不證明核章版本有效，也不證明實體檔案存在。 |

## 去識別化資料剖析

下列統計涵蓋本次來源的歷史資料；除總筆數／NULL 統計外，重複及 orphan 查詢條件均在 SQL 中明列 ACTIVE='Y'。不是只看目前作業期程，不推定每一筆都是現行業務錯誤。

| 項目 | 本次結果 | 處置邊界 |
|---|---:|---|
| FORM 總筆數 | 886 | 全部 ACTIVE=Y；First 565、Second 321。 |
| FORM 的期別＋階段＋表冊重複群組 | 2 組，多出 2 筆 | 舊 UK 包含 CHECK_STATUS，須保存舊識別並處理歷史映射。 |
| RESULT 總筆數 | 69,230 | 全部 ACTIVE=Y；不代表皆為當期。 |
| RESULT 學校＋表冊重複群組 | 893 組，多出 2,423 筆 | 此統計包含 NULL 學校鍵的分組；不直接做去重或選一筆覆蓋。 |
| RESULT UNIVERSITY_KEY 為 NULL | 2,208 | 不能用目前操作者學校自行回填。 |
| RESULT 找不到 FORM | 10 | 不刪除、不截短鍵，交給歷史映射／資料單位處理。 |
| RESULT 找不到學校 | 2,218 | 包含前述 NULL 鍵；不能與 2,208 相加視為不同資料。 |
| RESULT 表冊鍵超過 FORM 模型寬度 | 0 | 查詢以 nvarchar(12) 的 24 bytes 為界。 |
| SIGNATURE 總筆數／SECTION 為 NULL | 1,251／929 | 不自行推斷 NULL 等於 First；保留 Q08 歷史映射缺口。 |
| SIGNATURE 缺 period | 0 | 只驗證 DB 關聯存在。 |
| HAVE_FILE=Y 卻無 SYS_B_FILE metadata 的 SIGNATURE | 9 | 未查實體檔案，不宣告檔案遺失；不得自動更改核章完成狀態。 |
| 進度 View 當次總列數／剩餘數為負的列數 | 145／0 | 不表示所有歷史情境無計數風險；前輪合成資料重現 O05 的證據仍有效。 |

資料修正仍依使用者先前裁定另行處理。本輪只讀取與記錄，未修正現行資料，也未將真實資料列載入 container。新 API 規則與舊歷史缺口分開，不因發現舊異常而放寬 M01–M20。

## 唯一失敗查詢與剩餘門檻

查詢 `msdb.dbo.sysjobs`／`sysjobsteps` 的關聯 job 被拒絕，錯誤碼 **229**。記錄為 QUERY_FAILED，沒有把結果當成空清冊。此為 WI-01-0007 的歷史事實。WI-01-0012 已依[使用者範圍確認](../review/05-review-decisions.md#scope-2026-11-18)取消這項要求及查詢，不再要求維護者代查，也不作為阻擋。新的擷取以 NOT_APPLICABLE_USER_CONFIRMED 記錄，不能解讀為查詢結果零筆。

最新交付與剩餘項目見[審查入口](../baseline/review-readiness.md)。額外 referencing 語意已於後續輪次分類；剩餘限既有來源版本、受控輸出及複核，不追查推測的額外外部寫入者。資料單位的歷史映射另依原定切片處理。WI-01 尚未結案，正式 API／UI 驗收仍 NOT_RUN。

## 重現與保護範圍

```sh
# 先驗證唯讀查詢與合成資料預期；只在專用本地container開交易，最後rollback。
python3 external/as-is-candidates/verification/read-only/verify_capture.py
# 本地模型庫的唯讀擷取，輸出與live分開。
python3 external/as-is-candidates/verification/read-only/capture.py --source local-reference --output /tmp/verification-read-only-local.json
# 已授權來源：只送出內建SELECT。新輪次請指定新的輸出檔，保留既有證據。
python3 external/as-is-candidates/verification/read-only/capture.py --source legacy --output /tmp/verification-read-only-live.json
```

[capture.py](capture.py) 不接受任意 SQL 或 connection string；來源名稱固定，連線設定變更會拒絕查詢。禁止 mutation、SELECT INTO、多語句及任意 procedure 執行。帳密只從既有設定讀入，不寫入產物或回報。

[18 項本地驗證](checks.json) 使用獨立指定的重複／孤兒／超長鍵預期值，測試查詢判準、禁止寫入語句及禁止 SQL Agent 查詢；新的一般擷取執行 327 個 SELECT，狀態聚合另為 12 個 SELECT；fixture 只在已確認隔離的 container 交易中建立，結束後為空。這些測試沒有連到現行 DB，與 live SELECT 證據分開。

完整 catalog definitions 留於 `~/.local/state/udb/verification-migration/read-only/` 的 0600 檔案，確切路徑與雜湊見 snapshot 的 private_metadata_capture。版控內 definition 僅存雜湊與長度，避免將可能含敏感常數的模組文字複製到 repository；沒有個人資料列。私有檔案可供本機授權審查，缺少它時不可假稱已審完 definition 語意。
