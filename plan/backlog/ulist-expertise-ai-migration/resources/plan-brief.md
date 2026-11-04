# ulist-expertise-ai-migration

## Background
- Python雛型遷移至.NET 10 ulist CLI；使用者已選定C01–C16、E03、E05、E08、E14、B04。
- 其他項目全部暫緩；B04成果承接與歷史QCT關聯回填分開。

## Goal
- Python三層等價移植、正式命令、恢復、報表及逐次費用記錄。
- 補新案關聯與來源欄、修正學術專長派工完成數、承接Python成果後退役正式入口。

## Outputs
- core/design/ulist-expertise-ai/migration-plan.md
- core/design/ulist-expertise-ai/acceptance-spec.md
- view/ulist-expertise-ai/migration-plan.md
- view/ulist-expertise-ai/acceptance-spec.md
- 選定範圍命令、DDL/rollback、B04成果承接及測試驗收證據（執行階段產生）

## ICDSF Snapshot
- Context: {'responsibility': ['C01–C16、E03、E05、E08、E14、B04；詳主文件範圍表'], 'excluded_scope': ['E01/E02/E04/E06/E07/E09–E13/E15/E16、B01–B03/B05/B06暫緩', '不新增網站AI顯示或採納、不回填歷史QCT、不重構差異匯入；已授權按兩份文件執行，按邊界原子提交']}
- Outcome: {'success_results': ['固定fixtures離線等價、受控DB交易驗證、人工多錯誤流程驗收'], 'forbidden_results': ['錯案關聯、覆蓋人工結果、丟失小數或Unicode、重試覆寫usage']}
- Constraint: {'rules': ['既有工作目錄變更保留', '測試隔離資料庫，正式DB先唯讀盤點', '所有DDL先審查與隔離驗收', 'PR #334 Python commit096546cfc作凍結比較基準']}
- Structure: {'data_structure_contract': ['技術契約見core/design/ulist-expertise-ai/migration-plan.md', '案件主表沿用QC，人工一案多明細沿用QCT', '三張AI表、QC來源欄、QCT案件與AI來源欄及必要LOG；不新增operation或ROW_MAP']}
