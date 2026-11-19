# WI-06：FORM 主表、學校子表與進度查詢候選

本輪依使用者補正方向修正結構：舊有效 FORM 的重複是舊程式與 UK 不足造成的資料問題，不把重複視為合法表冊版本，也不增加 ID 對照表容納它。正式資料庫仍唯讀；本稿和 [候選 DDL](../../local-db/legacy-minimal-core-candidate.sql)只在固定隔離庫以交易暫時套用並 rollback，**不是正式升版**。

## 表冊主從關係

```mermaid
erDiagram
    SYS_B_PERIOD ||--o{ QA_OPENDATA_STAT_AUDIT_FORM : "PERIOD_KEY"
    QA_OPENDATA_STAT_AUDIT_FORM ||--o{ QA_OPENDATA_STAT_AUDIT_FORM_UNIVERSITY : "QA_OPENDATA_STAT_KEY"
    QA_OPENDATA_STAT_AUDIT_FORM ||--o{ QA_OPENDATA_STAT_AUDIT_RESULT : "QA_OPENDATA_STAT_KEY"
    SBRD_UNIVERSITY_MTL ||--o{ QA_OPENDATA_STAT_AUDIT_FORM_UNIVERSITY : "UNIVERSITY_KEY"
    SYS_B_PERIOD ||--o{ QA_OPENDATA_STAT_AUDIT_STAGE_WINDOW : "PERIOD_KEY"
```

圖中的線是**邏輯 UK 關係，不是實體 FK**。API 在同一 SQL 交易內驗證期別、FORM、學校、階段及版次；UK 單獨只保證不重複，不能保證引用存在。

| 資料表 | 責任 | 主業務鍵與新內容 | 為何不用既有表單獨承擔 |
| --- | --- | --- | --- |
| 既有 `QA_OPENDATA_STAT_AUDIT_FORM` | 一期、一階段、一張表冊的設定主列 | 有效列 UK `(PERIOD_KEY, SECTION, FORM_KEY)`；另以 `QA_OPENDATA_STAT_KEY` 識別精確列。候選加 `API_CONFIG_REVISION`、`CLOSED_AT_UTC`、`ROW_VERSION` | 舊 UK 把 `CHECK_STATUS` 算進去，會容許同一表冊在不同狀態各有有效列。Close 仍更新舊 FORM，不複製成新主表。 |
| 新候選 `QA_OPENDATA_STAT_AUDIT_FORM_UNIVERSITY` | FORM 底下某校是否適用及目前檢核狀態 | UK `(QA_OPENDATA_STAT_KEY, UNIVERSITY_KEY)`；`IS_APPLICABLE`、`CHECK_STATUS`、`DATA_REVISION`、`APPLICABILITY_GENERATION`、`RESPONSE_REVISION`、`CURRENT_RESULT_KEY`、`ROW_VERSION` | 未回報時 RESULT 沒有列；若預先塞 RESULT，舊清單會把 `AuditResult.Count>0` 當成已開始／已回報。此子表不是純 ID 對照，保存分母、待檢核及只重驗異動學校的事實。期別／階段從 FORM 讀，不在子表重複。 |
| 既有 `QA_OPENDATA_STAT_AUDIT_RESULT` | 回報資料；以 `QA_OPENDATA_STAT_KEY` 屬於 FORM | 舊鍵照用，新的目前回報由子表指標決定；歷次意見仍須獨立保存 | 舊站一條讀取路徑不過濾 `ACTIVE`；並行期直接往 RESULT 追加版本會被舊站重複顯示。歷史表仍待後續子輪實作與驗證。 |
| 新候選 `QA_OPENDATA_STAT_AUDIT_STAGE_WINDOW` | 該期第一、二階段的時間與提前結束政策 | UK `(PERIOD_KEY, SECTION)`；開啟、截止、提前結束及 `ROW_VERSION` | `SYS_B_PERIOD` 是跨模組共用的學年學期主檔；階段政策有獨立生命週期。 |

候選 DDL 僅包含上述兩張新增表及 FORM 加欄／UK；核章歷史、檔案墓碑、稽核、冪等、通知嘗試尚未納入此 SQL。現行 v5 隔離原型的 `verification_ext` 表及其 FK 仍在庫內；本候選自身 0 條 FK，**不能稱整個隔離庫已達 0 FK**。

## 重複資料的升版門檻

現行唯讀輪廓：FORM 886 列中 `QA_OPENDATA_STAT_KEY` 各異，但有效 `(PERIOD_KEY,SECTION,FORM_KEY)` 有 **2 組重複**；現行 UK 是 `(PERIOD_KEY,SECTION,FORM_KEY,CHECK_STATUS)`。故可區分「每列的識別鍵」與「每張有效表冊的業務唯一性」；只增加前者不能修正重複問題。

候選 DDL 使用 filtered UK：有效列 `(PERIOD_KEY,SECTION,FORM_KEY)` 必須唯一。隔離庫先以不同 `CHECK_STATUS` 造出舊 UK 容許的兩筆有效 FORM，再嘗試建新 UK，SQL Server 正確拒絕；回滾後以無重複資料套候選 DDL，同樣的第二筆新增被拒絕。**正式升版前要由資料單位補正兩組舊重複；不能在遷移程式中任選、覆蓋、刪掉或把它們塞進對照表。**如果補正尚未完成，FORM 主表的正式唯一性門檻不通過，受影響期別不得升格。

## 進度查詢如何避免逐校逐表查詢

查詢先用 FORM 的 `PERIOD_KEY`、`SECTION`、`ACTIVE` 找當期有效表冊，再以 `QA_OPENDATA_STAT_KEY` 連學校子表，只計 `IS_APPLICABLE=1` 的列，按 `UNIVERSITY_KEY` 一次 `GROUP BY` 求應檢核張數與已完成張數。最後從該期學校名冊 `LEFT JOIN` 彙總，讓零適用學校得到 `0/0` 並顯示「無需檢核」。候選本地探針暫以 `SBRD_UNIVERSITY_MTL` 的合成學校列當名冊；**歷史期別的正式學校範圍尚需證明，不能直接拿目前在學校名冊充當所有舊期別名冊**。

候選 SQL 的重點是單次聚合、避免每校每表的 N+1 查詢。FORM 的有效業務 UK 以 `(PERIOD_KEY,SECTION)` 為索引前綴，包含精確表冊鍵；子表的唯一索引 `(QA_OPENDATA_STAT_KEY,UNIVERSITY_KEY)` 同時涵蓋 `IS_APPLICABLE` 與 `CHECK_STATUS`，用一個索引支援唯一性及進度連接，避免再建近乎重複的進度索引。隔離庫以 10 張表冊 × 150 校、另 1 校零適用測得 150 校各有分母 10、零適用校 `0/0`；只讓其中一校完成一張時，僅該校已完成數變成 1。另一個兩校情境只更新異動學校的 `DATA_REVISION` 與待檢核狀態，另一校維持完成。

本地短時查詢的耗時會受建表、快取與容器負載影響，多次執行有明顯波動；**這不是正式效能 SLO 或正式資料量驗收**。後續需用帶資料的隔離快照或核准樣本查執行計畫、logical reads、索引選擇與併發讀寫。進度「綠色」仍須有效核章上傳的證據；本輪只有表冊計數，不能以舊 `HAVE_FILE=Y` 直接算綠色。

## 驗證範圍與後續

[探針](../../local-db/legacy-minimal-core-probe.py)固定連 `VerificationLegacyEnhanced` v5，確認來源 marker 與 schema 指紋後，分別驗證舊重複阻擋、候選 DDL、兩階段期程、FORM 與學校子表 UK、僅異動學校重驗、10×150 進度與零適用；[執行紀錄](checks.json)保存腳本雜湊與結果。全部在交易內執行後 rollback。重驗 v5 指紋不變，現行資料庫 `NOT_ACCESSED`，HTTP `NOT_RUN`。新 schema 尚未帶歷史資料升版，也未改接目前 API 所用 Repository。

下一步在同一 WI-06：補齊 RESULT 歷史、核章／檔案版本與稽核的最小表設計，為資料單位補正後的帶資料升版定明確阻擋；再移除 v5 純 ID Binding 與 FK，接現行 HTTP 讀寫路徑。不能用本輪 150 校合成案例宣稱正式報表效能或整體遷移完成。
