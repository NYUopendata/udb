# 教20-1 公開 JSON 排除清單追加 RED

狀態：**RED候選待主審；尚未fill excludedRows。** [修訂契約／計畫](exclusion-report-change-20261102.md)僅補原有四助教完整追溯，不改排除規則。

先完成原件SHA核對、共用Python重建平面到 `src/cli/.local/teacher20-unicode-20261102/normalized`，在全新 `IPWEB_TEACHER20U_EMPTY_20261102` 建立正式快照參照與Unicode空target。兩份真公開CLI `--target json` exit0，預覽tvedb5456原列／5452群／排除4；moe20497原列／8749群／排除0。兩次DB before/after raw與參照hash一致，零寫入。完整JSON／命令／收據在本機 `runs/exclusion-red-{tvedb,moe}`，原始build證據沿[Unicode GREEN](evidence/unicode-green-20261102/summary.json)的成功同一runtime。

初次pytest環境缺pymssql導致collection error（exit2），保留 `evidence/exclusion-red-20261102/`，**不算RED**。將只供SQL連線的pymssql移為延遲import，測試本身仍只讀來源與JSON；未改受驗CLI。

有效重跑：[source hashes](evidence/exclusion-red-20261102-r1/snapshot.json)、[JUnit去識別副本](evidence/exclusion-red-20261102-r1/results.redacted.xml)、同目錄完整discovery/test command、stdout／stderr／exit與原始source快照。discovery exit0列2個case，tests exit1，2failed、0error／skip。兩案都在明確 `assert 'excludedRows' in response` 失敗，原因是成功JSON缺必要欄位；沒有用KeyError或環境例外冒充行為RED。原件expected在欄位存在後才核每原列與原因，MOE要求空陣列。

等待主agent核對後，最小補ResultJson與呼叫端，沿同一測試取得GREEN並在後續mssql回應逐一核對。

原始pytest assertion rewriting曾輸出response片段；原始JUnit與stdout移到忽略目錄保留，repo只留明示去識別副本與[原始hash收據](evidence/exclusion-red-20261102-r1/raw-evidence-receipt.json)。副本不冒稱原始runner輸出；主agent已先核對原始兩案結果。後續採 `--assert=plain` 避免自動展開原件回應。
