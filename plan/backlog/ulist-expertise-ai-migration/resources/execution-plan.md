# 學術專長AI遷移執行入口

設計與執行約束：core/design/ulist-expertise-ai/migration-plan.md。
驗收規格：core/design/ulist-expertise-ai/acceptance-spec.md。
閱讀投影：view/ulist-expertise-ai/migration-plan.md。

2026-11-05依使用者調整：本輪完成C01–C16的CLI部分及B04承接工具。W09／W10網站整合與Windows網站驗收延後；W13／W14正式切換與退役另次作業，不列CLI完成前置。既有SQL資料完整性約束保留。
已授權依兩份文件實作並按邊界原子提交；已執行隔離測試DDL；尚未執行正式DDL、真實API、成果匯入或部署。以下為人工追蹤，不取代runtime狀態。

2026-11-05最新範圍決議（優先於下列舊工作包與契約）：本輪僅確保CLI可讀案、執行AI審查、保存結果、查詢、續跑及匯出。報價設定、費用／用量管理、收據功能與其新增驗收全部延後，不作執行前置。核價、費用核對、例外確認及交接可由人工業務流程處理，不再為此新增自動化。既有已提交且支援執行的內部紀錄保留，不展開移除重構；只修妨礙CLI完成作業的缺陷。網站、正式切換／退役及額外部署演練維持延後，不擴大本輪範圍。

- [x] W01 基準凍結（evidence/w01-baseline.json；40 Python／608 CLI一般測試通過）
- [x] W02 等價契約與fixtures（160個合成oracle案例；.NET等價驗收待W05/W07）
- [ ] W03 三張AI表、選定欄位與ERD（W03a隔離SQL通過；網站相容驗收依指示延後）
- [ ] W05 Domain與策略（W05a/b與W07a覆蓋160個oracle案例，156等價、4個依新備註規則差異；策略接線待驗）
- [ ] W06 SQL儲存、恢復與執行器（W06a–f設定／原子prepare／協調鎖／收據／彙整及COMMIT故障驗證完成；254項SQL、1179項一般測試通過；AI備註依使用者改為75字且禁止表情符號，W06g–k單次派工、收據恢復、job有限重試、共用停止、RUN狀態與受限排程已驗；W06l新增RUN狀態COMMIT故障已驗，W08c合成TLS跨程序CLI中斷及恢復已驗）
- [ ] W07 API adapters與逐次費用（W07a–e封包解析、白名單請求、單次HTTP、費用公式與收據到終態判讀完成；RUN重試排程已接，正式費率來源接線依最新指示取消本輪工作；報價、費用與收據延後）
- [ ] W08 CLI與審查Excel（W08a prepare/run/status、W08b review Excel/export已接；13組Python報表逐欄、非空pending匯出與覆寫備份已驗，W08c非空合成TLS中斷、續跑與退出碼已驗；W11k已接import-python與歷史查詢/匯出；W12a已驗37/16720案全流程；CLI剩餘缺口待盤點；Windows網站驗收延後）
- 延後 W09 網站新案關聯、E03／E05及EF／LOG整合
- 延後 W10 E08網站人工派工與完成數
- [ ] W11 B04既有Python成果承接（W11a連案31案例、W11b manifest逐檔hash27案例、W11c原生prepared/run簽章27案例、W11d分類成果38案例、W11e逐項備註40案例、W11f成果陣列/journal與逐案檔案27案例、W11g SQL目標快照24案例、W11h report合併14一般/12 SQL、W11i歷史快照及派工阻擋24一般/11 SQL、W11j提交/修復/COMMIT故障19 SQL案例通過；W11k CLI承接及歷史status/export新增14一般/7 SQL案例通過；正式manifest尚未驗收）
- [ ] W12 選定範圍驗收與部署演練（W12a完成AC14：37/16720案實際CLI、隔離SQL、合成TLS、續跑及Excel逐列驗證；僅盤點妨礙CLI作業的缺口；額外演練延後）
- 另次作業 W13 正式切換與成果承接收據
- 另次作業 W14 E14 Python正式入口退役

暫緩：W04歷史關聯修復；AC04不列本次驗收。其餘驗收見acceptance-spec.md的AC01–AC17。
完整暫緩清單見主文件第1節，均不作本次前置依賴。
