# 教師分支整合驗證（2026-11-02）

教21的 `a64157369`、`ce81035ad` 已透過 merge commit `e72108e3d` 整合；本批再整合 `origin/master` 的 `040df6e3f`（含會計、研究與校務既有遷移）。保留原提交歷史，不改寫教20／教21的來源字形政策。

## 衝突仲裁

- 教21兩處衝突：CLI同時保留教20與教21；清單保留教20最新結果及教21已通過的限定來源隔離驗收。inventory自動合併後逐項核對。
- 主線17檔衝突：保留全部CLI入口、五類config schema dispatch、教師來源列／欄位追蹤與XLS轉檔、校務projection／unpivot／physical projection及防覆寫；dataclass新增欄位以具名參數傳遞，避免位置參數互相錯置。
- 學校lookup採主線後續核准的oracle空白／大小寫修正及測試；教師、校務、會計各自歷史驗證記錄並列保留。
- 共用正規化契約升為3.3.0，保留分支歷史版本與各表冊驗收限制。

## 回歸與修正

完整Python首輪重現7個行為失敗：教師欄位對應引入來源表頭寬度，破壞未宣告columnMapping的學生補空欄及會計雙列合併。修正為只有明示columnMapping使用來源寬度，隱含對應保留既有輸出寬度。既有會計／學生／教師入口測試68項通過，沒有放寬斷言。

首輪另有pymssql套件缺失；沿用既有venv並提供本機user site依賴後解決。之後工具入口測試揭露教12驗收腳本未解析--help而讀取舊暫存來源；補argparse於任何檔案或DB操作前處理說明及未知參數，入口測試4項通過。本輪未執行該腳本的SQL重播。

主線新增研究測試專案，初次--no-restore建置缺5份assets；dotnet restore後Release solution build通過（該輪8 warnings、0 errors；前輪有既有warnings，不聲稱全量零警告）。

## 最終驗證

| 驗證 | 結果 |
| --- | --- |
| Release solution build | PASS |
| .NET solution | 4,826 passed、0 failed、34 skipped |
| Python：src/cli/tests/python與隔離DB工具tests | 1,078 passed、0 failed |
| git diff --check／staged check | PASS |
| 教師與主線所有既有CLI入口保留 | PASS |
| YAML／inventory語法與教20／教21狀態 | PASS |

重現指令：

```sh
dotnet restore src/cli/IPWeb.AccountingImport.slnx -v quiet
dotnet build src/cli/IPWeb.AccountingImport.slnx -c Release --no-restore -v quiet
dotnet test src/cli/IPWeb.AccountingImport.slnx -c Release --no-build --logger trx --results-directory /tmp/udb-teacher-master-tests -v quiet
PYTHONPATH=/home/cys/.local/lib/python3.10/site-packages /home/cys/core/projects/AssistiveDevice-Management-System/.venv/bin/python -m pytest src/cli/tests/python core/operations/import-acceptance-db/tests -q
```

完整log／TRX位置、SHA-256、最終程式雜湊及略過案例清單見[機器可讀證據](integration-20261102.evidence.json)。教21中間輪TRX使用同名而覆寫，只以完整console counts記錄；最終主線整合全套使用不同檔名，保存10份TRX，不混淆兩輪證據。

34個略過案例需要未配置的專用SQL fixture，不能視為SQL通過。本輪驗證程式整合，不重新聲稱各表原件／正式快照SQL驗收；既有證據仍按各表冊限定範圍解讀。正式DDL、資料修復、匯入與發布均未執行。教20／教21正式Unicode schema及完整view驗收仍待另案。
