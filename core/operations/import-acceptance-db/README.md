# 匯入驗收資料庫建置

## 範圍與契約

供 agent 建立新 .NET 匯入 CLI 的本機 SQL Server 驗收環境。入口 `run.py` 接受已審核的 SQL 產物目錄，串接 preflight、建立 container、等待就緒、建庫、套用 SQL、驗證、輸出本地連線設定與結果。建庫成功不代表表冊匯入驗收完成。

支援兩種輸入，不會自動連線正式資料庫：

- `bootstrap-summary.json`：由 `src/cli/tools/acceptance/bootstrap_acceptance_db.py render` 產生的模擬資料。套用 00、01、02、03、90 SQL，刻意不執行 04 reset。
- `snapshot.json`：由 `src/cli/tools/acceptance/snapshot_student_references.py` 或 `snapshot_teacher_references.py` 產生的正式對照快照及 `bootstrap.sql`。驗證 manifest 所列全部資料表與列數；教師快照另驗證所列報表 view 存在。報表保持空表、序號為 0；建庫檢查本身不代表完整 schema／資料值等價驗證。

教師正式快照的 `bootstrap.sql` 另在交易內執行教1-5 `LEVEL` 檢查：完整9筆參照、啟用的 `B1＝副學士`，以及無未核准的「專科」別名。檢查語法見 `src/cli/docs/teacher/report-migration/teacher-prepared-degree/verify-level-bootstrap.sql`；view仍按原定義從 `EDUCATION` 產生學位名稱。

先使用上述工具取得產物；這個 operation 負責套用產物，不負責授權、擷取或更新正式資料。SHA-256 只能檢查產物一致性，不能證明來源可信，禁止套用未審核 SQL。

## 前置條件

- Python 3.10+、Docker CLI 與本機 Linux Docker daemon (`unix:///var/run/docker.sock`)。
- 本機已有 `mcr.microsoft.com/mssql/server:2022-latest` 映像；流程不自行下載映像。
- 可供 SQL Server 使用的記憶體至少 2 GB、未使用的本機 TCP port。
- 輸入 SQL 與 manifest hash 相符，資料庫名稱以 `IPWEB_` 開頭；表名允許 ASCII 英文字母開頭、後接大小寫英文字母／數字／底線，保留原大小寫。

## 執行

從 repository 根目錄執行；也可用入口的絕對路徑從其他目錄執行：

```sh
python3 core/operations/import-acceptance-db/run.py \
  --artifacts src/cli/.local/student-current-school-20261002 \
  --name udb-acceptance-student-20261002 \
  --port 14336
```

`--artifacts` 相對於目前工作目錄。資料庫名稱取自 manifest，無法另外指定以避免與 SQL 不一致。若需不同名稱，先重新產生 SQL 產物。

每次執行產物存於 `src/cli/.local/<name>/`：

- `result.json`：成功／失敗、執行階段、container ID、實際 image ID、來源 SQL hashes 與驗證項目；不含密碼與 SQL 原始輸出。
- `appsettings.local.json`：只含 Debug/Test 本機連線，不覆寫 CLI 既有設定。成功後才交給匯入流程使用；失敗時只供人工診斷。

stdout 為與 `result.json` 相同的 JSON。成功 exit 0，失敗 exit 2。自動產生隨機本機 SA 密碼，敏感檔案權限 600、目錄 700。Docker 管理員仍可檢視 container 環境變數。

## 安全及重跑

- 固定使用本機 Unix socket，不採用 Docker context 或 `DOCKER_HOST` 的遠端設定。
- 只發布 `127.0.0.1:<port>`，不掛入 host 目錄、不重用 volume。
- container 名稱必須以 `udb-acceptance-` 開頭；既有名稱、既有輸出目錄、占用 port 均拒絕。
- 後續操作只使用本次建立的 container ID。既有資料庫會拒絕；沒有 reset／覆寫／刪除選項。
- SQL 失敗立即停止；不執行後續驗證、不宣告成功。保留 container 與受保護的診斷產物，需人工決定清理。
- 成功後 container 保持運作，供後續驗收。SQL Server 資料在 container 內，刪除 container 會失去資料；清理須另行確認，不在本流程自動執行。

舊 `docker/accounting-import-mssql/run.sh` 每次初始化會清空報表，不是這個非破壞性流程的入口。
