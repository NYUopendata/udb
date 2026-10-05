# 研2逐年度匯入驗收複核

## 範圍

使用者核准各年度 Excel 經既定映射至 raw table 的獨立匯入一致性；最新113年優先，校名追蹤／教師分母／每師平均屬呈現及跨表範圍。研2沿用研1 importer，不新增 importer、不修改原件、runtime 或 view。

## 精確審查入口

- `src/cli/docs/research/report-migration/research-2-import-scope-amendment.yaml`
- `src/cli/.local/research-2-acceptance/annual-replay-20261005.py`
- `src/cli/.local/research-2-acceptance/annual-replay-20261005/`
- `src/cli/tools/acceptance/research_industry_acceptance.py`
- `src/cli/tools/acceptance/research_derived_acceptance.py`
- `src/cli/docs/research/report-migration/research-migration-checklist.yaml`
- `src/cli/docs/research/report-migration/research-migration-checklist.md`
- `src/cli/docs/research/handoff.md`
- `src/cli/docs/research/worklog.md`

本輪未stage／commit；以上為審查範圍，既有dirty不納入提交授權。

## 要求

先列阻擋finding，再列限制。檢查固定container ID／loopback／DB／初始24013列和SEQ24012、原件SHA、年度複本原列索引與16欄正規化內容、JSON／SQL15欄、雙輪不reset、其他年度與參照資料不變、真bulk rollback/retry。独立重讀原件與SQL snapshot，不只相信receipt。校名不是raw table持久化欄；原件中校碼映射鍵值後儲存，缺鍵維持既有'-'且明列1R10及歷史缺碼，不能稱正式reference完整。

CLI build由build skill collect/execute成功，8項diagnostics；Python完整suite由test skill通過435項。先前system Python缺pytest、Agent venv缺openpyxl造成的測試啟動失敗紀錄保留，最終透過既有user site packages補齊import path通過，未安裝或修改依賴。
