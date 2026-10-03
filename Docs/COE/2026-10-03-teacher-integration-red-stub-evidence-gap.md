# 教1-2 十個 RED 案例 stub 證據補救

狀態：root 核准 remediation RED 後，同10個原測試已 GREEN；最終 closeout PASS_WITH_DISCLOSED_LIMITS、本地commit `3c7c305ffa`。不得視為原始 test-first 已符合新增門檻。

## 範圍與根因

教師初次 fill 前有實際編譯並執行的 RED，但 provenance 4、reader 5、JSON provider 1 共10例使用 `NotImplementedException` stub；讀取新增 SOP 1.19.1 後確認不符合「stub 不以未實作例外代替行為斷言」門檻。當時有 TRX 並不等於證明契約行為的有效 RED；此次缺口不是編譯錯誤被誤當執行結果。

Rules45為實際集合斷言失敗；output guard1、日期／relative path／overwide3、shared request1與Period SQL projection2亦有明確斷言。CLI duplicate option與原生Period Dapper例外屬已定位的行為repro，不改寫為完整新gate證據。首輪已排除的IPAC013 compiler failure仍不計RED。

## 補救方式

- 保留 historical_sequence_gap，不改寫歷史，不以隔離重跑追認原本完全合規。
- 原3個長期test檔保持byte相同；隔離source副本只替換3個boundary行為：provenance bypass回傳空snapshot、reader固定1列、JSON provider回傳成功但不寫檔。
- 指定原10個案例；後加relative／overwide及其他測試不擴入本次補救範圍。
- 保存snapshot hashes、build成功、discovery、完整logs、testprocess exit、TRX及逐案原因；root核准有效RED後才以現實作做GREEN。
- 正式worktree runtime不改，既有隔離DB驗收不重跑、不reset；證據相互獨立。

## 預防

後續逐張採SOP 1.19.1 Behavior RED gate；禁止只依工具FAILED或外層event exit判RED，禁止NotImplemented stub作行為證據。原test-first時序缺口與補救驗證分開記錄。

## 補救結果

隔離build 0error、discovery精確10例、RED10個預期Assert失敗且test exit1；root逐項審核後批准GREEN。原3test bytes不變，3個stub填回現實作且hash與正式worktree相同，GREEN10/10、0skip、exit0。完整TRX/log/hash與逐案身分見 `src/cli/docs/teacher/report-migration/teacher-integration/red-remediation-evidence.json`。build的50個既有其他test nullability/analyzer warnings未改動，本批無新增compiler error。

## 其他驗收結論

Root獨立審讀runtime、report oracle與兩個task runners並核hash；亦以唯讀方式查驗隔離庫116,199列、SEQ116,198、retry前全部列hash與receipt一致。驗收主體 PASS_WITH_DISCLOSED_LIMITS：首輪stdout未保存、只讀recovery，formal reference NOT_RUN。此結論不取代本頁RED補救gate。
