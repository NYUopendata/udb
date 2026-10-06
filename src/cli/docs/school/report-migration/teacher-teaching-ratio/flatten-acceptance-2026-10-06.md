# 校17共用Python結構轉換與完整離線匯入驗收

## 驗收範圍

JSON結構mapping→`normalize_excel.py`共用轉換→9欄flatten Excel→CLI JSON／隔離SQL，七份來源各自新增，不合併、不去重、不將修正檔視為覆蓋。

| Profile | 來源 | 原始／選取列 | 匯入主列 | 明細 |
| --- | --- | ---: | ---: | ---: |
| technical_raw | 技職司原始「校17」工作表 | 148 | 147 | 588 |
| higher_raw_113_2 | 高教司113下公告「工作表1」U:AF | 高教類別74 | 74 | 296 |
| higher_raw_114_1 | 高教司114上公告「工作表1」U:AF | 高教類別74 | 73 | 292 |
| technical_base | 技職司既有平面表 | 147 | 147 | 588 |
| technical_correction | 技職司修正平面表 | 8 | 8 | 32 |
| higher_113_2 | 高教113下平面表 | 74 | 74 | 296 |
| higher_114_1 | 高教114上平面表 | 73 | 73 | 292 |
| 每輪合計 | 七份獨立輸入 | — | 596 | 2384 |

高教原始檔左側112-1歷史區塊及其他工作表不匯入；兩份高教原表各74列技專類別保留於排除報告，共148列。另113／全的原始回填檔是不同版本，沒有改成113下或114上。

## 已核准的資料處理

- 技職原表第81列114上／1148：四項授課數空白、兩比例`#DIV/0!`，精確隔離。
- 高教114上原表第58列／1R04：四項授課數皆0、兩比例`#DIV/0!`，精確隔離。
- 上述兩列不補0；`validation-report.json`與manifest均保存完整實體原列、來源工作表／列號、排除類型及原因。非核准的缺值、錯誤或條件漂移拒絕，不泛用「停辦」或Excel error自動刪除。
- 高教兩期原件1195保持1195；已整理平面表1085也依原值保留。新碼由呈現機制處理，本次不改來源校碼。
- 442個所選公式（含OOXML shared formula）依同sheet anchor、範圍與相對座標展開後，確認為同列指定授課數之比例公式；保留原XML cache字串，不重算輸出。cache與授課數計算比例在目標百分點小數2位一致。缺cache、未知公式或不一致拒絕。

## 驗證結果

- A：mapping、修訂契約、Expected與來源政策先鎖定；46個.NET型別與7個stage binding維持原範圍。
- B：初始有效RED為16個.NET及23個Python assertion failures；配置控制案例原已通過。後續shared formula 4案例、競態exclusive create 1案例、完整轉換報告1案例、CLI實際表頭拒絕1案例另留RED→GREEN；不把後補案例倒填為初始RED。
- C：最終solution build成功；.NET 2977通過、1個既有未執行測試；Python 529 cases加28 subtests，共557通過。真Roslyn掃描46 types／7 bindings／660 calls，零結構錯誤。JSON config／report schema以現有Draft7 validator驗證其相容約束子集，未宣稱完整2020-12 validator驗證。
- D：新建`127.0.0.1:14384`／`IPWEB_SCHOOL17_FLATTEN_20261006`；149個模擬學校參照同時保留1195及1085，兩張目標表使用模擬identity(1,1)。00／01／02／03／90 SQL各執行一次；未執行04、reset或reseed。
- E：原始XML→flatten→JSON→SQL逐欄對帳；7份JSON無寫入、兩輪14批新增、7次第二表末列CHECK失敗完整回滾並逐一重試。21個成功批次共1788主列／7152明細；加各表1筆sentinel後為1789／7153。identity最後值2385／9537，失敗空號保留；SYS_SEQ仍0。既存列、sentinel、schema及所有參照前後一致。
- 主agent另以獨立stdlib OOXML oracle覆核596列9欄原始lexeme、442公式cache、兩問題列及148類別排除；SQL主表12欄／明細10欄、時鐘、identity、回滾與重試全部通過。
- E完成後補齊CLI實際9欄表頭guard、完整轉換報告；最終DLL另跑七份新產物JSON對帳，前後完整DB state與E結束狀態一致，未再SQL匯入。

Container：`4773eb165169b818d7ee359d60c49139274d1c2296281bf248a0fbab0b3b94c7`。E receipt SHA：`6188049b6b3579888060fa76510e35720a705026d0001f8f8b6b0709abded7d4`。

## 限制

正式schema、identity與參照資料未連線驗證；本輪無正式資料庫寫入、未部署、未push。原件SHA不變。現有bare-file與舊byte-copy manifest相容路徑保留；原有計數／比例parser、參照查詢與雙表append writer未改。新驗收工具透過函數置換重用先前的本機SQL replay框架，僅限驗收工具，不是CLI runtime行為。

[核准修訂](flatten-contract-2026-10-06.md)｜[封存與逐檔雜湊](flatten-evidence/manifest.json)｜[校務Python逐表盤點](../python-layer-inventory-2026-10-06.md)。先前四平面表及historical_sequence_gap的證據保留於[舊驗收](acceptance-2026-10-06.md)，不得回填成原始test-first成功。
