# 教20-1 Unicode 保存設計變更與追加 RED 計畫

日期：2026-11-02。狀態：**Gate 1 修訂候選，待主 agent 審查；尚未修改 runtime 或新增測試。** 使用者裁定「保持原字」，本文件承接原 [契約](contract-candidate.md)及[決策第 8 項](decision-record.md)。先前 Gate 2／3、10 月 13 日 Gate 4 blocked 紀錄與快照摘要保持歷史原貌；修訂前的契約／決策另存 `evidence/before-unicode-20261102-*.md`。

## 契約差異與已核實事實

- 系名只 trim 頭尾，原件→平面→JSON→SQL 讀回保留 Unicode 碼點；不做相容字替換、NFC／NFKC 或任意字形正規化。
- SQL 目標要求 `department_name nvarchar(150) COLLATE Chinese_Taiwan_Stroke_CI_AS`（`sys.columns.max_length=300`）。現行正式 `varchar(150)` 不符合，不因其他字可表示而放行；runtime 不作 DDL。
- [本機唯讀 collation 探針](evidence/unicode-collation-probe-20261102.json)證實 `料 U+F9BE` 與 `料 U+6599` 在原 collation 的 **nvarchar 比較不相等**，UTF-16LE 分別為 `bef9`／`9965`；原 varchar 兩者轉成 `AEC6` 的歷史證據不變。因此沿用原核准嚴格字形群鍵，可同時保留既存八列與新增原字八列。這是比較探針，實際唯一索引並存及重匯仍須 Gate 4 驗證。
- 不套用教21的既存字形修復流程。教21另有 48 筆隔離轉型試驗；教20本輪不修改既存 `department_name`、identity、ACTIVE、校鍵或稽核欄。來源與既存字形不同時不能當成同值忽略；也不能 runtime 偷改八列。
- 延續核准數字：來源 14,201 群／56,804 原因；歷史既存 56,792，嚴格原字匹配 56,732，新增 72（1148：12、1195：52、原字：8），候選總數 56,864。舊字八列及既存1085的52列留存；不以字形折疊消除兩組表示。這些是歷史唯讀快照上的預期，重新擷取快照若不同須先回報，不修改期望迎合實值。

## 架構差異

原 [Expected Graph](expected-graph.md)與歷史 [Observed Graph](observed-graph.md)不改寫。本次新增一個交易內 schema 前置條件：在參照／既存判定及任何 bulk 前驗證 Unicode 型別、長度、collation；即使最後全部 ignored／零新增也必須驗證。拒絕時不得呼叫 bulk 或 commit；來源、mapping、原件oracle、聚合、四原因、舊校鍵及其他七階段職責不變。公開CLI不新增改schema或修復資料選項。

## 追加 Behavior RED 計畫

先在現有程式快照上新增可編譯測試邊界與測試，保留當前資料保護實作；新增 Unicode 行為未填充前留真實 assertion RED、成功build/discovery、case清單、source SHA與完整TRX/log。既有已通過字形保留測試列 regression control，不冒充RED。

| 案例 | 判準 |
| --- | --- |
| T20_UNICODE_01 | 合格 `nvarchar`、300 bytes、原 collation 可進入原有重匯流程；UTF-16 容量維持150 code units。 |
| T20_UNICODE_02 | `varchar(150)`、縮短 nvarchar、缺欄、錯 collation 全部拒絕；每種反例各列明case。 |
| T20_UNICODE_03 | 透過實際 persistence Commit 流程驗證 schema guard 必定執行；錯schema且待新增時零bulk／零commit。不得只測helper回傳值。 |
| T20_UNICODE_04 | 即使四原因全部同值、預期零新增，錯schema仍拒絕且零bulk／零commit，既存不變。 |
| T20_UNICODE_05 | `料` 與 `料` 在來源→shape→DataTable保留不同碼點，既存舊字組不會讓來源原字組誤判ignored；原字組已存在則完整同值ignored。 |
| T20_UNICODE_06 | 150 UTF-16 code units可保存、151拒絕；原有count整數、四原因完整性、0007舊鍵、異值／雙鍵／部分原因及rollback控制持續通過。 |

主 agent 核對實際RED逐案失敗原因後才進fill；unexpected pass標明為既有控制或補強可驗收測試，不臨時刪除案例。

## Gate 4 隔離驗收計畫

建立全新、明示allowlist的本機Unicode驗收庫，不能沿用舊腳本直接重讀正式後寫入。先把正式SELECT-only快照保存本機忽略目錄，固定hash、來源SHA、14欄metadata、PK／unique／identity及參照，再離線bootstrap。正式快照本身不改寫；隔離schema只明示系名Unicode差異。

1. 原件→共用Python平面／manifest→公開CLI JSON→SQL逐來源列／四原因全欄核對，JSON零寫入；既有oracle不得改為由平面反推expected。
2. 空庫完整首次／同來源第二次；保留既存快照首次補72／第二次零新增。每條連續驗收鏈不得清庫重設。
3. 真unique index下驗證來源 `料` 八列與既存 `料` 八列均可存在且碼點不變，重匯不增列；逐列保全所有既存值、identity、ACTIVE、稽核。
4. 0007舊鍵408筆完整同值保留；1148新增12、1195新增52且1085既存52不改；部分原因、異值、現行／舊雙鍵與校鍵歧義拒絕。
5. 真SQL late failure須證明全交易rollback、既存與業務配號不變、retry成功；identity空號容許且記錄。
6. 舊varchar真SQL目標拒絕且零寫入；新Unicode目標逐欄讀回原字，完整隔離schema核對。型別guard不能代替raw逐字驗收。
7. 本輪僅量測與raw新增／ACTIVE=N有關的view可見性及字形雙表示影響，不能標記教20-2完整衍生報表已完成。

## 資源與正式界線

原件路徑仍存在；原 `udb-acceptance-teacher12-20261012` 容器於本輪啟動，明示端點 `127.0.0.1:14352`。容器內保留教21舊驗收庫，沒有教20驗收庫。原 `/tmp/udb-teacher20-1-gate4/` 已不存在；版控 `gate4-formal-bootstrap-readonly-snapshot.json` 只有欄位／參照／56,792既存hash摘要，不能當作完整seed。

主 agent已允許在原migration授權的正式SELECT-only範圍重新擷取必要schema/index/period/university/raw及view定義。本輪正式零DDL／DML；完整快照只放本機忽略目錄，repo只留摘要與hash，不印出連線憑證或逐校原資料。若無法取回足夠快照，保持該驗收NOT_RUN，不改用模擬資料宣稱正式快照重播成功。

正式導入仍需另案審查 `department_name` Unicode DDL、唯一索引位元組長度／依賴view metadata及下游契約、字形雙表示與ACTIVE發布。使用者「保持原字」沒有授權正式DDL、既存字形修復、正式匯入或發布。本次runtime只拒絕不相容schema，不代替正式操作。
