# 教14 Gate 3 實作與預覽

狀態：實作及測試候選完成，待主 agent 審查；未執行隔離 SQL 寫入或 Gate 4 驗收。依[鎖定契約](contract-candidate.md)、[Expected Graph](expected-graph.md) 與[Observed Graph](observed-graph.md) 核對。

## 實作

`Program` 接入 `teacher-working-after-retirement import`。命令只接收一份 `*.normalized.xlsx`、manifest、mapping 與 `--target json|mssql`；原始 `.xls`、缺 artifact、錯格式在進 importer 前拒絕。Importer 核來源、mapping、平面、報告四種 SHA 和來源列映射，查現行校鍵後將 100 校展開 300 筆。boundary 驗四個非負整數、小計、114 年及來源重鍵；報錯帶原件列號與欄名。SQL 路徑透過交易查既存同值／異值，新增時只寫 10 個非 identity 欄；稽核欄用正式 `trx_user`。隔離 SQL 的真正首匯／重匯／回滾留 Gate 4。

## 測試與唯讀預覽

| 證據 | 結果 |
| --- | --- |
| `evidence/gate3-build.*` | 單元測試專案 Release build exit 0、0 error；51 warning 均未指向教14新檔 |
| `evidence/gate3-targeted.*` | Gate 2 27 案 GREEN，27／27 |
| `evidence/gate3-targeted-v2.*` | 加入持久化模型、同值、異值、部分補列與注入故障測試後，教14 32／32；process exit 0，當次未輸出 TRX |
| `evidence/gate3-targeted-final.*` | 最終同一 32 案重跑：process exit 0；本機 `teacher14-gate3-green-final.trx` 為 32 執行／32 通過／0 失敗，SHA-256 `a0802a4248ffad8edcfd7d93a6e5394b18c1f21e3aa356603709492ee1d359d2` |
| `evidence/gate3-full-unit-final.*` | 全單元 1,581／1,581 |
| `evidence/gate3-architecture.*` | 架構測試 37／37 |
| [JSON preview 摘要](evidence/gate3-preview-summary.json) | 真 CLI 對核定 normalized 產物及正式現行學校參照唯讀查詢，exit 0；100 原列→300 職位列，`written=0`，原件逐列／逐欄零差 |

完整 JSON preview 在本機 `evidence/gate3-preview.stdout.json`，SHA-256 `b82d2b5ab6ae1918da127c04c5f216b961c5d6aa7bb13313435ceec5c0d4c58e`；該檔含 100 校完整原值與 300 目標列，依本表冊局部 `evidence/.gitignore` 留在本機、不納入 commit，版控只保留[摘要](evidence/gate3-preview-summary.json)與 SHA。確切命令、stderr、exit 亦於同前綴檔案。預覽使用 `ImportExcel/App.config` 的正式 `HEIP_114_PRODUCTION` 連線資訊作 `SYS_B_UNIVERSITY` SELECT，設定本機行程環境變數供 TLS 連線，未把憑證寫入證據。資料庫寫入 0。預覽中每職位各 100 筆，人數合計 `regular=427`、`vocational=76`、`research=1`；原件 900 個來源格、300 個目標職位計數對帳零差。

Gate 3 限實作、模擬持久化測試與 JSON 預覽。正式 schema／參照唯讀快照見 [Gate 1](gate1-source-assessment.md)，本機隔離 SQL 真寫入、保留既存重匯、實際失敗 rollback／retry 尚待 Gate 4。
