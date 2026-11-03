# 全欄位HTML編碼拒絕規則（I36）

使用者指定完成全欄位檢查，並明確核定補齊完整編碼：`&amp;`、`&nbsp;`、`&#123;`、`&#x4E00;`。具名規則為[HtmlEncodingMustBeAbsent.Apply](../../../src/ulist-cli/src/IPWeb.Ulist.Domain/Rules/HtmlEncodingMustBeAbsent.cs)，RuleId為UL-R26。

## 判斷內容

保留使用者原式能辨識的片段：

```text
(?<!&)(?:\b(?:[a-z]{2,8}\d{0,2})|#[0-9a-f]+);
```

原式排除了前一字元為`&`的起點，會漏掉完整的`&amp;`。依使用者回覆，另外拒絕以下完整形式，大小寫命名、十六進位x／X皆納入：

```text
&(?:[A-Za-z][A-Za-z0-9]*|#[0-9]+|#[xX][0-9A-Fa-f]+);
```

兩組形式任一命中就拒絕，皆以分號結尾。命名形式按外觀辨識，不依HTML實體名冊篩選；原式能命中的`amp;`、`#123;`等缺少前綴的片段仍拒絕。不解碼、不刪除或替換原文。一般`&`、網址查詢參數、中文分號及HTML標籤本身不因本規則拒絕，其他既有欄位規則仍可另行判錯。本規則不是通用HTML清理器。

## 檢查與結果邊界

- CLI在標準套件結構及來源雜湊驗證後，逐列掃描12表共255個欄位位置（包含來源及版本欄）。欄位名稱來自標準schema，不建立容易漏欄的獨立清單。套件中無效的來源身份或版本可能先由既有結構檢查拒絕，不能宣稱這些結構錯誤都會進入UL-R26報告。
- 掃描在primitive轉型、父關聯選取、重用代表列及正常／WRONG投影之前；未投影到DB的欄位仍檢查。同列每個違反欄位各一筆問題，同一格多個編碼只列一筆。正規表示式設有限逾時，逾時為無法確認並拒絕，不視為通過。
- 處置為Rejected；命中來源不產正常或WRONG業務候選。被拒父資料的子列依原有關聯失敗流程處理，不製造孤兒正常資料。其他獨立合法列繼續匯入。
- 問題保留來源列識別碼、欄名、UL-R26、ERROR_HTML及檢查位置。commit時保存於ULIST_IMPORT_ISSUE及來源處置ledger，結果Excel的Issues／Rejected提供來源座標。沒有有效業務鍵的拒絕列不虛造SBR_IMPORT_ERROR資料鍵；原文仍在輸入套件與provenance。
- validate產報告且資料庫零異動；commit結果與拒絕清單一起封存，同批重送不重查、不重寫。既有已提交收據保持原封存結果。
- Python只沿用既有trim／NULL清洗；本次沒有把HTML判斷或解碼放進Python。未新增DB查詢，正式DB禁止寫入，功能驗收僅用容器。

## 驗收

[一般案例](../../../src/ulist-cli/tests/IPWeb.Ulist.UnitTests/HtmlEncodingImportTests.cs)逐一注入255個欄位位置，核對逐欄錯誤及拒絕；另驗完整／片段編碼、一般文字、同列多欄、拒絕學校與後續重用來源不能略過檢查。

[合成來源產生器](../../../tools/ulist-normalize/tests/build_special_text_fixture.py)以`--html-encoding`產生原始Excel，執行真正normalizer，保留4位含編碼教師及1位合法教師。[CLI容器案例](../../../src/ulist-cli/tests/IPWeb.Ulist.IntegrationTests/ImportCliProcessDatabaseTests.cs)讀實際Excel依序驗validate、commit與重送；4列拒絕、5欄錯誤、1位合法教師，核對資料庫、結果Excel與重送不變。合成輸入不替代13份原始資料的全量回放；QA-01及全量驗收仍待完成。

原legacy與其品質oracle不變。這是使用者核定的來源拒絕規則，不能由舊品質oracle的正常候選集合反推拒絕資格。執行結果見[I36證據](evidence/implementation-html-encoding-i36.json)。
