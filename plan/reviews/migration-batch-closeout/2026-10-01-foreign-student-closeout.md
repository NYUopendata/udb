# 境外學生批次 closeout

Version: 1.0.0；2026-10-01；scope: 七階段忠實實作 + 共用 SOP 架構 gate，無資料表／SQL predicate 變更。

## Review 作業與結論

| Review | 作業與結論 |
| --- | --- |
| Contract | 依使用者已核准既有七階段設計修復，0.4.0 同步 YAML／narrative／changelog；Apply→typed rules→Shape，QueryService／DTO 邊界一致；無第八角色或額外 executor。 |
| Architecture | Roslyn 0 semantic errors、43 definitions 接線／order／generic相符；本報表 AR01～03 resolved。其他報表的角色語意沒有宣稱全面通過。 |
| QA planner | 舊實作由3個角色粒度案例先red；Source／JSON／DB完整驗收與新lookup／optional cases補驗。第二位reviewer於本輪補審case scope，時間順序不冒充歷史preimplementation review。 |
| Acceptance／parity | 真實來源 checksum一致、normalized data checksum一致，隔離 production-DDL MSSQL488766筆，113 buckets及numeric sums／逐列一致；schema25欄核對。 |
| Legacy equivalence | 第二位agent靜態檢查Nullable、列順序、15/8/10、grade/percent、lookupSQL與錯誤歸屬；未見新增實作錯誤；現有1:10係契約0.3.0已要求的修補。 |
| Review issue | P2「預期數字誤當實測」由本輪完整資料驗收與統一文件解除；舊430518與95 buckets明確保留為歷史。 |

## Conditional high-risk guardrails

| Guardrail | apply／skip 與理由、證據 |
| --- | --- |
| Materialized header matrix parity | apply：真實多列merged headers經既有normalizer重新產生，各sheet data checksum與原始migration相符，完整欄位值parity。 |
| Verification-only context boundary | apply：設立別／學校類別／學校名稱／備註不成為新的persisted欄位；25欄schema與完整payloadparity確認。 |
| Same-pipeline derived companion summary | skip：本報表三形式均同一target，沒有本批獨立companion表；ForeignTotal為既有same-pipeline展開，不另建importer。 |
| Identifier and text parity normalization | apply：重用UniversityCode既有行為，source UNI映射與NVARCHAR文字逐列對齊；147學校查詢成功。 |
| Bootstrap run-dir and config precedence | apply：新建隔離container／DB、renderer local override、乾淨CLI source copy，從run dir執行；敏感config與raw sources不提交。 |

## 範圍與例外

- 完整CLI561、Python39、build與MSSQL驗收已做。沒有執行production資料庫寫入。
- Net48 repository-wide hook在Linux會遇Microsoft.WebApplication.targets，與本批.NET10 CLI範圍不同。先執行hook並保存實際結果；若僅此環境阻擋，使用已通過CLI驗證並在commit body明載。不可宣稱legacy full solution測試通過。
- 在提交前，git staged diff whitespace／secrets／SQLpatterns檢查與第二位review完成。原始temp來源、credential、local appsettings不提交。
- 此批沒有未解決runtime／資料驗收缺陷；若review或hook揭露可修正問題，先修復再commit。實作與完整驗收 commit：`392ab8e8b7debefb44f0cf9ba3912a56593f196f`；共用SOP由後續docs commit收尾。

實際hook SQL／secrets PASS，root test MSB4019確認；環境限制依 Docs/COE/2026-10-01-cli-closeout-linux-legacy-hook-scope.md保存，未宣稱legacy／remote CI green。
