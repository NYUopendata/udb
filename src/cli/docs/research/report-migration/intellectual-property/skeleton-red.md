# 第一輪：骨架與 RED

Contract 1.0.0 在填充前鎖定；expected-graph.json 由契約產生，非從實作反推。architecture.py 以 exclusive-create 寫出基準，禁止重新執行覆寫既有expected。

## 建置與測試

- build skill：CLI及研4測試專案建置成功，event correlation `76e4eb7b-50c0-4216-b8d8-3d59af4ab850`；記錄 `/tmp/build-log-5blirqqr.json`。
- 初次骨架建置的測試fixture漏填 SourceManifestPath，修正後建置成功；編譯失敗不計入RED。
- test skill完整第一輪：29項，28 failed、1 passed、0 skipped，正常編譯後執行，event `d72153c8-12cd-4688-9284-38d29f4d7f34`；記錄 `/tmp/research4-red-round1-complete.log`。
- 失敗原因為stage／adapter骨架尚未填充，正向成功、業務值、警告、錯誤碼及寫入次數斷言不符。通過的1項僅介面形狀控制組，不能算業務完成。
- B18真實兩輪及rollback仍須隔離SQL長期驗收器，不以fake port替代。

## 骨架架構審查

使用既有MSBuild collector與Roslyn execution scanner，3個專案semantic errors=0。28個本slice型別、7個binding、46個scoped call／construction／delegate facts。

`skeleton-graph.json` 與expected的型別集合、七階段輸入／輸出及唯一Executor使用同一Definition皆相符，判定 PASS_STRUCTURAL_ONLY。查詢、provider及command實際呼叫目前仍未填充，不宣稱runtime可達或SOP14完整通過。此狀態允許進入第二輪填充；填充後必須另產observed並驗證真實呼叫、責任與效果。

工具輸入 `/tmp/research4-skeleton-roslyn-inputs`，完整輸出 `/tmp/research4-skeleton-roslyn.json`。長期scope事實保存在本目錄，不依賴巨型暫存圖作唯一證據。
