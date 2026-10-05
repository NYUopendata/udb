# 研6實作與隔離建庫獨立審查

日期：2026-10-05。Gate3：PASS；Gate4 bootstrap：限定新隔離庫放行，尚非資料驗收完成。

root 已逐檔閱讀七階段、Importer／warning state、command、專用 Dapper snapshot、14/9 DataTable、JSON與SQL adapter，並核對底層 SqlAccountingDbContext 的交易與 Dispose rollback。實際入口使用 `spin-out`，兩表共用一個交易，主表後從表；無SYS_SEQ配號。Rules只使用物化snapshot，Shape不解析或查庫，Commit透過單一port；固定113補零及重複snapshot重新Find(false)保留。

初版三項阻擋已完成先RED再修正：僅允許General/@數值格式、JSON provider比較original/normalized/manifest絕對路徑、命令名稱與Contract一致。新增5項RED後67項專屬測試GREEN；既有record傳遞OriginalPath，沒有新增執行入口／型別。Contract與Expected雜湊未變。

修正版 `observed-graph-corrected.json`：32型別、七binding、360calls、semantic errors0、結構差異0。root另手動核DI、間接helper效果及provider實際接線；不把graph當資料或交易正確性的證明。完整solution紀錄 `/tmp/research6-corrected-full-green.log`：1747PASS、1正式參照SKIP、0FAIL；既有警告保留。

root已核 bootstrap-summary SHA `826c4846f00d9370cab661582ebbba3396d3cd8dc813b4e7ee9c2cb70de0b60f` 與六個SQL產物雜湊，閱讀00/01/02/03/90的建庫、schema、seed和檢查規則。限定新container `udb-acceptance-research6-20261005`、loopback `127.0.0.1:14357`、`IPWEB_RESEARCH6_20261005`；14357本次檢查無listener。只初建執行00、01、02、03、90並明示DB_NAME變數，不執行04 reset，不接觸既有container。

reference為100來源校聯集及4個明示邊界fixture（SIM key），主／從identity分別101/3與1001/7。這些及CP950皆為離線假設，正式schema／完整校群仍未驗證。建庫後須確認新container ID、DB_NAME、schema逐欄、空表、reference及schema負向還原，再執行已審設計的來源重播；第二表CHECK失敗必須真SQL驗證。

## 建庫修正與重播放行

attempt1於preflight因manifest表名大小寫遭拒，未建庫。attempt2只修表名大小寫，root逐SQL核對大小寫正規化後相同；其seed因模擬分類 `MISSING_COMBO` 超過nvarchar(12)失敗。root直接連本輪新container `ed698a7626327afa1128d7c600cb277e84e3d3a54fadea54ac655c63a6c29935` 唯讀核對DB_NAME及兩目標／七參照表全部0列，證據 `/tmp/research6-root-empty-gate.txt`。

attempt3 manifest SHA `f68f9249902a4d9bccbab2db47bf1fc1f5f150bb2b705ddcb3a250f47790c43f`，root核全部artifact雜湊及SQL精確diff僅將模擬token改為 `UNMAPPED`。准只在上述新庫執行03 seed與90檢查，不重跑00/01/02/04。

root已逐段審重播工具 SHA `de28c0f210c67669d472f9838daef031cc872137847e803568e1db6636021f10`；准依此版本及鎖定binary/runtime/source/normalization hashes執行schema負向復原、JSON資料庫零變動、17來源兩輪append、第二表指定CHECK失敗與retry。要求exact exit、stage及時窗，原始Excel獨立oracle全欄／合計、完整reference不變、rollback前／失敗／cleanup快照及最終總量。尚須檢查執行receipt，不以放行等同PASS。
