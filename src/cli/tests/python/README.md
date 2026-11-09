# CLI Python 測試

Python 3.10 以上；從 repository root 建立獨立環境，不安裝到系統 Python：

```sh
python3 -m venv src/cli/.local/python-tests-venv
src/cli/.local/python-tests-venv/bin/python -m pip install -r src/cli/tests/python/requirements-dev.txt
src/cli/.local/python-tests-venv/bin/python -m pytest src/cli/tests/python
```

`requirements-dev.txt` 涵蓋測試與被測工具的直接第三方依賴：pytest、openpyxl、PyYAML，JSON Schema 2020-12 驗證所需 jsonschema，以及驗收工具（`tools/acceptance`、institutional-evaluation 腳本）匯入時所需 pymssql；測試本身不連資料庫。其餘標準函式庫或 repository 模組不另外安裝。這不是新 CLI 的執行期依賴清單。

治理執行採 `test` skill 時，請用上述虛擬環境的 Python 作測試 runner；需同時確認實際 test process exit 與逐項結果，不能把技能事件發布 exit 當測試通過。

此測試目錄不連正式資料庫，不保存任務特定年度／來源筆數／container 連線。真来源與 SQL 隔離驗收的操作及 receipt 應放對應 acceptance 配置與 `.local`。
