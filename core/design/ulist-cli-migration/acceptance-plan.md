# 測試與驗收計畫

規則來源以程式碼優先，使用者明確指定的變更覆蓋對應舊行為；文件僅參考。判準見 [已確認決定](code-priority-decisions.md)。

## 等價驗證優先

第一階段按[等價優先原則](code-priority-decisions.md)驗證新舊業務結果，使用者已明確指定的調整逐項標為例外。各批固定來源、字典、期間與初始DB狀態後，比對欄位、關聯、重複基數、錯誤內容與差異／查詢／書冊輸出；不可把架構重構或額外診斷當作改變選入／拒絕條件的授權。測例先覆蓋當批功能，不要求所有後續命令的案例都完成才能開始。

每份比對結果標明「相同」「已確認例外」「非預期差異」「未驗證」，附舊程式成員、判準來源與新輸出。未執行legacy的案例明示使用靜態查核／手寫expected，不稱為雙程式實跑等價；SQL NULL及跨路徑差異按各自舊碼保留。

## 驗收主張

本頁原為規劃階段驗收矩陣；產品已分批實作及驗證，實際執行範圍與證據以[實作進度](implementation-progress.md)及各批證據為準。尚未完成四命令總驗收，不能將矩陣所有案例標為通過。

完成必須同時證明：兩來源原文可追溯地轉成標準欄位；所有資料列有結果；有效／錯誤／關聯資料符合規則與範圍；四命令副作用相互獨立；重跑與失敗不污染資料；書冊內容及版面可用。build、測試總數、DB count、Graph相符各自只能支援局部結論。

## 驗證層次與獨立判準

| 層次 | 測試對象 | 期望來源 | 不可取代的驗證 |
|---|---|---|---|
| T0 來源／轉換 | Python readers／profiles | 原始儲存格、核定欄位映射與排除規則 | 不能以舊整理Excel當唯一oracle |
| T1 純領域 | 具名Apply、身份、決策表 | 手寫Given／When／Then與決策真值表 | 不能從實作重算expected |
| T2 協調／介面 | 四use case、必要IO、結果 | ports contract與故障情境 | mock只證呼叫順序，不證DB transaction |
| T3 Docker整合 | schema、bulk、rollback、冪等、scope | 獨立SQL expectation tables／queries | 不能只看程序回傳0 |
| T4 原始來源端到端 | 原始→標準→CLI→DB→結果／衍生物 | 鎖定manifest＋獨立expectation set | 合成fixture不能取代完整來源 |
| T5 書冊結構／視覺 | BookModel→DOCX→render | 經確認的內容清單與版面baseline | XML文字正確不等於沒有截字／缺頁 |
| T6 架構／建置 | dependency、兩套solution | 鎖定依賴邊界 | 編譯通過不等於業務完成 |

期望資料設計者不得直接呼叫被測converter／Importer／Apply產expected。允許共用欄位名稱與資料型別契約，但期望轉換、規則計算與SQL查核必須獨立；重要原始案例先人工核對，再擴大到全量。修正expected要保留原失敗與需求依據，不能因actual不符就更新golden。

## 來源包與資料完整性

初始完整回放使用 [source-workbooks.json](evidence/source-workbooks.json) 中的13份raw_candidate：一份高教xls＋12份技專xlsx。兩份legacy_prepared_reference僅比對，不取代raw；[reference-artifacts.json](evidence/reference-artifacts.json) 的歷史／第二次來源與DOCX只能在各自批次條件確認後作參考。

來源包先明確列檔、hash、provider、year=114、semester候選1、section=first、profile版本及所有sheet。學期1源自舊碼行為，正式驗收須鎖定此選擇。後續SECOND／113歷史另建manifest，不把不同階段混成一份來源。

每個來源列都有唯一SourceRowId與處置。必要守恆：

- normalization：scanned = declared_header_or_note + blank + explicitly_excluded + emitted + rejected。
- CLI：emitted = accepted_without_issue + accepted_with_issue + excluded_by_source_rule + rejected，集合互斥且聯集完整；業務排除也必須有來源及RuleId。
- issue是1:N，不能把issue數當rejected列數；一列產多張關係表，要由RowMap／實際基數核對，不把總表列數等同Excel列數。
- 每個學院衍生自已接受學系集合，學院數等於去重後的上層身份數；CollegeGroup數等於實際關係邊，不是學院數乘系所數。
- 所有原始檔處理前後SHA一致；再次執行語意checksum一致；header單列與順序完全一致。

## BDD情境矩陣

所有Then都須驗證必要副作用／禁止副作用。CaseId寫入測試名稱、結果與執行工作項目。

### 標準化與Reader

| ID | Given／When | Then |
|---|---|---|
| N01 | 高教BIFF12表，header分別在2／3列；執行normalize | 正確12標準sheet、每表header=1、資料=2起；raw座標完整 |
| N02 | 技專12單表檔，打亂檔案輸入順序 | 標準語意結果不變；不靠GetSheetAt順序掛關聯 |
| N03 | 換行校庫ID、姓名／教師姓名、公務電話等alias | 全部轉成精確契約名稱；無原始別名殘留 |
| N04 | 缺必要header／兩alias映射同欄／未知非空欄 | 結構失敗，沒有成功standard.xlsx可匯入 |
| N05 | 中段空列、稀疏cell、尾端格式、文字前導零 | 後續列仍處理；絕對欄位不錯位；0不變空值 |
| N06 | 原始有非標準說明／小計／合併資料／公式無快取 | 按profile明示處置；未知不跳過、不假定cached值有效 |
| N07 | HEDB與TVEDB相同外部校碼同批合併 | 來源身份分開，無跨來源誤接 |
| N08 | 某sheet合法空表與來源檔缺失各一組 | 前者依manifest可接受，後者失敗，不能共用結果 |
| N09 | 原始字串含單引號、HTML、全形、emoji、=開頭 | 原值可回復；Excel不執行公式、不加SQL escape污染 |
| N10 | 手工修改standard.xlsx但不更新manifest | CLI拒絕hash不符，零DB寫入 |
| N11 | 學院主管舊別名、系聘單位名稱／學院名稱 | 主管不消失；系所名稱不錯塞學院欄 |
| N12 | 原始缺學年、技專主管ID或單位類別 | manifest／not_supplied逐一套用；缺人員ID保留空值及獨立內部鍵，不以文件Null=N新增拒絕 |

### 領域規則與關聯

| ID | Given／When | Then |
|---|---|---|
| R01 | DepartmentManagerCanNotBeEmpty依FrmRptQueryImport的決策表四列 | 各唯一命中Passed／Violated／NotApplicable／Indeterminate，ERROR_DEP_M對應正確 |
| R02 | 同教師跨系兼任、同系重複ID、同名不同人 | 每個不同來源列都保留，包含相同ID與內容；不按姓名／ID去重；只防同次操作重送 |
| R03 | 子資料先出現／母資料缺失／母列被拒絕 | 合法順序打亂不影響結果；缺母與ParentRejected可追溯，無孤兒 |
| R04 | 無沿革／無Build／無校區／無校本部 | 沿革與缺校區沿用原檢查；I30核定新增UL-R04，按每校可匯入校區檢查至少一筆分類0。無校區、僅分校、校本部被拒皆報錯；本部／校本部、多筆及公函N可通過，其他學校不得代替 |
| R05 | 聯絡值為空、無、合法、不合法，代理Y、本列有名但另一代理姓名欄空 | 聯絡依程式；代理為是且本列姓名存在時合法，另一代理姓名欄可空，輸出取本列姓名 |
| R06 | 專長空／問號／250／251／450／451與UTF-16邊界 | 內容與長度分開；不得拿空值驗證當長度驗證 |
| R07 | 招生狀態Y／N／未知，年限0／3.5，備註含不分 | Stop=Y時按匯入程式產issue；錯誤輸出依Additional／系名／Comment篩選；NULL與不分系分開說明，不宣稱匯入零錯誤 |
| R08 | 字典查找0／1／2筆；有／無院系主管、招生／全停招、不分院、不同單位類別及跨院 | 字典零／多筆可追溯；I32核定院內至少一系有Y學制、非不分院且無院主管時產UL-R06，不依賴系主管或類別。缺／拒絕學制不算招生；SQL及Excel定位學院，重送不增錯 |
| R09 | 校長、副校長、一般主管、教師 | 唯一角色；分類不在DB寫入時偷偷變更 |

UL-R01～26每個Apply至少有正向、合法反向、無效前提與多重命中（適用時）案例；上述矩陣是必測情境，不是單純方法呼叫覆蓋率。

補充格式規則情境：

| ID | Given／When | Then |
|---|---|---|
| R10 | 文件要求排除，但程式無對應排除的來源列 | 不因文件刪列；以程式實際分流結果驗收，差異有來源 |
| R11 | 對內招生／停招／特殊專班來源列 | 按匯入及ExportDoc各自程式條件驗收，不由文件新增跨階段排除 |
| R12 | 程式未檢查12位主管但文件有此敘述 | 不加入新的12位阻擋規則，保留文件差異 |
| R13 | 35中文字、70英文字母、69英文字母＋一標點、34中文＋兩英文 | 當量35／35／35.5／35，只有35.5超限；不截字，DB容量另驗 |
| R14 | 模板180欄、主管來源ID缺值、表4新增分類與行政傳真分機 | 欄位逐一對應；缺ID依程式可建立內部身份但外部ID仍空，不能依文件新增拒絕 |

使用者明確調整及共用欄位物件：

| ID | Given／When | Then |
|---|---|---|
| R15 | 郵遞區號012345、12345、1234567、含非數字 | 僅6位數字文字通過，保留前導零；不補碼、不截碼 |
| R16 | 代理為是、本列姓名有值，另一姓名欄空白或不同值 | 代理投影取本列姓名；舊欄原值保留追溯，不因空白拒絕 |
| R17 | StatId、YesOrNo、Period、ContractRank的實作與Shared Spec衝突 | 預期以程式為主；講師對應Instructor；不以文件8碼限制取代程式系碼6至8碼 |
| R18 | 不同工作表使用相同電話／專長值、角色必填不同、解析失敗 | 共用primitive產相同格式結果，角色規則獨立；raw及來源座標保留 |
| R19 | 相同值的兩個class primitive、重複Validate、兩個教師來源列 | 值相等／hash一致且不可變；兩教師列仍各保留，不因primitive相等去重 |

### SQL與結果產物

| ID | Given／When | Then |
|---|---|---|
| D01 | fresh volume＋CREATE SQL＋seed | sys.columns等與schema-manifest逐欄一致，必要索引／constraint可驗證 |
| D02 | 一校完整12表的小型兩來源fixture，commit | 實體、關係、錯誤表、ledger逐值相符；新連線可見 |
| D03 | 有合法列、品質issue、無效子列 | 所有適用disposition對帳，正常資料不含孤兒；legacy重複檢查保留可辨識來源 |
| D04 | 第k張表bulk故障／長度超限／鍵碰撞 | 所有本批表及ledger零殘留；不假稱identity值回復 |
| D05 | 相同batch連跑兩次／兩程序同時commit | 僅一批資料；另一AlreadyImported或Conflict，無重複QC |
| D06 | 同section修訂內容／first-second-third並存／必要目標表缺失／驗收工具收到非測試目標 | 修訂明示replace-batch才切換，保留舊批及人工紀錄；其他section不變；缺表拒絕且零持久異動；驗收工具在寫入前拒絕不符目標 |
| D07 | 不同年度／來源／批次已存在 | 本批寫入前後範圍外語意摘要完全一致 |
| D08 | validate模式執行全量資料 | 無DML與取號；產驗證Excel／JSON |
| D09 | DB提交後報告磁碟故障 | exit5、CommittedReportPending；恢復只補報告不再insert |
| D10 | 寫報告預檢失敗或交易中斷線 | 非零exit；未提交者回滾；結果如實區分不確定commit結果並查證 |
| D11 | import-result.xlsx與ledger／DB | row disposition、issue RuleId與TargetKey一致；Excel開啟／重讀正常 |

D06的非測試目標限制屬本次驗收工具：使用者只授權容器實寫，正式庫僅唯讀schema／基準。它不代表未來產品CLI只能連容器。產品缺必要表時仍須明確失敗、交易不留殘留；容器runner在測試前另核對完整metadata。這是依既有使用者邊界釐清判準，不新增正式寫入授權。

網路在COMMIT確認前斷線時可能不知道是否已提交；以BatchId新連線查ledger解析，不得一律標Rollback再重跑插入。

### expertise-diff

| ID | Given／When | Then |
|---|---|---|
| X01 | 指定section本期列與上一期公開baseline，三路legacy比較鍵 | 按SQL條件選相同／不同；report不寫QC，無Teacher Query前置 |
| X02 | 無歷史、歷史NULL、本次NULL／歷史非NULL、兩側NULL | 按legacy真值表選入；NULL漏選風險明示，不偷偷更改QC結果 |
| X03 | 同名同ID多筆、同單位重複列、多筆歷史join | 各來源列及比較組合保留；不去重、不做跨期身份主檔、不取第一筆 |
| X04 | 行政／院聘／系聘與WRONG四路 | 各路都有獨立期望；WRONG以ledger精確批次，不用TRX_DATE猜 |
| X05 | 同比較操作重送、資料庫有其他人工QC紀錄 | receipt防同操作重送；不管理、不修改其他人工紀錄，沒有停用重啟政策 |
| X06 | 歷史專長251字／無對照期間 | 明報儲存／期間限制，禁止截斷或用錯誤年度 |
| X07 | commit中途故障／本次snapshot被更動 | 交易回滾或版本衝突；不得產半份QC |

### create-material-view

| ID | Given／When | Then |
|---|---|---|
| M01 | 三路教師、多學制一系、合法多重聘任 | 28欄逐值正確，避免join擴張且不刪合法聘任 |
| M02 | Full／Part、職級排序、ISCED前4碼 | 正確投影、沿用原九欄排序；Unicode/空值有明確結果；全部排序值相同時保留各來源，不主張原碼未指定的先後 |
| M03 | 職級／字典缺失或多筆 | 按原碼分路處理：系聘缺職級仍產製，院／行政缺有效職級明示Excluded；不同字典投影值全保留並診斷，相同值不展開，不新增多筆必拒規則 |
| M04 | 同scope執行兩次 | 範圍內結果語意不變、不append；範圍外保持原樣 |
| M05 | 指定third重建投影途中失敗、意外0列、其他section已有資料 | 舊投影及其他section保留；不新增發布資格gate，不以意外0列刪空 |
| M06 | preview模式 | 產preview與receipt，零寫入 |

### creat-book

| ID | Given／When | Then |
|---|---|---|
| B01 | 0／1／10／11校與不連續校序 | 0明報EmptyScope；其餘檔數、範圍與manifest一致 |
| B02 | 學校有多校區、沿革、無分機／傳真為無 | BookModel與DOCX內容逐欄一致 |
| B03 | 代理校長、副校長、院系與其他單位主管 | 代理標示與章節不漏、不重、不串校 |
| B04 | 多學制、停止招生、不分院、中文排序相同 | 依版型／業務契約去重、排序及篩選 |
| B05 | first／second／third與其他年度同時存在，指定third | 僅輸出third指定批次；不沿用硬編碼SECOND、不要求校稿／正式模式 |
| B06 | 缺必要選校排序字典、查詢表／欄位，或版型／已移除參數錯誤 | 原INNER JOIN選校字典缺失回EmptyScope／exit3；缺表／欄位回BookDatabaseFailed／exit4；無效版型與舊license-env參數回明確拒絕／exit3。均不產出半套書冊或變更DB。I25不再以商業授權或主機字型作為DOCX產檔先決條件；實際渲染仍由B07／B09驗收。 |
| B07 | DOCX長姓名、長簡史、多頁表格、中文字型 | A4、表頭重複、行不跨頁、章節分頁、無缺字截字；渲染逐頁檢查 |
| B08 | 第2檔寫入失敗 | 不發布半套成功目錄；重跑能完整產出且不寫DB |
| B09 | 已下載書冊說明的單行mail、連號、灰底表頭、孤立章節及代理標示 | 以ExportDoc實作固定baseline並逐頁渲染；DOCX僅參考，差異不自動新增規則 |

## 全量回放流程

1. **Freeze**：鎖定raw manifest、欄位與規則版本、schema／字典、對照表、程式SHA及工具版本；先記錄源檔hash。
2. **Normalize**：全13原始候選檔逐列掃描；未知資料形狀停止，合法排除有清單。重新讀standard.xlsx確認單列表頭與每欄型別／值。
3. **Independent expectation**：由獨立reader／人工確認的映射產expected business keys、values、relationships及issues；先核對包括舊漏院主管的代表列，再建立全量期待集合。
4. **Provision**：fresh Docker DB、完整DDL／seed、測試目標識別。這時才允許自動化寫入；不使用正式連線設定。
5. **Validate＋Import**：先validate確認零寫入，再commit；用新連線讀出所有本批表與ledger。
6. **Compare**：每表business-key集合雙向anti-join、每鍵multiplicity、全欄null-safe比對、relation集合、拒絕／issue集合及範圍外摘要。任何差異輸出可定位的diff，不只總數。
7. **Replay＋Failure**：同批重跑、修訂內容衝突、故障注入與恢復；另一fresh DB重播，排除內部生成鍵後業務語意一致。
8. **Derived commands**：明確準備上一期公開snapshot後跑expertise-diff report／commit，不需Teacher Query前置；跑create-material-view preview／commit；讀相同選定snapshot產書冊。
9. **Book verification**：對BookModel與DOCX的章節／表格／文字核對，再在具備核定字型的renderer輸出驗收影像，確認長內容邊界。歷史DOCX不同批次不能要求逐字相等。
10. **Close**：原始hash再次比對；輸出驗收summary與不足項；清除本run容器與volume，記錄清場receipt，不能清其他資料庫。

第一次全量回放後才有可信effective row counts；目前盤點只有worksheet dimensions，不預寫假筆數或把錯誤率預設為0。若來源本身有錯誤，驗收目標是正確分類與報告，不能要求原始資料全通過。

## 高效率且可信的驗證

將expected載入獨立驗收schema／暫存表，使用set-based FULL OUTER JOIN／雙向EXCEPT比較，而非每列往返查詢。先比較鍵集合及重複基數，再逐欄差異；count與hash是快速定位用，最後失敗要能回到來源列。

生成鍵／時間等非業務欄不能完全忽略：業務比對先用RowMap轉回SourceRowId，另驗證鍵唯一、長度、關係有效、交易時間與操作者符合契約。NULL與空字串用明示比較，不依預設collation忽略差異。跨來源、期間、狀態隔離都有反例fixture。

性能量測同一來源與硬體，記錄全量時間、最大記憶體、SQL round-trip數及DB實際列數。先建立baseline後定門檻；功能／完整性未通過時不因速度提升而驗收。

## 驗收證據包

每次run在repo外受保護目錄保存，Git只保留不含個資的索引與摘要。

```text
<run-id>/
  input-manifest.json
  environment.json
  schema-manifest.json
  reference-snapshot.json
  normalization/{standard.xlsx,manifest.json,provenance.jsonl,result.json,errors.xlsx}
  expected/{row-dispositions.jsonl,table-values/,relationships.jsonl,issues.jsonl}
  import/{run-result.json,import-result.xlsx,db-receipt.json}
  verification/{schema-diff.json,value-diff.json,relation-diff.json,scope-diff.json}
  expertise/{expertise-diff.xlsx,run-result.json,qc-receipt.json}
  material/{teacher-material.xlsx,run-result.json,material-receipt.json,material-row-map.jsonl}
  book/{book-model.json,book-manifest.json,*.docx,rendered-pages/}
  recovery/{rollback.json,replay.json,report-recovery.json}
  acceptance-summary.json
  teardown.json
```

summary逐列標Pass／Fail／Blocked／NotRun／NotApplicable及理由。缺書冊View時書冊驗收為Blocked，其餘功能可以獨立驗證；整體狀態不得標Complete。CLI部署或正式資料替換不在Docker驗收完成的授權範圍內。

## I31新增網址驗收

| ID | Given／When | Then |
|---|---|---|
| R20 | 全部三類網址欄位、相同URL、空值及遭拒來源 | 每個欄位都有結果；相同URL只探測一次，路徑大小寫仍區分；缺欄位結果不能通過覆蓋驗證 |
| R21 | 本機HTTP端點回2xx／403／404／redirect／loop／timeout，非HTTP網址與取消 | 分類明確、有限併發及重新導向；不讀取網頁body；取消不冒充成功；未提供不算可達 |
| R22 | 首次commit含網址失敗，再重送真正CLI | 錯誤表／ledger／Excel／JSON對帳，原報告與DB保持，重送不發HTTP請求 |


### I34每校至少一名師資

| ID | Given／When | Then |
|---|---|---|
| R23 | 三路任一有一名Teacher／只有主管／教師被拒或WRONG／其他學校及來源有師資 | 只計該校正常Teacher，品質問題及未公開仍計入；無師資時一筆UL-R24、ERROR_TEACHER，DATA_KEY空、UNIVERSITY_KEY指向該校；資料庫與Excel一致，重送不增錯，拒絕學校不產孤兒錯誤 |

### I35學校本身為學院

| ID | Given／When | Then |
|---|---|---|
| R24 | 學校分類Col、兩欄皆無／單欄不符／雙欄不符／空值或-；一般大學、專科覆蓋、多學院、跨校及拒絕學校 | 只有Col且兩欄未皆為無時，每個正常衍生學院一筆UL-R25品質問題；DATA_KEY指向學院，來源可追溯，原值及關聯保持；SQL、ledger、Excel一致，重送不增錯 |

### I36全欄位HTML編碼

| ID | Given／When | Then |
|---|---|---|
| R25 | 全部255個欄位位置注入編碼；完整／片段／大小寫／十六進位；同列多欄、父列及重用列，Python合成Excel經真正CLI | 轉型與關聯前逐欄列UL-R26並拒絕來源，不解碼或產該列正常／WRONG候選；一般&不因本規則拒絕。validate全庫不變，commit保留合法教師、4拒絕來源及5欄錯誤，Excel與ledger一致，重送全庫與報告不變。結構錯誤仍由原reader先拒絕 |
