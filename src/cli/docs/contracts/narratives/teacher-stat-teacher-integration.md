# 教職整合明細匯入

版本1.0.5，approved-for-implementation，尚未驗收。本契約治理教1-2所依賴的STAT整合明細匯入，不為每個衍生表冊另建pipeline。

請求沿既有ImportRequest，執行支援沿AccountingSeedPipelineContext、AccountingSeedStageExecution、AccountingSeedErrorMapper；教師僅保留表冊DTO、stages、reader與adapter，不複製平行support框架，不修改shared runtime。

來源17欄、目標22欄完整機器mapping見[契約](../teacher-stat-teacher-integration.contract.yaml)。首批採114統計處整合來源；PART1教1-2僅驗收參照。專任與兼任皆保留，不能把view的Full filter提前套到raw importer。

CLI必填既有`--manifest`協定。ReadSource先驗manifest的sourcePath可讀、sourceSha256與原始檔相符、outputSha256與目前normalized檔相符，失敗不得查lookup。不能用未核對的任意路徑metadata或原檔不存在時的portable fallback。Legacy用OpenFileDialog.FileName完整路徑，故即使basename無統計處，parent目錄仍決定STAT；使用已驗hash的manifest sourcePath。按高教→技專→統計處→學基庫依序覆蓋，無token為空；不得改Path.GetFileName或依normalized輸出目錄推斷。

## 明確核准的業務差異

使用者選擇「納入新 CLI 的業務規則並驗證報表結果」：只對本次新匯入資料，把Lecturer→Instructor、Assistant Prof→Asst Prof、Associate Prof→AP納入Rules。沒有全表UPDATE，不碰既有列，不變更ACTIVE=N，不執行發布。

Legacy中文職級先映射為舊英文，再對已映射結果作三項canonicalization。未知原始職級仍空字串；不能把任意英文輸入新增為合法source alias。中文講師已映成Instructor，Lecturer分支是核准canonical rule的完整定義，而非新增來源接受範圍。

## 查詢與錯誤語意

本表legacy使用UniversityQueryService.Find(id,false)：ACTIVE=Y參照集合中的首個精確id，不篩CURRENT或IS_OLD；重複保留first。依使用者統一UniversityQueryService決定，新CLI採共用IUniversityQueryService.GetUniversityKey的CURRENT／ACTIVE=Y／非舊校與SingleOrDefault。這是明示的新契約，不與舊current:false等價；禁止另開歷史學校查詢旁路。ReadSource按來源校碼取得並materialize唯讀snapshot，Rules不執行IO。

Period按SYS_B_PERIOD的PERIOD_KEY排序後取year及semester1第一筆。缺school或period保留null key，不改skip，也不假稱legacy有Validate fail。目標NOT NULL限制在materialization／commit邊界拒絕；single transaction保證不留部分列及SEQ。

SYS_B_PERIOD的YEAR／SEMESTER在DDL為INT；query顯式CONVERT(varchar(11),欄位)再對應string positional record，避免Dapper constructor signature不匹配。此為adapter materialization，不改Rules的字串比較或period排序／first政策。

架構調整：ReadSource一併取得readonly snapshots，Rules為pure，只在已materialized的snapshot上取值。Lookup IO失敗可能比結構／第一列轉換錯誤更早出現，明確不宣稱錯誤優先序與legacy完全相同。

## 值與Schema

COUNT是signed Int32 TryParse，負數保留，無法解析或溢位回0；未知age=0，unknown education/rank/teacher kind=""，unknownemployment原文，unknownappointment=None。Year須digits且Int32可解析，0不額外拒絕。未呼叫legacy ValueObject.Validate的規則不擅自加嚴。

Legacy DataTable首欄RptSeq，SQL首欄RPT_SEQ，舊bulk按ordinal且沒有KeepIdentity；新data model使用SQL真實欄名，bulk明示mapping。ERD沒有identity metadata不能推論正式庫非identity；離線IDENTITY overlay須明列假設，SEQ_RPT只配業務key，不反算RPT_SEQ。

## 驗收

保留原始Excel checksum與normalization逐cell lexical parity。JSON／MSSQL逐22欄與numeric sums，第二輪不reset且第一輪列不變，actual bulk failure共同回滾。隔離view結果驗證校級與職級，不在驗收時執行ACTIVE發布。正式reference與identity metadata未驗時只能宣稱離線證據。

QA與預期架構見[測試設計](../../teacher/report-migration/teacher-integration/test-design.md)。本契約不代表實作或驗收已完成。

JSON output必須全新路徑；ReadSource在lookup前拒絕任何既有file/dir（含source、normalized、manifest、hardlink/symlink），provider以FileMode.CreateNew原子建立，無overwrite fallback，不刪除已存在物件。JSON完整投影22個SQL欄位；固定serial/HAVE_DATA/ACTIVE/Robot由Prepare同一plan提供，provider僅enrich技術key/clock。中文varchar以隔離DB Chinese_Taiwan_Stroke_CI_AS／CP950驗收，並非正式collation已核實。

Reader為本表冊OpenXML adapter：固定第一實體列為flat header，不使用共用reader的自動找表頭或metadata-prefix停止。停止依legacy實體Blank型別，不以解碼後全空白字串判定；明示空字串、whitespace字串、公式cached-empty都不是physical Blank，不得吞列。Normalization如改變型別導致停列差異須先報差異，不可宣稱raw parity。

manifest sourcePath須fully-qualified絕對路徑；即使相對路徑目前可讀也拒絕，不能以cwd臨時推定來源authority。Reader僅補齊缺漏尾cells，不裁切超寬列，超過17欄交Validate的InvalidRowWidth拒絕。兩provider的TRX_DATE以InvariantCulture固定為yyyy/MM/dd HH:mm:ss，共19個ASCII字元，不受執行主機曆法與日期分隔符影響。
