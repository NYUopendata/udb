# 研7工作紀錄

2026-10-05，research worktree refactor/research。使用者明示自主四階段migration，執行agent與root監控／審查分工。Contract候選review→鎖版→stub與有效RED→Expected獨立審查→fill→fresh Observed→GREEN→實Excel與隔離SQL驗收順序完整保留。

- Gate1 root-contract-review.md：14來源320列source audit，九欄/category2/investment0/r6尾2/fixed113，shared persistence boundary與offline限制鎖定。
- Gate2 root-expected-review.md：stub hashes/Expected锁定，79測試63FAIL+16控制PASS；研6控制67PASS。
- Gate3 root-implementation-review.md：32types/7bindings/359calls/0semantic/0drift，shared reader/Commit/ProjectResult及四新stage符合設計；完整.NET1826PASS/1formalSKIP/0fail，Python406PASS。
- Gate4 runner：14來源JSON、兩輪不reset全欄/筆數/合計、五schema拒絕/復原、真child CHECK rollback+retry全部PASS；每輪581主/2324從，最終1239/4953，category1與reference/SYS_SEQ保持。詳見acceptance.md與receipt。

目前root獨立Gate4已OFFLINE_ACCEPTED，未stage/commit/push。root將執行scoped closeout；既有研2、research-authorization及共用dirty不得整檔stage。修改前dirty hashes保存dirty-protection.json；本輪shared增量另存shared-delta.patch，source-inventory/test_tools_layout/closeout-lineage未動。

工具異常：system python無pytest，第一次oracle測試為工具失敗；改用Agent venv才有23個有效RED，再23PASS。無資料庫失敗bootstrap或runtime修正，沒有略過schema gate或reset重播。

既有guardrails在本slice充分覆蓋，未發現需改shared SOP的新風險。可重用設計經驗：同表不同profile可重用已審read/Commit/Project角色與持久化models，在中間business/shaped模型保留slice语意；Expected需納入共享節點，不能只按新型別名稱掃描。

正式schema/reference仍NOT_VERIFIED/NOT_RUN；原Excel與其他驗收container未改。交付範圍與命令見delivery-files.json、usage.md、handoff.md。

## 本次提交

研7已提交 `6eddc39a8fc4f97c1ae3b3b98acd5c50198fdd2e`，未push；詳見[提交紀錄](commit-receipt.md)。四關及離線交付完成，正式schema/reference限制保留。
