# 教1-3 SQL 驗收待審計畫

Runner：`src/cli/.local/teacher-prepared-total-acceptance-task.py`。Root 已核准原 CREATE VIEW，attempt2 全部 25 欄驗收通過；結果見 `isolated-acceptance.json`。首次型別 gate 失敗與修正後 readonly 重驗獨立保留，沒有刪除或覆寫失敗證據。原始來源唯讀，所有 credentials 由前張隔離環境設定取用但不輸出；guard 驗 DB／container／loopback port。

## 原資料與25欄

以既有114期兩批明細驗280組、3920numeric及3080metadata cells。必須exact multiset，先拒duplicate identity，再比較全部25欄；school中文label以原view既有CASE為準。source STAT系所4113×68與tech144×14也各自完整比對。

開始前確認target116199列、SEQ116198，不重新匯入。保存target、SYS_SEQ、SYS_RPT_MST、SYS_B_UNIVERSITY、MTL全列sorted hash，DDL及查詢完成後全部相等。已有view就拒絕，不CREATE OR ALTER／DROP。

## SQL關聯characterization

原CREATE VIEW來源為repo ERD Markdown。提取CREATE SQL及其AS後SELECT body；只允許下面四個source identifier各出現一次並替換，反向替換必須逐字完全相同，原SQL與body SHA落receipt：

| 原來源 | CTE來源 |
|---|---|
| dbo.STAT_TEACHER_INTEGATION_STATISTICS | RawFixture |
| SYS_RPT_MST | PeriodFixture |
| SYS_B_UNIVERSITY | UniversityFixture |
| OPENDATA_B_SBRD_UNIVERSITY_MTL | MaterialFixture |

每CTE欄位顯式CAST成既有schema型別／長度，且執行前向sys.columns核對。字串顯式COLLATE Chinese_Taiwan_Stroke_CI_AS，DB collation亦先gate。使用typed VALUES等價SELECT／UNION ALL，無任何INSERT/UPDATE/DELETE。SQL結果Unicode投影僅修正FreeTDS傳輸解碼，不改SQL collation運算。

| case | 原始COUNT=2的全row期待 |
|---|---|
| Current唯一匹配 | 1row，TOTAL/PROFESSOR=2，原key |
| 缺MTL | 0row，inner join不能偽造key |
| 重複相同MTL | 1group，TOTAL/PROFESSOR=4 |
| NULL state | 1row，TOTAL/PROFESSOR=2，CASE ELSE原key |
| Merged state | 1row，TOTAL/PROFESSOR=2，group key |
| 相同period key／不同semester | 1group，TOTAL/PROFESSOR=4；原DISTINCT三欄保留兩筆 |

每案除TOTAL/PROFESSOR外另12numeric皆0，11metadata全比，不只核筆數或sum。NULL state是SQL CASE邊界characterization，現行NOT NULL overlay不能產生該資料；不能宣稱真fixture覆蓋。這些是既有SQLcharacterization，不是新runtime RED。

正式reference、正式identity/collation仍NOT_RUN。本sheet不改.NET runtime，沿教1-2 runtime hashes及7bindings；只新增純oracle及schema/view驗收證據。
