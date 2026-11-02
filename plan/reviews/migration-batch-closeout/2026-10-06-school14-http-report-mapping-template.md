# 校14舊新行為對照

| 項目 | Legacy | 新CLI |
| --- | --- | --- |
| 來源 | FrmSirdOpenDataWebSiteList.cs | ReadSource/Validate 原件bytecopy manifest |
| 網址展開／SQL | 學年度、學校、類別、網址 | 既有十二plan／十三SQL欄維持；本批不改SQLadapter |
| HTTP | GET、3秒、每批10、bool結果 | 注入checker、最多10並行、整請求3秒、typed原因及狀態碼／redirect／耗時 |
| 失敗URL | 仍匯入 | 仍匯入、非阻斷診斷 |
| 問題報表 | 原件旁、缺完整資料與原因、commit前 | 新指定路徑CreateNew、完整原始列、全部URL14欄明細、commit後 |
| 報表失敗 | 無獨立已提交狀態 | Outcome.Success保匯入成功，Report.Success=false，請勿重跑 |
| 外網實測 | 舊執行行為 | 本批驗收受控localhost，147校外網未跑 |
| 正式schema | 原EF模型 | 本批仍未核對；nonidentity與合成refs限制維持 |

刻意改變順序與報表內容為使用者明示核可；原件及舊問題檔不改動。
