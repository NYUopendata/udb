# 一覽表書冊查詢與產製

I10已接通`creat-book`、一次批次查詢、BookModel及GemBox DOCX adapter；149校的查詢與內容驗收通過。**完整DOCX產製與實際渲染尚未驗收**，目前不能將WI08標為完成。

## 使用方式

```sh
ulist creat-book --year 114 --semester 1 --section first --source all \
  --batch <import-batch-id> --connection-env ULIST_TEST_CONNECTION \
  --layout src/ulist-cli/config/book-layout-v1.json \
  --universities-per-file 10 --license-env ULIST_GEMBOX_LICENSE \
  --font-dir /private/book-fonts --output-dir /private/new-books
```

授權由環境變數提供；指令只接收變數名稱，不輸出值。預設版型指定PMingLiU（新細明體），不偷偷替換字型。可選`--snapshot <ContentHash>`鎖定已檢閱內容。成功產物為每10校一份DOCX、manifest.json、snapshot.json與book-model.json；含來源資料，須置於私人目錄。

目前產品鎖定GemBox.Document `2026.10.123`，支援本專案.NET 10使用的netstandard2.0組件。舊`25.3.30.1365`只有net30資產，直接restore會產NU1701；產品沒有壓掉此警告或偷偷使用舊組件。四處舊程式是同一把授權，實測無法用於目前套件；已向使用者詢問新版授權設定位置與字型位置，不能把缺資源當作已驗收。

另有私有研究探測：舊組件加System.IO.Packaging後，可用原授權在.NET 10存出301段合成DOCX。這只是測試環境的特定API相容性證據，不代表已批准舊組件作產品依賴；可作下一步舊版OOXML對照或版型遷移的參考。沒有將授權碼放進新程式、報告或Git。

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

## 具名顯示規則

- `BookContactDisplay.Apply`保留空值／含NULL／「-」／含「無」轉「無」、一碼前段補0、忽略空連字號段，以及傳真「轉」換行分支。此規則也套分機，一碼分機依舊碼補0。
- `BookCampusContactDisplay.Apply`保留校區自己的括號與`#`格式，不用表格電話規則覆蓋；例如原分機「-」仍顯示`#-`。
- `BookJobTitleDisplay.Apply`依原順序簡化教務長、學務長、總務長、研發長、主任秘書。這會移除這幾種職稱的「代理」前綴；院長等其他職稱仍保留。沒有因文件建議而無聲修正原碼。

## DOCX與發布

Documents專案與SQL infrastructure分開，只接受BookFilePlan。沿用A4、PMingLiU、14／12／10pt、指定行距、217灰底表頭、表頭重複、表格列不跨頁、學校章節及頁面分隔。表格內容已由BookModel決定，adapter不重新判斷資格或改值。

缺授權、字型或字型無法顯示的字元明報失敗。全部DOCX及sidecar先寫入同一私人暫存目錄，再原子發布新目錄；第2檔失敗時不留下半套成功輸出，不覆寫既有結果。命令不寫DB，Committed固定false；0為完成，2為有選校診斷，3為資源／參數／EmptyScope，4為技術錯誤，6為快照不符。

字型與跨平台條件參考GemBox官方的[字型設定](https://www.gemboxsoftware.com/document/examples/c-sharp-vb-net-word-fonts/103)及[支援平台](https://www.gemboxsoftware.com/document/docs/supported-platforms.html)。小型免費模式DOCX的OOXML檢查，不等於付費完整書冊或實際字型渲染驗收。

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
