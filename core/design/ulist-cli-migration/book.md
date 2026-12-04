# 一覽表書冊查詢與產製

I25已將DOCX adapter改為DocumentFormat.OpenXml 3.5.1，保留BookModel、原選校／排序／分檔與指定字型；不依賴GemBox商業授權。**實際字型與逐頁版面驗收仍未完成**，不能將WI08標為完成。下列歷史GemBox調查保留來源與限制，當前介面以本節為準。

## 使用方式

```sh
ulist creat-book --year 114 --semester 1 --section first --source all \
  --batch <import-batch-id> --connection-env ULIST_TEST_CONNECTION \
  --layout src/ulist-cli/config/book-layout-v1.json \
  --universities-per-file 10 --output-dir /private/new-books
```

預設版型在DOCX中指定PMingLiU（新細明體），不要求產檔主機載入字型，也不自行代換字型。可選`--snapshot <ContentHash>`鎖定內容。產物為每10校一份DOCX、manifest.json、snapshot.json與book-model.json；含來源資料，須置於私人目錄。

`--license-env`及`--font-dir`是先前GemBox實作引入的參數，I25已移除；傳入時回BookRejected，避免讓操作者誤以為參數仍有效。manifest升為ulist.book-result.v2，記錄DocumentFormat.OpenXml版本、版型／模型／檔案hash及FontRenderingVerified=false。Created只代表成套檔案已發布，完整驗收仍需實際字型與逐頁檢查。

舊授權只用於私人／合成基準生成；產品沒有降用net30套件或抑制NU1701。I24完整相容性調查與I25合成基準來源見[相容性調查](book-renderer-compatibility.md)。OpenXML版型資產來自無個資的合成文件；實際文字、表格及分節由BookModel建立，不從真實書冊複製原文到程式或Git。

## 查詢及內容邊界

`SqlBookQueryService`在同一唯讀交易、一次SQL批次中讀七個結果集，沒有逐校或逐院向資料庫往返。以import selection／row map選本批基礎表，年度、學期、section及來源明示；不依賴Teacher Query，不要求ACTIVE已公開，不建立正式View。

選校依已擷取的ULISTBOOK_UNIVERSITY_LIST：公立一般／宗教、公立技專、私立一般／宗教、私立技專、空大，保留字典join造成的重複次數。此View原碼沒有字典ACTIVE篩選，新版也不新增。ROWID依原校序產生，最後以ROWID穩定相同群組的順序；分檔使用實際首尾ROWID，不假設連號。原校未選入仍有來源處置；字典造成同校多實例則記LegacyDictionaryMultiplicity。

| 內容 | 原碼行為 |
|---|---|
| 沿革 | DISTINCT校碼／異動類型／日期，再依日期排序；不同異動類型同日期可重複顯示日期 |
| 校區 | 依UNIVERSITY_TYPE排序；校區電話、分機與傳真使用自己的一套格式 |
| 行政主管 | ORAGAN_RELATION與校長／副校長／其餘Admin分支，依SEQ及Chinese_PRC_Stroke排序 |
| 學院 | 必須有STATUS=Y學制；實際依COLLEGE_KEY排序，「不分院」SEQ=99沒有用在ORDER BY |
| 院系主管 | 院主管及仍招生學系；缺系主管仍有學系列，姓名空字串；學制使用原TOP／DISTINCT／FOR XML PATH |
| 其他單位 | Science／Other主管；原碼未跨章節去重，新版保留 |

BookAssemblyService只使用查詢快照，按照上述選校及學院結果組裝內容。批次預取的院系主管可能包含不會出現在書冊的學院；組裝時才依原GetCollege呼叫範圍選取。驗收必須按原呼叫範圍比較，並獨立核對完整BookModel，不能把未使用的預取列誤算為書冊多列。

I25全量重讀發現：主管SQL在相同排序鍵下，可將不同學校的列以不同交錯順序回傳；各校內資料與順序完全相同，原快照卻因此回BookSnapshotChanged。[BookSnapshotTableOrder.Apply](../../../src/ulist-cli/src/IPWeb.Ulist.Application/BookSnapshotTableOrder.cs)現在將六組子清單按學校鍵穩定分組，保留各校內SQL順序及重複次數；Universities出版順序完全保留。這只固定組裝時原本會忽略的跨校交錯，不新增校內排序或去重。規則版本school-groups.v1納入QueryRulesHash，避免把舊快照當成新版身份。仍只讀一次SQL批次。

## 具名顯示規則

- `BookContactDisplay.Apply`保留空值／含NULL／「-」／含「無」轉「無」、一碼前段補0、忽略空連字號段，以及傳真「轉」換行分支。此規則也套分機，一碼分機依舊碼補0。
- `BookCampusContactDisplay.Apply`保留校區自己的括號與`#`格式，不用表格電話規則覆蓋；例如原分機「-」仍顯示`#-`。
- `BookJobTitleDisplay.Apply`依原順序簡化教務長、學務長、總務長、研發長、主任秘書。這會移除這幾種職稱的「代理」前綴；院長等其他職稱仍保留。沒有因文件建議而無聲修正原碼。

## DOCX與發布

Documents專案與SQL infrastructure分開，只接受BookFilePlan。沿用A4、PMingLiU、14／12／10pt、指定行距、217灰底表頭、表頭重複、表格列不跨頁、學校章節及頁面分隔。表格內容已由BookModel決定，adapter不重新判斷資格或改值。

DOCX產檔只宣告版型字型，不等於驗證每個字元實際可顯示。全部DOCX及sidecar先寫入同一私人暫存目錄，再原子發布新目錄；第2檔失敗時不留下半套成功輸出，不覆寫既有結果。命令不寫DB，Committed固定false；0為完成，2為有選校診斷，3為參數／既有輸出／EmptyScope，4為技術錯誤，6為快照不符。

以實際部署的文字處理器及PMingLiU資源作逐頁視覺驗收；OOXML的字型名稱、表頭重複或行不跨頁屬性不能代替無缺字／截字的實際證據。

## I10證據與未完成項目

312項一般測試、43項容器測試通過，Release build／publish零警告零錯誤。顯示規則先得到19項有效RED後實作通過；另有0／1／10／11校、不連續ROWID、缺字型拒絕、缺授權不連DB、第二檔失敗清理及小型合成DOCX結構檢查。

全量新容器先匯入107,074來源，再用正式帳號以外的唯讀測試帳號查149校；原ExportDoc SQL逐校／院產生獨立expected，核對所有查詢值、重複次數、校／院／行政排序及全部BookModel顯示欄位。結果為149校、規劃15檔、469筆沿革、223校區、2,479行政主管、465學院、3,255筆實際院系主管及264其他單位列。表與配號沒有因書冊查詢改變，來源處置守恆，容器確認移除。

最新私有結果為`book-full-query-i10-diagnostic.json`及其`-book/`；first為初版驗收範圍未對齊的失敗紀錄，不當作成功。診斷版已保存原查詢期望集並通過；SQL查詢50.453秒只是單次量測。正式資料庫僅SELECT取得7筆校序字典、79筆組織對照與35筆學制顯示對照，沒有正式功能驗收或寫入。

[I10證據](evidence/implementation-book-query.json)不含原始資料或授權。仍須完成可用授權／字型的完整DOCX、逐頁渲染與長內容邊界，以及WI09四命令整體驗收、剩餘匯入欄位等價、提交瞬間網路故障與QA結案。


## I23：依賴失敗的實際命令驗收

[BookCliDependencyDatabaseTests](../../../src/ulist-cli/tests/IPWeb.Ulist.IntegrationTests/BookCliDependencyDatabaseTests.cs)以新容器與fresh publish CLI驗六種反例。缺UNIVERSITY_TYPE或BUILD_TYPE選校字典時，依原INNER JOIN回EmptyScope／exit3，來源校仍保留1筆；缺必要校區表回SQL208、缺組織SEQ欄回SQL207，均BookDatabaseFailed／exit4；缺授權或字型各回明確資源錯誤／exit3。所有dbo列、ledger及配號前後相同，未留下DOCX、成品或暫存目錄。

為使SQL反例通過前置字型檢查，測試明示使用現有開放字型DejaVu Sans及免費測試key；全部在Render之前結束，不代表PMingLiU／完整授權／渲染已驗收。產品預設版型沒有變更，未分拆大型文件規避免費限制。[I23證據](evidence/implementation-qa-book-dependencies.json)補足B06，其他完整書冊案例仍保留未完成狀態。


## I24：完整舊元件相容性調查

[調查](book-renderer-compatibility.md)已用舊有效授權、原樣擷取的文件建立邏輯及I14完整BookModel，實際產出15份／149校DOCX，714表／48,076格及文字順序比較通過。它是私人探測，排除了新版FontFile檢查，不能當目前CLI或字型渲染驗收。舊版直接套用目前adapter仍有CS0246與NU1701，產品沒有降版或抑制警告。

下一步可用既有OpenXML套件保留同版型，消除新增商業授權相依；必須同步核對內容、資源／CLI契約及錯誤恢復。PMingLiU宣告與真正渲染應分開，不將字型名稱存在於XML當成可視輸出已驗證。

## I25最新執行證據

[I25摘要](evidence/implementation-book-docx.json)與[案例對照](qa-case-evidence.md)記錄348項一般／77項新容器測試、15份／149校真正CLI書冊、714表／48,076格內容核對及第2檔真實EIO後完整重試。跨校交錯造成的BookSnapshotChanged已修正；沒有改校內順序或重新查詢每校資料。B02／B03／B04／B08補足，B07／B09仍缺實際字型與逐頁證據。原始資料清洗沿用I14，本批重跑完整標準套件至容器及DOCX，正式庫未存取。
