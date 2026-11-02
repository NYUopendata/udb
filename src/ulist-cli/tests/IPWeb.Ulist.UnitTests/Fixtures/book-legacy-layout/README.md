# 書冊合成基準

`plan.json`只有合成文字，不含真實學校或教師資料。11校分成兩檔，固定多校區、空欄位、換行／TAB／XML特殊字元／補充平面字元、長校院系名稱、同名學院與中文第十一院標號。

兩份XML是舊GemBox產生的`word/document.xml`，不是新版OpenXmlBookRenderer的輸出。I24 commit `52496412d`之前的GemBoxBookRenderer保留CreateDocument、CollegeNumber及ValidateLayout三個方法；I25私人程式原樣擷取它們，以既有舊授權及GemBox.Document 25.3.30.1365產生合成DOCX，再解出XML。私人程式使用System.IO.Packaging 10.0.2；未抑制NU1701，未將net30元件加入產品依賴。

`provenance.json`記錄輸入、舊renderer、擷取程式、XML及五個靜態版型資產的SHA-256。重新產生時須從該歷史renderer取得原方法、讀取本目錄BookPlan，以受控既有授權產檔，再由ZIP取出兩份document.xml；不能以待測的新renderer更新基準，也不能把授權寫入Git或對話。一般測試直接使用這些封存XML，不需要GemBox或授權。

產品Resources中的styles、settings、fontTable、webSettings及theme1亦從合成DOCX取得，只含版型資料。新版對舊輸出作必要的OOXML schema修正：移除table-style內不允許的pStyle及tblLayout，表格本體明示autofit、加入空tblGrid並修正屬性節點順序。測試僅正規化這些等價表示及無內容run，其他body文字、順序、格式、分節必須相等；另用OpenXmlValidator檢查新版文件。

Resources/.gitattributes保留這五個封存XML的原始位元組，避免Git換行正規化破壞provenance雜湊。舊輸出包含CRLF、重複CR與行尾空白，因此只對這五個生成資產停用Git空白檢查；C#及測試程式不適用。資產本身沒有因這項設定變更，OOXML schema及內容測試照常執行。

這份基準驗證內容及版型設定，不證明實際PMingLiU字型、分頁或無截字。實際渲染留在B07／B09驗收。
