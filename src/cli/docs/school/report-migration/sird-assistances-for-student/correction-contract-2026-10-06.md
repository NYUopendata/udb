# 校10／11 正式結構與來源分流修訂

## 範圍與依據

使用者確認 A 類使用教育部高教司／技職司，非 A 使用高教／技專資料庫；共用表沒有系所、學制，明細依學校與類別加總。正式唯讀快照確認 16 欄、RPT_SEQ identity(1,1)、單欄主鍵及唯一約束 DATA_SOURCE＋RPT_MST_KEY＋UNIVERSITY_KEY＋MEASURES_KIND＋GENDER。本次使用既有快照，不重新連線正式庫。

四個來源與筆數見契約 formal_correction；113/1 合計 1,700 筆。技專 303 列平面檔不再代表完整驗收，採 7,329 列明細排除 A 的 1,876 列，5,453 列彙總為 336 組。其他年度不在驗收範圍。

## 介面及責任

新增四個 profile：higher-a、higher-non-a、technical-a、technical-non-a。request 末端追加可選 SourceProfile、SourceManifestPath；命令加入 --source-profile、--manifest。有 profile 必有 manifest，manifest 驗證來源及正規化檔路徑、SHA、profile、sector、period。新 normalizer 必須明列 --year、--semester，檔內年度／已有學期必須一致。缺學期與金額以 manifest 記錄補入；保留全部明細欄與列，不在 Python 執行業務篩選或加總。原始工作表名保留。

ReadSource 負責檔案及 provenance 檢核；Validate 保留結構檢核；Apply 驗證期別、A／非 A 分流、canonical kind、查詢與按正式 grain 彙總，首次出現順序穩定。Shape 保留先所有 Male 再 Female。每原值保留 signed Int32 解析失敗單格 0；COUNT 加總超 Int32 拒絕，金額以 decimal 加總並於 persistence 驗精度與 byte 長度。校內住宿優惠映射 D，未知類別仍保留原文。

舊 --data-source MOE 及 moe-school10 明確拒絕並提示 higher-a/HEDB。裸 HEDB/TVEDB 只保留 JSON 相容，不能當完整來源證據；SQL 匯入須新 profile＋manifest。舊 hedb-school11／tvedb-school11 正規化只為歷史相容，不再產生可寫 SQL 的 v2 manifest。

## SQL 及序號

保留 shared allocator；SEQ_RPT 只配置 ASSISTANCES_KEY，RPT_SEQ 由 SQL identity 配置。既有 key 必須為 12 位大寫 hex、正值且在 allocator domain，最大 key 不超過 NOW_VALUE；不以 MAX(RPT_SEQ) 驗 SEQ。identity seed/increment 必須 1/1、last_value 有容量。唯一約束必須完整有序、enabled、unfiltered、ignore_dup_key=false。重複匯入拒絕整批，不更新、不忽略、不清除；失敗 SEQ 与 rows 回滾，identity gaps 保留。單批資料先完成 materialization 才 bulk。

## QA 與各 gate

A：本契約與 Expected 維持既有 33 types／7 bindings，鎖定 SHA 後才新增骨架與 RED。

B：新增 normalizer profile/header/period/default/provenance/formula/symlink tests；ReadSource profile/sector/hash/SQL bare/MOE tests；Apply official wrong kind、database A filter、same school detail sum、alias merge、stable order、overflow tests；SQL identity/UK/hex/identity capacity/SEQ independence tests。保存完整 build/discovery/test logs、TRX test IDs、source snapshot SHA。既有測試與歷史驗收原封快照；MOE/nonidentity/MAX(RPT_SEQ) 的舊 assertions 依核准新語意修訂，清楚對照。

C：完整 .NET 五個 project（分別 TRX）、Python、真正 Roslyn ExecutionScanner 與 Expected 比對。不得修改 Expected 掩飾偏移。

D/E：新 loopback 資料庫正式 shape＋必要 synthetic references，先送 rendered SQL hash 核可。各 profile 第一次 late CHECK 故障回滾後移除該 test constraint 重試成功，再完整重複匯入拒絕。另執行既有＋新 key 混合 batch，確認全交易回滾。保 sentinel 與既存資料，無 reset/reseed。4 profile 共 1,700 筆，source→normalized→JSON→SQL 逐欄核對，identity／business keys／SEQ 分別檢查。主 agent 獨立重算。

E 後更新 checklist、保存快照及修訂限界，獨立 review，再限定檔案 commit；不 push。
