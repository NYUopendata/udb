# 書冊產出元件相容性調查（I24）

本頁保留I24調查當時的狀態。I25已依此結果改用[OpenXmlBookRenderer](../../../src/ulist-cli/src/IPWeb.Ulist.Documents/OpenXmlBookRenderer.cs)；目前產品介面及驗收邊界見[書冊說明](book.md)。下列舊產品相依不代表目前仍需GemBox授權。

本輪完成私人相容性與完整內容探測，沒有更換產品依賴或將完整書冊驗收結案。前一commit為`27d8c2c32`；產品仍使用GemBox.Document 2026.10.123，64案例仍58已證／5部分／1未證。

## 實際問題與證據

原授權可用於舊GemBox.Document 25.3.30.1365，但不能直接把當時產品套件降版：在.NET10連結原樣GemBoxBookRenderer（commit `52496412d`的`src/ulist-cli/src/IPWeb.Ulist.Documents/GemBoxBookRenderer.cs`）建置，出現NU1701相容性警告與CS0246（舊版沒有FontFile）。I24沒有壓掉警告，沒有改產品專案設定。

將同一檔的ValidateLayout、CreateDocument、CollegeNumber原樣擷取至私人探測程式，排除依賴新版FontFile的建構子與Render前置字型檢查後，文件建立部分可編譯。以System.IO.Packaging 10.0.2補足舊組件在.NET10的封裝相依，實際執行完整BookModel成功。這個程式不是產品CLI，不聲稱已驗證相同字型檢查、授權邊界或.NET10套件正式相容。

| 項目 | 實測結果 |
|---|---|
| 輸入 | I14同容器連續驗收的BookModel，SHA-256與原封存摘要一致 |
| 產出 | 149校、15份DOCX；原本每10校分檔，使用有效舊授權 |
| 完整表格核對 | 714表、48,076格，包含表頭、列／欄順序及正規化換行後的完整文字 |
| 全文件文字核對 | 466,300字元順序一致；此項只排除CR／LF／TAB等結構字元，沒有trim或改寫一般空白 |
| 字型 | 15份皆宣告PMingLiU，未嵌入字型；沒有進行字型渲染或頁面驗收 |
| 未執行 | 產品CLI存檔、目前新版GemBox存檔、逐頁視覺比對與完整書冊故障重試 |

獨立Python verifier從BookModel建立完整文字順序與逐表逐格期望，再讀DOCX的word/document.xml比較。表格換行比較與全文件純文字比較分開，不能用文字相同推論段落、分頁或字型呈現相同。沒有套用其他字型、免費切碎文件或降低來源數。

## 資料與授權邊界

整個探測沒有資料庫連線。真實書冊、BookModel與私人程式在權限700目錄，產出DOCX為600；Git只保存摘要與hash。原授權從既有ExportDoc.cs讀取到0600暫存檔，子程序只收到檔案路徑，執行後刪除；stdout沒有授權值、教師文字或書冊原文。

[證據摘要](evidence/implementation-book-renderer-compatibility.json)記錄原樣連結失敗、建立部分編譯、完整存檔、內容比較及私人產物hash。這些研究證據不能把B02／B03／B04／B07／B08／B09改為已證。

## 下一個實作邊界

使用者要求的是FrmQueryBookByGemBox功能與邏輯等價，沒有要求新版商業套件或購買新授權。專案已使用DocumentFormat.OpenXml 3.5.1；下一步以此套件實作DOCX adapter，保留既有BookModel、選校、順序、PMingLiU宣告、A4與原版型。可由本輪已驗證的完整DOCX及原碼提供內容／OOXML對照，但逐頁比較仍以實際渲染為準。

這會消除新版商業授權相依；不是將舊net30套件的警告隱藏或直接納入產品。產生指定字型的DOCX與實際安裝字型後渲染應分清楚：不能因產檔主機沒有字型就擅自替換名稱，也不能把字型宣告當缺字／截字已驗證。書冊資源與參數契約若因此調整，須同步更新CLI說明、測試、驗收與交接；不改匯入／教師兩命令或既有資訊公開CLI。
