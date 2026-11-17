# SQL Server 容器模擬

status: simulation-passed；資料來源：全合成；正式等價驗收：NOT_RUN。

使用者已授權先以 container SQL Server 模擬。本次使用獨立容器 `udb-verification-sim-e401b22b81`，資料庫 `VerificationSimulation`。執行後容器已停止，保留資料供查驗；未操作其他既有容器資料庫。只綁定 loopback 的隨機 port。密碼每次隨機產生，不寫入 repository；Docker 管理者可存取其容器環境。

## 兩種證據分開

- `dbo`：依 `schema/static-evidence.json` 的 EF SSDL 建18張表（含LOG／共用表），套用既有文件的兩個 View。IDENTITY 採 SSDL 假設；不虛構文件未提供的 FK、unique、default、trigger。DDL 可見 [generated-schema.sql](generated-schema.sql)，不是可部署正式環境的遷移腳本。
- `sim`：兩張簡化行為表與四支模擬 procedure，驗證 M01–M09 的部分已確認規則。這是可丟棄的行為原型，並非已核定的新 schema 或正式 API。`IsAdmin` 是測試輸入，不能用於真實授權；核章只模擬狀態，不保存或檢驗真實附件。

[執行結果](result.json) 記錄映像 ID、schema 來源 hash、每項獨立預期值／實測值。18項 SQL 檢查通過，包含6項舊行為／SQL交易檢查與12項候選行為檢查。通過表示成功重現預期現象，不代表舊行為都正確。

## 發現與涵蓋範圍

1. 一張表冊配150校，舊清單與初始待辦投影皆回150校。
2. 一校回報問題備註，仍計為完成1張。
3. 同校同表冊另增不同 ERROR_ID 後，舊進度 View 回 FINISH_COUNT=2、UNDONE_COUNT=-1。成功重現分析 O05 的計數風險；是合成資料下的文件 SQL 行為，不宣稱正式資料已有這種異常。
4. 交易中故意刪除後拋錯再 rollback，保留原2筆資料。只證明此 SQL transaction，不證明舊 Repository／LOG 自動原子化。
5. 候選原型建立150校×2表×2期共600筆工作。只異動P1/R1的兩校，只有2筆需重驗，同表其他148校仍完成；未異動表冊／期別保持原狀態。
6. 再檢核後須重新核章；核章後禁止直接修改；管理者指定表冊解鎖與某校整期解鎖皆有範圍檢查，學校角色的管理命令輸入遭拒。
7. 解鎖後由另一操作者修改，結果仍歸同校，另記操作者；修改後核章狀態失效，重新上傳才滿足本次義務。

對應 E1/E3/E10–E15 的部分 SQL 情境；**E1–E15 正式入口驗收狀態仍 NOT_RUN**。未執行 Controller、Service、Repository、IdentityServer、完整授權、真實檔案、郵件、並行競爭、供數異動偵測或正式資料驗收。未宣稱 ACCEPTED。

## 重現與資源管理

在 repository 根目錄執行：

```sh
python3 external/as-is-candidates/verification/simulation/run.py
```

前置為可用 Docker、已下載的 SQL Server 2022 映像及 Python `pymssql`。本次本機 `pyodbc` 因缺少 `libodbc.so.2` 無法載入，改用已安裝的 pymssql 2.3.13。沒有新增系統套件。

每次執行會新建不同名稱的專用容器與資料庫，產生隨機憑證，最後停止容器並更新本目錄結果。若要保留多輪證據，先另存 result.json。程式不會重用或刪除現有資料庫；未來要清理本次容器可執行：

```sh
docker rm udb-verification-sim-e401b22b81
```

上述只刪本次模擬資源，本輪尚未執行。執行失敗時仍會停止專用容器並記錄 FAIL。模擬 procedure 只用於這個隔離環境，不能直接當作遷移實作。
