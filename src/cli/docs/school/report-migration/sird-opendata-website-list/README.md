# 校14課程、採購及校務資訊公開網址

目前採共用Python＋JSON固定10文字欄，兩原件147列／441URL及原6/7欄報告完整保留，見[最新證據](physical-projection/README.md)。舊byte-copy manifest已不接受。

`sird-opendata-website-list` 保留114第三次高教74→222、技專73→219資料匯入，新增預設網址連線檢查與完整雙工作表報告。

ApplyBusinessRules 執行 HTTP 檢查，網路問題不排除資料、不阻擋匯入。ProjectResult 在 Commit 成功後匯出「問題資料」與「網址檢查明細」，保留原始完整列及具體原因。報表失敗時仍明示匯入已完成，請勿重跑匯入。

`--report-output <新檔完整路徑.xlsx>` 指定報告，省略時為正規化檔同目錄 `<stem>.url-report.xlsx`。不得覆蓋原件或既有報告；重複匯入須另給新報告路徑。`--skip-url-checks` 明示離線模式，仍匯出全部 `NotEvaluated` 明細。JSON preview 不寫資料庫，但預設會連線網址並寫新報表。

[目前契約](../../../contracts/school-sird-opendata-website-list.contract.yaml)、[HTTP／報表契約](http-report-contract-2026-10-06.md)、[本次固定格式驗收](physical-projection/README.md)、[歷史HTTP驗收](http-report-acceptance-2026-10-06.md)、[Expected](expected-graph.json)、[Observed](observed-graph.json)。[原資料匯入驗收](acceptance-2026-10-06.md)保留為歷史。

外部147校網站本次未實際探測；HTTP與Excel以受控localhost驗收。正式schema／identity／reference仍未核對，nonidentity hexkey−1與147合成學校參照屬離線設定，不代表正式部署完成。
