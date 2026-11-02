# 校4 離線驗收紀錄

範圍：`udb-school`／`refactor/school`，11410第二階段四個真原件，僅第一工作表。原件保持唯讀，byte-copy與manifest雙SHA一致。隔離references為來源代碼合成，非真實學校狀態。

| Profile | 實際報期 | 原始列 | 每次接受／目標列 | 開課數合計 | 100–199人課程 | 200人以上課程 |
| --- | --- | ---: | ---: | ---: | ---: | ---: |
| HEDB_11302 | 113/2 | 336 | 317 | 77,471 | 1,749 | 101 |
| HEDB_11401 | 114/1 | 337 | 317 | 77,647 | 1,965 | 107 |
| TVEDB_11302 | 113/2 | 513 | 513 | 69,527 | 333 | 41 |
| TVEDB_11401 | 114/1 | 490 | 490 | 71,902 | 682 | 61 |

高教排除列反映明示synthetic noncurrent／old／inactive／missing-projection設定，不代表正式來源應排除的學校。Oracle獨立由原件XML與reference snapshot推導target；未將CLI輸出作預期。四JSON預覽、兩輪SQL、每profile一次真CHECK bulk failure／完整rollback／retry全部通過17欄與三count合計比對。雙輪3,274列，含retry為4,911業務列，加原sentinel最終4,912列；SEQ_RPT=4,912。每批保留既存列，失敗交易資料與SEQ回滾，identity空號保留。

環境：container `udb-acceptance-school4-20261005`，ID `35d9269de77095a44606c7b47b2bf8d63d3a52d11a5b5d28b5d643b2e087fadd`，`127.0.0.1:14370`，database `IPWEB_SCHOOL4_20261005`。僅apply00/01/02/03/90，沒有04/reset或既有DB操作。目標17欄、CP950、PK(RPT_SEQ,LECTURE_INFO_KEY)、IDENTITY(101,3)首尾相同；四類reference完整snapshot首尾相同。SYS_B_UNIVERSITY、projection、SBRD名稱表及報期皆synthetic；projection STATE的NVARCHAR為Unicode試驗overlay。

17個真SQL query cases覆蓋current／noncurrent／old／inactive／missing、exact ID大小寫／全形／尾空白、完整whitespace current與名稱條件no-trim／type大小寫。首次Unicode案例揭露U202F在語系collation的TRIM尾端未移除；保留真failure／rawhex／runtime SHA，由root核准後僅將TRIM輸入加BIN2。原庫、refs均保留，無業務匯入後reset；修正後17case全PASS。

原66.NET及6Python normalizer有效assertion RED，4warnings與3exact-query增量RED、6oracle Python RED均先經root審查才fill。首次RED當時已有hash/log/TRX，source檔案其後由保存generator重建，12檔與原SHA完全一致；重建事實明示，不稱當時已封存source。完整.NET1,834 passed／1既有skipped，Python362 passed。排版以Roslyn核對token逐檔完全相同，排版後73校4tests再通過；fresh semantic Graph29types／7bindings／0errors。

所有CLI process argv／exit／原始stdout/stderr、SQL全文與stdout/stderr/exit、全欄JSON／SQLrows、rollback前後與最終snapshot、schema／refs及原件SHA保留於[evidence](evidence/manifest.json)。原始收據見[acceptance-receipt.json](acceptance-receipt.json)。本輪只證明指定四profile離線環境；正式schema、identity、collation、reference與發布均未驗。

root以獨立openpyxl重讀原件與SHA，12成功批、全部業務欄／key／clock、4完整rollback、四類refs／schema／identity／PK及sentinel均PASS，核准此離線scope結案。獨立腳本與結果一併封存。
