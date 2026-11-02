# 研6隔離驗收依賴與建庫審查

候選目標：新container `udb-acceptance-research6-20261005`，`127.0.0.1:14357`，database `IPWEB_RESEARCH6_20261005`。已唯讀列出所有運行／停止containers、14357未listen；尚未建庫，待root審查SQL/manifest。原Excel唯讀；正式資料庫零連線；其他container與target均不reset。

Bootstrap：`src/cli/.local/research6-bundle-20261005/`，標準bootstrap renderer產出，再由本slice renderer明示identity與reference overlay。Manifest SHA `826c4846f00d9370cab661582ebbba3396d3cd8dc813b4e7ee9c2cb70de0b60f`；原DDL/seed hash及覆蓋後hash均保留。Operation僅套00、01、02、03、90，不跑04 reset。

| 物件 | 實際call-site／用途 | DDL／fixture來源 | Reset／核對 |
| --- | --- | --- | --- |
| SYS_B_UNIVERSITY | ReadSource全active snapshot | 共用ERD；100個研6來源ID聯集＋9H01/9T01/9N01/9X01，全部SIM-keys與模擬名字 | 僅初建；source覆蓋、active、old與非CURRENT實SQL |
| SSYS_COMBOBOX_LIST | snapshot的build_type／university_type left joins | 共用baseline；來源目錄分類轉一般大學/技專校院（只fixture，不改runtime DataSource） | 不重設；missing combo sentinel應為null系統 |
| OPENDATA_B_SBRD_UNIVERSITY_MTL | snapshot state left join，不作CURRENT filter | 共用view projection；一source校Closed、9H01重複join | 保留reference snapshot所有欄；重複join不重複補零 |
| sird_spin_out_and_cooperative_info | main bulk target | ERD14欄trx_user；明示IDENTITY(101,3)離線假設 | 初始空；schema負向在空表時作可逆變更；兩輪與retry間不reset |
| sird_spin_out_and_cooperative_employees | employee bulk target，同transaction | ERD9欄trx_user；明示IDENTITY(1001,7) | 初始空；真第二表CHECK失敗rollback兩表 |
| SYS_SEQ | shared baseline，runtime不使用 | SEQ_RPT初值0 | 全程不讀取作配號；驗收確認仍0 |
| SYS_B_PERIOD、SYS_RPT_MST、SYS_SYSTEM_DET | baseline readiness，非研6call-site | 共用renderer | 只驗存在與seed，不宣稱業務使用 |

模擬cohort104筆master：100来源学校、三個缺校（一般／技專／null combo）、一個inactive。首個source code設old與Closed，驗證不被默默排除。學校名稱全部明示模擬；不取歷史校名版本作正式權威。校庫第一次路徑無高教token故DataSource=MOE，runtime及oracle仍按技專cohort補零，並非強制HEDB。

全17來源596列已正規化：`src/cli/.local/research6-normalized-20261005-attempt2/`，各profile有唯一mapping config及manifest。第一次共用多sheet mapping遇不存在sheet，保留failed attempt資料夾；已改為每profile精確單sheet config，未改shared normalizer或原檔。17份均exit0，後續acceptance仍需逐格核原值。

驗收順序：DB_NAME/空表/schema/reference gate → 空表schema負向（無identity、欄名、nullable、decimal精度，每案復原）→ sentinel → JSON oracle → 第一輪17匯入 → 第二輪17不重設匯入 → 從表CHECK故障回滾 → 同來源retry → reference及原檔hash保持。具體負向規則見sql-test-packet.md。

所有SQL執行前校驗operation輸出的loopback endpoint/database/container port mapping，以新container ID定錨；設定僅.local，密碼不輸出。正式schema/collation/identity及完整正式cohort皆NOT_VERIFIED/NOT_RUN。

## 已執行結果

root准許後已建立上述固定ID新container。attempt1因manifest table名稱小寫被preflight拒絕，未建庫；attempt2改大寫（SQL只有identifier case變動）後03 seed因MISSING_COMBO超nvarchar12而整批rollback，主從及7reference皆0。保留兩次receipt，root獨立空庫gate後准許attempt3把唯一token改UNMAPPED；同一新庫只重套03+90、顯式DB_NAME，未重跑00/01/02、未跑04。最終manifest SHA f68f9249902a4d9bccbab2db47bf1fc1f5f150bb2b705ddcb3a250f47790c43f，recovery receipt位於src/cli/.local/research6-bootstrap-recovery-receipt.json。

隨後全部驗收及root独立source oracle/live SQL均PASS，見acceptance.md及root-acceptance-review.md；最終2011／8041與原refs保持。可重現render/每profile normalization/replay入口詳見usage.md，不能對已完成庫重新跑初始空表流程。
