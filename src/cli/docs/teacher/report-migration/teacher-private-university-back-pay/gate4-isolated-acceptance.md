# 教18 Gate 4 隔離 SQL 驗收

狀態：隔離驗收已執行，待主 agent 審核；未進 Gate 5，未寫正式庫。

## 環境與隔離範圍

正式 `HEIP_114_PRODUCTION` 僅以 `SELECT` 取得 `dbo.sird_private_university_back_pay` 的 14 欄結構、唯一鍵、114 年 100 筆既存資料及 100 校參照。寫入只在本機 Docker SQL Server `127.0.0.1:14352` 的六個明列資料庫：`IPWEB_TEACHER18_{MAIN,YBOOT,PARTIAL,DIFF,OLDKEY,FAULT}_20261013`。建立前確認同名前綴資料庫不存在；各庫從正式唯讀 metadata 建立同欄型、長度、collation、identity、非空及唯一鍵，複製本批學校參照，目標表初始空白。僅教18此六庫的目標表與測試約束屬於本次可清理範圍；目前保留供主審查核。

首次 replay 的驗證器把 Excel 原列號字串誤判為整數，並非 CLI 匯入失敗。修正驗證器後，僅清空本次新建六庫的教18目標表並重放；[reset 紀錄](evidence/gate4-replay-reset.json)明列刪除前後筆數，未刪學校參照或其他資料庫。

## 原件與目標逐欄對帳

獨立 oracle 直接讀核定原件，逐格與共用 Python 平面產物比對：100 筆、10 個表頭格、1,000 個資料格，零差異。再與真公開 CLI JSON 預覽逐原列比對 1,000 個原始格與 1,100 個目標模型欄值，零差異。隔離 SQL 首匯及故障後重試均逐業務鍵比對 100 筆、每筆五個業務欄與鍵、14 欄結構、`ACTIVE=N`、稽核欄及交易日期格式，零差異；正式資料仍保持 100 筆唯讀對照。

## 真 SQL 情境

12 個交易情境均符合契約：[完整摘要](evidence/gate4-replay-summary.json)。首匯 0→100，重匯忽略 100 且行資料雜湊不變；既存 100 筆 `ACTIVE=Y` 同值重匯全忽略且保留 Y；既存 50 筆 Y 補列 50 筆 N。五個業務欄各自異值均 exit 2、整批零新增且既存資料雜湊不變；`1036` 舊校鍵既存衝突同樣拒絕，問題 Excel 含現行鍵、舊鍵及既存五欄。故障庫加 `CHECK (start_date<>'-')` 使真 SQL 寫入失敗，交易後 0 筆；移除測試約束重試成功寫 100 筆。六個隔離庫的結構、唯一鍵、參照與目前筆數已再次驗證，見 [狀態摘要](evidence/gate4-state-summary.json)。

五個異值及舊校鍵衝突的實際 `.xlsx` 問題列由 openpyxl 重新讀取，逐列 10 個原值與核定原件的來源列比對，合計 60 格零差異；SQL 故障屬無特定原列的問題，十一個原始欄留空。問題活頁簿只保存在 `/tmp/udb-teacher18-gate4/`，版控證據僅存摘要與 SHA。

來源重鍵、非法旗標、空白及超長欄位的篡改平面檔，即使同步改 manifest 的產物 SHA，真公開 CLI 仍先在核定來源 checksum 關卡拒絕，四例均 exit 2、寫出可讀 `.xlsx`、隔離主庫資料雜湊不變，見 [來源拒絕摘要](evidence/gate4-source-negative-summary.json)。由於本表冊 CLI 只接受唯一 SHA 的核定 100 列，篡改檔不能進入後續逐欄驗證；逐欄來源重鍵與錯值的完整原列 Excel 問題輸出另以真 boundary 與公開 command 組合測試驗證，教18 targeted 50/50 通過。這是入口完整性契約造成的測試邊界，不宣稱變造來源通過了核定檢查。

## 建置與證據

最新 targeted 50/50、full unit 1763/1763、architecture 37/37；Release solution build exit 0、0 errors、51 個既有 warnings。TRX SHA、命令、stdout/stderr、exit、隔離 bootstrap 與 replay 摘要均在 [`evidence/`](evidence)。`git diff --check` 通過。所有正式庫存取均為 SELECT；正式寫入筆數 0。Gate 5 清單／handoff／commit 待主 agent 放行。
