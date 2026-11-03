# 教20-1 正式 Unicode schema 草案（未執行）

使用者2026-11-02裁定來源原字保留；正式目標 `dbo.sird_regular_teacher_teaching_hours_greater_then_rules.department_name` 仍為 `varchar(150) COLLATE Chinese_Taiwan_Stroke_CI_AS`。本輪正式僅SELECT擷取必要快照，沒有正式DDL、DML、發布或正式匯入。CLI會拒絕不相容schema，不替操作者變更資料庫。

## 候選變更與前提

- 只擬把系名改為 `nvarchar(150)` 並維持現有collation。原14欄中的其餘型別／順序／nullability、PK、identity(1,1)不變；唯一鍵欄位順序維持 `serial_number,period_key,data_source,university_key,isced_id,department_name,class,reasons`。宣告鍵最大bytes由234變成384，仍須由正式SQL版本及索引設定實際核查。
- Unicode原collation可區分U+F9BE與U+6599；本輪沿教20原契約保留既存八列，新增來源原字八列。**不修復既存字形，不把教21的48筆修復方案移植到此表。** 如另案決定合併或修復既存，須另訂契約及資料處理，不能暗中改runtime同值判定。
- 必須保全正式既存identity、ACTIVE、稽核及校鍵；舊0007校鍵408列與1085的52列不得順便替換。正式快照56,792列與本輪舊摘要10項一致，僅代表擷取時狀態，上線前須重新鎖定與驗證。
- 兩個直接依賴view已取回定義：系所 `OPENDATA_T_SIRD_ACTUAL_TEACHING_MORE_THAN_BASIC_TEACH_HOURS_REPORT_VIEW` 與校級 `OPENDATA_T_SIRD_UNIVERSITY_ACTUAL_TEACHING_MORE_THAN_BASIC_TEACH_HOURS_REPORT_VIEW`。系所view直接投影系名，Unicode修改會影響ISCED_NAME metadata與下游契約；校級view亦共用raw。正式DBA應審查索引重建、view refresh及下游匯出／API支援。
- 現有一般檢視採ACTIVE=Y，新增raw為N；本輪只驗原字及raw可見性投影，不宣稱教20-2完整view驗收或正式發布。字形兩組在系所聚合仍可能分開，校級聚合亦可能影響計數；不得直接發布新N資料而跳過業務審查。

## 執行與回退界線

由DBA另案核准維護窗、完整備份、停止並行寫入、前置欄位／索引／來源與現有值核查後，再擬定受控交易：移除相依unique index、只改系名型別、重建相同unique shape、refresh依賴view、交易內核對既存全欄與identity及view metadata。任何異常均回滾；本文件刻意不提供自動COMMIT或可直接執行的正式更正腳本。

不能以盲目降回varchar當回退，否則新原字會再次變碼點。正式已寫新Unicode資料後須靠一致性備份／日誌與下游版本協調回復。正式schema導入、正式匯入、ACTIVE發布及跨年度／衍生view完整驗收仍另案。
