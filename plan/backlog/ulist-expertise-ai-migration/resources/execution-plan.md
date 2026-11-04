# 學術專長AI遷移執行入口

設計與執行約束：core/design/ulist-expertise-ai/migration-plan.md。
驗收規格：core/design/ulist-expertise-ai/acceptance-spec.md。
閱讀投影：view/ulist-expertise-ai/migration-plan.md。

已選定C01–C16、E03、E05、E08、E14、B04；其他全部暫緩。
已授權依兩份文件實作並按邊界原子提交；已執行隔離測試DDL；尚未執行正式DDL、真實API、成果匯入或部署。以下為人工追蹤，不取代runtime狀態。

- [x] W01 基準凍結（evidence/w01-baseline.json；40 Python／608 CLI一般測試通過）
- [x] W02 等價契約與fixtures（160個合成oracle案例；.NET等價驗收待W05/W07）
- [ ] W03 三張AI表、選定欄位與ERD（W03a隔離SQL通過；網站相容待驗）
- [ ] W05 Domain與策略（W05a/b完成146個oracle案例；封包解析與策略接線待驗）
- [ ] W06 SQL儲存、恢復與執行器（W06a設定／快照、W06b1–b3原子prepare及W06c1協調鎖完成；W06c2a–c收據檔案、Started及Finish保存完成；W06d RESULT彙整儲存完成；166項SQL、846項一般測試通過，COMMIT斷線對帳、封包重播與實際派工待接）
- [ ] W07 API adapters與逐次費用
- [ ] W08 CLI與審查Excel
- [ ] W09 新案關聯、E03來源契約及E05來源欄
- [ ] W10 E08派工與完成數
- [ ] W11 B04既有Python成果承接
- [ ] W12 選定範圍驗收與部署演練
- [ ] W13 正式切換與成果承接收據
- [ ] W14 E14 Python正式入口退役

暫緩：W04歷史關聯修復；AC04不列本次驗收。其餘驗收見acceptance-spec.md的AC01–AC17。
完整暫緩清單見主文件第1節，均不作本次前置依賴。
