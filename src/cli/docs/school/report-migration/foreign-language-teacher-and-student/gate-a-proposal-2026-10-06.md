# 校15 Gate A：全外語授課之院、系所、學位學程

待 root 核可；無contract/stub/runtime修改。候選CLI `foreign-language-teacher-and-student`，30type/七角色 ApplyEffect 既有架構。

## 來源 profile

第三次兩原件完整path/SHA與前兩次inventory見[完整facts](source-facts-2026-10-06.json)。

- HEDB `113-高教-開設全外語授課之院、系所、學位學程統計表.xlsx`：268列、14欄、46校；學制代碼RD1/RM1/RNM2/RB1/RB6。含「學制班別名稱」，它不是legacy識別的「學制名稱」，只忽略，不alias、不蓋掉code lookup。
- TVEDB `113-技專開設全外語授課之院、系所、學位學程統計表.xlsx`：168列、11欄、26校；學制名稱碩士班/四技(日)/博士班/碩士在職專班/二技(日)。原件無學制代碼、無專任師資／兼任師資。
- 共72校union、436列輸出，各workbook獨立交易、不合併或去重。兩檔均第一sheet工作表1、原year113、完全沒有學期欄；source grain為school/department/edu-system/language row，不新增學期。
- 真NPOI2.7.0 zh-TW Formatter與openpyxl5625格逐格完全一致。高教1608個counts為numeric General（六欄×268）、2144文字@；技專1848格全String:@；無空值/formula/merged。numeric sums：HEDB六欄2452/2624/3268/3271/1110/807；TVEDB四欄842/976/1486/1229。
- 技專缺兩teacher欄保持legacy model int default0，**非source值**，manifest明示此profile default，不追加XLSX欄位或把它當原件統計事實。高教六count必須實體存在；tech四count必須存在，缺實體cell不默補。
- Normalizer bytecopy+雙SHA/bytes；分類用 original **完整路徑**高教/技專/統計處独立判斷最後符合者，不沿校14 basename。

## Legacy保留

Authority：`ImportExcel/OpenData/School/FrmForeignLanguageTeacherAndStudent.cs`、`ImportExcel/OpenDataInputModel/School/ForeignLanguageTeacherAndStudent.cs`、`ImportExcel/Public.cs`、`IP_Web.DataAccess.IP/IPEntities.cs`、`ImportExcel/Agent_Conn.cs`。

1. first physical sheet、Trim、全空physical row停止。批准完整header profile；學校名稱及高教學制班別名稱忽略。學制代碼/學制名稱至少其一；若兩者均出現，**依source實體cell順序lookup及覆蓋**，後欄贏，不擅自固定code或name優先。支援專任師資欄若有依註解忽略，不寫target。
2. 每row依physical column迴圈：學校Pad4→Public unfiltered first key.Trim/miss空；學制代碼查SYS_SYSTEM_DET.SCHOOL_SYSTEM、學制名稱查SYSTEM_NAME，皆無ACTIVE篩選、首SYSTEM_DET_KEY.Trim/miss空；六count各int.Parse signed Int32、負值保留、不接受小數/千分位、不TryParse0。**count與lookup的錯誤先後依實體欄順序**，不像校14整本lookup後year。
3. 完成整本row解析後，按raw trimmed Year首次出現順序Distinct，每rawYear只呼叫Public.GetRptMstKey(rawYear,"1")。同year全部assign同masterkey，不同raw如113/0113仍兩次query，即使SQLimplicit int coercion相同。GetRptMstKey有ACTIVE=Y，首key原樣不Trim，miss空。Year不另positiveyear/int.Parse預篩；SQL coercion失敗保為query錯誤。
4. optional學期若有上→1/下→2/其他原樣，只讀不影響Execute一律semester1；這是legacy固定master查詢，不是推定source原period。
5. 19col SQL、18col JSON不含TRX_DATE，資料無Year/Semester/businesskey欄。defaults Y/N/Robot/serial1。每source/output row各clock一次；legacy GetSysDateTime產whole-second字串，target是真DATETIME，新adapter存whole-second DateTime（截subsecond），不改成nvarchar或保留fraction。

## CP950不可逆字元與提請核可方案

HEDB Excel row139 學系名稱原值`理工學院大數據科學國際學士班`含2個Unicode相容漢字：U+F9E4、U+F969。其餘待寫varchar source欄Python950 roundtrip可逆。

純.NET950 probe（`/tmp/udb-school15-evidence/cp950-dotnet-probe.json`）：

| Source | .NET950 default bytes | default decode | strict |
|---|---|---|---|
| U+F9E4 理 | B27A | U+7406 理 | EncoderFallbackException |
| U+F969 數 | BCC6 | U+6578 數 | EncoderFallbackException |

Legacy Form保持.NET Unicode string→DataTable；Agent_Conn.ExecuteSqlBulkInsert使用System.Data.SqlClient.SqlBulkCopy KeepNulls、ordinal mapping，不做Encoding.Normalize/Replace。新shared adapter Microsoft.Data.SqlClient.SqlBulkCopy CheckConstraints+transaction+name mapping，也把原string交driver。兩者conversion邊界皆是DataTable string→destination VARCHAR collation；**純Encoding probe尚不能證明兩driver與正式DB實際轉碼相同**。

建議在已明示有損DB投影的前提納入整份HEDB，不刪單列：source/normalized/JSON保原U+F9E4/U+F969，應有的CP950 DB投影為`理工學院大數據科學國際學士班`，不可宣稱source→SQL Unicode全等價，不套全面NFKC、不改原件。這2個已核codepoint外若CP950不可逆則failstop，不默放行其他bestfit；為此列提供nonblocking `LegacyVarcharBestFitProjection`診斷並保source/expectedDB mapping證據。

條件式驗證：D新庫建立後、正式原件import前，於指定同一新loopback以獨立synthetic temp table對這2字測 System.Data.SqlClient4.8.6 compatibility probe與當前Microsoft.Data.SqlClient/sharedBulk；另SQL NVARCHAR→CP950 VARCHAR CAST記錄實際結果。**舊.NET Framework4.8正式runtime仍未跑**，probe不得冒稱正式legacy驗證。若新shared結果不等上述B27A/BCC6投影或兩driver不一致，停HEDB acceptance回root，絕不調Expected或改資料蓋過。tech不受此兩字影響。此方案需root A核可；替代是將HEDB整本blocked只驗tech，但不先做此排除。

## Persistence／序號明示技術差異

Schema `Docs/ERD/HEIP_114_PRODUCTION/tables/SIRD_SCHOOL_ESTABLISH_FOREIGHN_LANGUAGE_ONLY_PROGRAM_TEACHING_STASTIC.md`：19col、8int、1nvarchar(DATA_SOURCE12)、9varchar CP950、1DATETIME，全NOT NULL、單RPT_SEQ PK。表無businesskey欄。

Legacy確實GetsysKey分配Count個key但**全部未写任何target欄**，RptSeq仍DataTable每批AutoIncrement0起。建議新nonidentity overlay用已分配key decode−1作全域RptSeq（只寫現有RptSeq，不發明businesskey欄），與legacy不同必須明示；正式identity仍未驗。NOW0..Int32Max、long capacity<=2147483648、allocated12hex/legal/unique/contiguous；末key000080000000→RptSeq2147483647，sharedint allocator負值後下次拒絕。

此table沒有key可驗「persisted key對RptSeq一致」，不得照抄校13/14。針對overlay僅檢既有RptSeq0..Int32Max及NOW>=max(existingRptSeq)+1（空表0），碰撞就failstop、不自動修seq；這是此schema的collision readiness，不是從某不存在globalkey推回。target shape/PK/nonidentity、varchar950/bytes/nvarchar24 bytes與DATETIME長8precision23scale3須真metadata核對。SEQ+bulk同一whole-workbook交易是legacy分離配置的明示修正。

## 後續 gate／验收

B鎖contract/Expected後有效assertionRED：兩profile/teacher default provenance、ignored班別/支援、code/name physical overwrite、sixInt32/原physical錯誤先後、rawyearDistinct/master1/miss/rawkey、JSON18/SQL19、DATETIMEwhole seconds/perrowclock、mixedschema/CP950有損兩字白名單與notice、nonidentity無businesskey的RptSeq readiness/terminal、SEQ/bulk原子。

C既定fullsuite與真Roslyn。D只新庫先manifest審，72synthetic university、synthetic113/1 master，以及學制code/name查詢支持seed（均synthetic，不推code/name等價）。E兩原件全欄與六sums，HEDB唯一明示有損欄位另記source/DB值，2rounds noreset、每profile真late CHECK rollback/retry，schema/refs/pins/sentinel與逐rowclock。正式DB零連線，source唯讀、不push。
