# 教師查詢資料產製

`create-material-view`遷移[FrmTeacherQuery.Import](../../../ImportExcel/Ulist/FrmTeacherQuery.cs)，將系／院／行政三路正常教師整理到`SYS_RPT_TEACHER_QUERY`。不是CREATE VIEW，不依賴expertise-diff，不處理網站發布或人工校稿。

## 選定批次與命令

```sh
ulist create-material-view --mode preview \
  --year 114 --semester 1 --section first --source all --batch <import-batch> \
  --connection-env ULIST_TEST_CONNECTION --result-dir /private/new-material-preview
```

本期使用import的selection／row map，學校本身的IMPORT_TYPE及所屬period年度／學期也必須吻合，不掃同年度section的所有修訂。支援first／second／third與HEDB／TVEDB／all；資料不必ACTIVE=Y。不同來源教師各自獨立，同姓名／外部ID不合併。

改為`--mode commit`寫入資料與收據。可加`--snapshot <ContentHash>`鎖定preview檢閱的完整內容；不是任意版本名稱或檔案hash。參照字典、來源欄位、投影資格及規則會影響操作身份。

## 原碼篩選及投影

| 條件／欄位 | 系聘 | 院聘 | 行政聘 |
|---|---|---|---|
| 教師角色 | Teacher | Teacher | Teacher |
| 國私立與學校類型字典 | ACTIVE=Y的inner join | 相同 | 相同 |
| 職級字典 | LEFT JOIN，允許缺值與停用 | 必須ACTIVE=Y | 必須ACTIVE=Y |
| 學制資格 | 至少一筆可join SYS_SYSTEM_DET | 不需要 | 不需要 |
| 單位名稱 | 學系名稱 | 學院名稱 | 教師ORGAN |
| 專兼任原值 | DEP_TEA.REGULAR | COL_TEA.REGULAR | UNI_TEA.REGULAR |
| 網址 | 學系WEB_ADDRESS | 學校WEB_ADDRESS | 學校WEB_ADDRESS |
| ISCED／學系碼 | ISCED_ID／SQL前4碼 | 空字串 | 空字串 |

Full／Part以原SQL collation判斷成專任／兼任，其他值顯示空字串，POSITION保留原值。原DataRow.ToString將SQL NULL轉成空字串的行為保留。TRANSFER、RANK、EXPERTISE及教師IMPORT_TYPE照原值映射。全部28欄包含生成鍵、YEAR、CHECK_STATUS=N、ACTIVE=N與Robot操作欄位。

三路篩選由`TeacherMaterialEligibility.Apply`明示；不以同一條職級規則覆蓋不同路徑。主管、WRONG、無關聯、缺必需字典、缺學制均保留Excluded及具體原因，不從結果消失。系聘缺職級仍可產製，RANKNO空字串。

原系聘JOIN多學制再DISTINCT，沒有輸出學制欄位；新版用EXISTS判斷資格，避免增加相同聘任的投影數。每個來源列與實際聘任仍保留。不同字典投影標籤照原SQL保留所有組合，並列LegacyDictionaryVariants診斷；完全相同的字典投影值依SQL DISTINCT只保留一個值。沒有用MIN任選標籤，也不將可產製的多標籤列改成拒絕。

投影身份包含教師／聘任／父關聯的RPT_SEQ及字典標籤組合hash，避免將不同來源或聘任合併；SourceRowId另保留原始追蹤。同來源在不同字典／聘任組合出現多筆時，報告分開顯示來源數及投影數。排序沿用原SQL：校碼、國私立降序、校型、學系碼、單位名稱、專兼任降序、轉任、職級序、姓名，再以投影ID穩定同序結果。

## 儲存限制與交易

實際schema的EXPERTISE只容納250個UTF-16字元、RANK20字、TRANSFER20字等，超出時該投影Rejected並保留原值與欄位原因，不截斷。isced_id是Big5 varchar(10)，依位元組容量與可編碼性檢查；不能用10個Unicode字元冒充10bytes，也不把無法編碼的內容變成問號。

[04-material-ledger.sql](../../../docker/ulist-import-mssql/04-material-ledger.sql)是容器初始化用的三張CLI表：操作收據、投影對應、選定產製操作。產品命令不執行DDL。

寫入前在同一Serializable交易整批重讀快照，內容或字典已改變則回衝突。配號、28欄資料、對應、收據、報告archive及selection共同提交或回滾，與import使用相同交易應用鎖。沒有逐筆查詢字典。

同次操作重送回原收據，不append。scope已有另一產製操作時，須明示`--replace-operation <目前OperationId>`；替換只原子更新選定操作，歷史產製列與人工已檢核／公開列保持原狀。下游讀取本CLI選定結果時須透過selection＋row map及provider取得，不能直接掃整張查詢表當本批結果。多來源目前選定不同操作時，分來源明示替換，不能猜測替換範圍。

每個選定provider至少須有一筆可寫候選，意外0列不得把既有選定結果變成空集合；preview仍完整報告排除原因。不同section獨立選定，不能清掉其他期或其他版本。

## 結果及恢復

輸出teacher-material.xlsx五張sheet：Summary、Selected、Excluded、Rejected、Issues；另有run-result.json、snapshot.json、material-receipt.json、material-row-map.jsonl及xlsx hash。快照含必要來源資料與全部比較字典，存私人目錄，不加入Git。Excel外來資料一律文字儲存格，不執行公式。

preview只讀，不配號、不寫目標表。commit先將完整報告封存於交易，再發布到結果目錄。發布失敗回exit5／Committed=true及OperationId；同scope加`--operation <OperationId>`直接恢復原報告，不重新查現在字典或寫入。既有相同報告不重寫，異內容不覆蓋。

exit0為無issue完成，exit2為有儲存拒絕或字典多標籤診斷；Excluded與issue分別計數。exit3參數／契約錯誤、exit6明示替換或快照衝突、exit4技術失敗；提交結果無法確認時Committed=null，不能誤報已回滾。

## 等價證據的範圍

純規則測試以原碼的三路差異及字面expected為準；容器測試涵蓋28欄、複數學制／聘任、字典多值、並行重送、快照衝突、替換回滾及section隔離。完整來源回放使用[原查詢SQL對照](../../../docker/ulist-import-mssql/expected/teacher-material.sql)：只加入期間參數及選定批次條件、外層字典文字轉Unicode方便Python無損讀取；保留三路原DISTINCT與篩選。生成鍵／時間以row map、配號及格式另驗證，不拿計數取代業務欄位比較。

字典唯讀collector先將Big5 varchar文字CAST成nvarchar再交給Python，避免驅動字元解碼造成亂碼；容器初始化後必須逐欄回讀比對。未執行原WinForms的UI或吞例外流程，原SQL對照不等於整支舊程式執行。


## I9完整來源驗收

在獨立容器先匯入107,074筆來源，再處理89,274筆教師／主管來源：69,778筆產製、19,415筆排除、81筆因實體儲存容量拒絕。21個業務欄位、重複基數與原SQL完全一致，業務排序也一致；另外核對生成鍵、狀態、時間、配號與投影對應。唯讀preview、保留人工其他section資料、已提交報告恢復、重送不新增及容器移除均通過。

最終回放為私有`material-full-i9-final.json`，使用修正後的Unicode字典，並獨立核對223筆校區的縣市代碼。元培4筆公函補值仍按核定跳過並保留原因。教師產製／提交／恢復105.219秒是單次量測，不作SLA。查詢曾因錯估基數與重複掃描逾時；拆開來源保留與主投影、將字典及學制資格先集合化，再以HASH JOIN等查詢選項執行，未更改原篩選語意。

[I9證據摘要](evidence/implementation-teacher-material.json)保留程式與私有產物hash；[Unicode更正](reference-unicode-correction.md)說明I6～I8及I9中間回放的CITY fixture限制。這不是所有匯入欄位、書冊或COMMIT瞬間網路故障的完成證明。


## I21：職級、中文姓名與同序資料

原FrmTeacherQuery第201～202行以校碼、國私立降序、校型、學系碼、單位名稱、專兼任降序、轉任、職級序、姓名共九欄排序。職級序來自字典文字DATA_ID；沒有轉成數字，因此`10`在`2`前。九欄相同時原碼沒有額外順序保證，新版以來源投影身份穩定排列，不把它誤稱為原碼指定的先後。

[MaterialOrderingDatabaseTests](../../../src/ulist-cli/tests/IPWeb.Ulist.IntegrationTests/MaterialOrderingDatabaseTests.cs)用同一容器執行獨立原SQL，核對九欄排序序列，並在同序群組內比較全部20個文字欄位及重複次數。反例包含職級10／2與相反姓名順序、林甲／陳甲，以及兩個同名且全部排序值相同的教師。最後兩筆仍有獨立來源鍵，連續兩次新版查詢順序相同；不要求舊SQL對同序鍵任選的順序也相同。既有Full／Part、ISCED前4碼及NULL測試仍保留。
