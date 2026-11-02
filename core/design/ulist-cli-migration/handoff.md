# Handoff

## 當前邊界

P1～P5規劃交付完成；產品WI00～WI09仍PLANNED，沒有新CLI、DDL或Docker回放驗收。P4 commit為`75123d22a`；P5與本文件一同原子提交，最新SHA查`git log -1 -- core/design/ulist-cli-migration`。從[index.md](index.md)開始。

## 下一步

1. 先讀[程式碼優先與已確認決定](code-priority-decisions.md)、[primitive設計](primitive-design.md)及[decisions.md](decisions.md)。文件只參考，不能以格式表的必填或排除覆蓋legacy執行程式。P4相反推論已撤回。
2. 依[execution-plan.md](execution-plan.md)建立獨立solution；WI01先建不可變class primitive及factory result，參考Shared／Kernal Seed。Shared測試不一定與程式一致，例如講師對應Instructor，不能盲搬舊expected。
3. Python標準化、Docker schema及兩來源各一校的WI04端到端完成後，再作WI05全量；先固定[acceptance-plan.md](acceptance-plan.md)的獨立expected。
4. 四命令固定為import、expertise-diff、create-material-view、creat-book，明示first／second／third；section與BatchId不同。每筆教師獨立、不去重、不建跨期人員主檔。
5. 教師差異直接比較基礎表與上一期公開baseline；已查程式未依賴Teacher Query。不要重新加入人工QC停用重建或校稿／正式選項gate。
6. 不分系0年限保留匯入issue；對外錯誤查詢另按Additional／系名／Comment篩選。不能改寫為匯入一律允許0。
7. 每批更新worklog／handoff、selective stage與atomic coding commit，不使用plan skill。

## 可重現的本輪檢查

```sh
python3 core/design/ulist-cli-migration/scripts/validate_documents.py --repo . --verify-input-hashes
git log --oneline -3 -- core/design/ulist-cli-migration
```

檢查通過：96筆來源hash（含4份下載原檔）、19表metadata、180個格式欄位映射、12張單列表頭、section契約、文件連結及64個planned CaseId。這是文件檢查；`evidence/document-validation.json`明示product_implementation_tested=false、docker_acceptance_executed=false。

## 優先補足的資源

- 受控實體DDL與reference seeds；學制小數precision、專長450→250欄位差異。
- 技專單位類別缺值的實際reader行為；不得依格式猜類別或新增人員ID必填。
- 上一期公開baseline的實際年度、section與hash；WRONG期間映射。
- ULISTBOOK_UNIVERSITY_LIST定義、校序字典、GemBox版本／授權及中文字型環境。
- 115檔名格式仍是114.09.24內容，不能當作115學校清單已更新的證據。

以上屬查證工作，沒有重新開放已回答的業務決定。缺項只阻塞相依的產品驗收，不阻塞獨立工作。

## 保留與限制

- 只提交`core/design/ulist-cli-migration/`；此規劃分支尚未推送。
- 保留既有`stash@{0}`、其他未追蹤測試、三份規格及`external/import/`。
- 下載原檔與連結在[format-reference.md](format-reference.md)，hash在`evidence/format-definition.json`；網路來源不修改。
- `/home/cys/external/plan-work`唯讀；不將教師資料列或憑證加入Git。
- 來源collector需要openpyxl／xlrd；盤點使用的xlrd在`/tmp/ulist-planning-python`。正式converter用明確profile，不沿用header heuristic。
- EDMX不是正式庫schema；未連線正式庫、未查未封存排程；公開Teacher Query View不能代替缺少的書冊View。
