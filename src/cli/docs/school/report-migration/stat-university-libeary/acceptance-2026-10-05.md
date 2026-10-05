# 校5資料驗收

範圍為[source-facts.json](source-facts.json)指定114學年度圖書館統計原件：147校、23項、每次3,381目標列。NPOI zh-TW與全部3,528個numeric顯示無差異，原件/copy SHA前後一致。未驗112/113或綜合workbook，未連正式DB。

契約0.1.0／Expected先鎖定，82.NET＋14Python有效assertion RED經root Gate B review後fill；原初1例index例外不計有效RED，保留後續count assertion重跑及snapshot。格式化保證C# token不變，完整solution1,916pass／1既有skip、5份unique TRX；Python376pass＋28subtests。真Roslyn30types／7bindings／280calls／0semantic/error，Expected SHA維持`a1c8f191dfc3b82989aa32b204866f0c27990a496a44b66a6f8325c8aa8c984b`。圖譜不能替代behavior證據。

隔離驗收環境：`udb-acceptance-school5-20261005`／`IPWEB_SCHOOL5_20261005`／`127.0.0.1:14371`。13欄沿歷史ERD，RPT_SEQ identity(101,3)為離線overlay；MIDEA與COUNT nullable，PK RPT_SEQ，正式identity/schema未驗。147校及额外duplicate參照皆synthetic，非正式資料。

- JSON 3,381列，原件XML oracle逐13欄及23項COUNT合計相同；DB rows與SEQ不變。
- round1新增3,381列，SEQ1→3,382；round2新增3,381列，SEQ3,382→6,763。全程無reset。
- 真CHECK拒絕STAT令SqlBulkCopy失敗，既存6,763列及SEQ6,763全部不變；identity空號保留。
- 同庫移除本次CHECK後retry新增3,381列，final10,144列含sentinel、SEQ10,144。13欄、數值合計、audit process window、business key與identity各自通過。
- schema、PK、identity定義、reference前後不變。inactive／old source學校保留；missing空字串、duplicate首筆為兩候選之一且Trim、SQL injection樣字串未匹配。duplicate沒有ORDER BY，不承諾選哪一筆。

Root獨立以openpyxl原件及legacy regex映射重算JSON與三SQL成功批次，全13欄／23sum／rollback／schema／reference／sentinel PASS。證據 `root-independent-review.py`與`root-independent-review.json`納封存。

[receipt](acceptance-receipt.json)及[evidence manifest](evidence/manifest.json)保存raw SQL、process argv/exit/stdout/stderr、JSON／before-after／TRX、原stub/test snapshot與獨立oracle。`/tmp/udb-school5-evidence/`為本輪工作證據根。

核准差異：完整23項source profile（缺格／異質項目數／空批次在SEQ前失敗），atomic SEQ＋bulk，ReadSource每item clock/lookup materialization，manifest與numeric/structure guards及structured error。Public查詢語意由slice獨立參照保留，未使用shared v3 active/nonold过滤。正式發布、正式DB/reference驗收、其他來源不在本次完成範圍。
