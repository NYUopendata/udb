# Review Excel 匯出契約（W08b）

依 D14、D17、AC10／AC11／AC15。固定 Python `096546cfc` 的 `report.export_production` 為正式報表基準；不採回測報表、混淆矩陣或歷史人工標籤。

- 「正式檢核」19 欄與中立／AI／人工分區、G3 凍結、篩選範圍及標黃原因沿用基準。13 組合成案例以 Python 獨立產檔後逐欄讀回，.NET 比對欄名、值與標黃判準；不比較 XLSX 二進位。
- 新 prepare 從 QC.UNIT_NAME、學校 UNIVERSITY_ID 凍結單位及學校代碼；參與來源 hash，不進 API 輸入。舊快照缺欄維持 NULL 且正規 JSON 不增欄，不補查現況、不重算舊 RUN_KEY；報表缺值留空。
- export 以同一短唯讀交易讀完整 RESULT 集合，重算並核對既存分類／備註彙整；交易完成後才產檔。不取得執行鎖、不呼叫 HTTP、不寫 QC／QCT／AI 資料。
- 人工分類及人工備註預設留空。保留「閱讀說明」「執行摘要」，另列「逐選項備註」以保留多選 job 的狀態、備註、支持與引用；不新增 school 格式或採納入口。
- 外部文字寫為 InlineString；年度為數字。公式樣式文字不得成為 Excel formula。超過儲存格容量或含無法表示的 XML 字元時停止發布，不仿原 Python 靜默刪字／裁切；原文快照與既有檔案保留，回 ReportPending。
- 先寫同目錄私人暫存檔並 flush，再發布。既有檔案預設 ExportExists；明示 overwrite 才保存完整原檔備份後替換。產檔失敗不得覆蓋人工內容，暫存清理僅限本次檔案。
- Unix 新檔發布使用同目錄 hard link 的原子排他建立，目標存在即失敗；Windows 使用原生不覆寫 move。禁止回退到會覆寫既存檔案的行為。此修正同時套用收據儲存，因回歸已實際發現 Unix File.Move(false) 並行時兩個寫入者皆成功。

證據界線：本輪包含 Linux OpenXML 結構驗證、公式安全、原檔保留／備份、並行發布及獨立 CLI 的非空 pending 案例匯出；不代表 Windows Excel 視覺驗收、16,720 案例全量驗收或 B04 歷史成果驗收完成。人工欄不由程式合併；覆寫前備份保留原填寫版本。
