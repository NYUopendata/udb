# PR #326：研五 schema 與研一失敗收據修正

## 基準與問題

基準為 `796aa324c18f0bfc2083b9c9dd639870c86c721d`，工作樹為 `/home/cys/core/projects/udb-research`。本輪開始時工作樹乾淨，遠端研究分支與本機一致。

- [研五 DOLLAR 型別漂移](https://github.com/NYUopendata/udb/pull/326#discussion_r4332127082)：舊 gate 只驗 identity 與15個文字欄 code page；int 漂移為 real 時可能將16777217轉成16777216。
- [研一 PreparedRowCount](https://github.com/NYUopendata/udb/pull/326#discussion_r4332127126)：PrepareWrite成功但Commit失敗時，回報準備筆數為0。
- 先前研四討論已由最新review標記resolved；本輪不重新開啟或改寫舊證據。

## 修正行為

研五在配置SEQ_RPT前逐欄檢查20欄名稱、順序、型別、長度、precision／scale、nullability、identity、code page及computed。依既有ERD與contract保留6個nvarchar欄位，max_length以UTF-16位元組核對；DOLLAR須為int。不符回報TargetSchemaMismatch，不配號、不寫入、不提交。

研一失敗結果從成功的PrepareWrite trace取得PreparedRowCount。PrepareWrite之前失敗仍為0；Commit失敗保留已準備筆數、原錯誤及失敗trace，Persistence仍為null。

未改來源Excel、業務映射、七階段definition／executor或Expected Graph；未部署、未連線或寫入正式資料庫。

## 驗證

- 研五單元有效RED：舊實作13失敗、3通過；新實作16項全通過。案例涵蓋欄數、名稱、順序、型別、長度、精度、scale、nullable、identity、code page與computed漂移。
- 研五真實SQL有效RED：9種漂移中7種未被正確拒絕，包括DOLLAR real。修正後11項SQL案例全通過。
- 研一有效RED：SQL約束例外與輸出檔競爭建立兩種Commit失敗均重現Expected 12／Actual 0；修正後2項全通過。原有前段失敗案例另核對PreparedRowCount為0。
- 研一輸出檔案例在初始路徑檢查之後、讀取學校參照時建立檔案，確實到達Commit；既存檔案內容保持不變。
- `dotnet build src/cli/IPWeb.AccountingImport.slnx --no-restore --verbosity quiet`：0 errors、77 warnings。
- `dotnet test src/cli/IPWeb.AccountingImport.slnx --no-build --no-restore --verbosity quiet`：2278通過、33條件式略過、0失敗；含architecture／analyzer測試。
- 使用顯式本機master連線獨立執行研五與研四SQL測試：21項全通過。研五驗證兩輪Int32 min/max與16777217、Unicode內容、identity、schema拒絕後既存資料與序號不變，以及真實bulk失敗回滾／重試。
- SQL使用一次性SQL Server 2022容器，只綁127.0.0.1隨機埠；每個案例使用其GUID資料庫，案例結束後刪除。容器及臨時連線設定已移除。
- `/tmp/udb-pr326-venv/bin/python -m pytest src/cli/tests/python core/operations/import-acceptance-db/tests -q`：621項與57個子案例通過。
- `git diff --check`通過。

本輪不重跑歷史全部Excel或正式參照快照；GitHub review與approval狀態以遠端最新狀態為準。
