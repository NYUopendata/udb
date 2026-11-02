# 教20-1 Unicode 隔離驗收（2026-11-02）

狀態：**114_UNICODE_ISOLATED_RAW_PASS_FORMAL_SCHEMA_PENDING**。主agent已逐項核對資料驗收的8次positive公開CLI收據、兩庫兩輪hash及7項negative／retry結果；ACTIVE與字形投影見下方。正式庫只做必要SELECT擷取，正式DDL、DML、匯入及發布均為0；不能將本次結果延伸為教20-2完整view或正式驗收。

## 核定來源、正規化與原列追溯

11410 技職司原始教20-1第8–5463列共5,456原列；教育部第二次具名檔工作表3共20,497原列。兩份來源SHA與核定契約一致，使用原JSON mapping和共用Python重建平面／報告／manifest，沒有修改原件或mapping。獨立openpyxl原件oracle核對296,395格平面值；有效原列的CLI JSON原格、14,201群／56,804個四原因target共624,844欄值逐項一致。

四個助教原列沿既定職級規則排除，公開CLI json及mssql成功回應的 `excludedRows` 保留完整原格、來源原列號及明確原因；MOE為空陣列。每次成功回應均以原件獨立expected核對，25,953原列全部對到有效聚合群或完整排除紀錄；完整lineage ledger保存在本機忽略目錄，只把hash納入repo。新增輸出有[有效RED](exclusion-red-record-20261102.md)及[同測試GREEN](evidence/exclusion-green-20261102/summary.json)。

## 正式快照及隔離schema

[重新擷取摘要](evidence/formal-readonly-recapture-20261102.json)：14欄、索引、2期、147校參照／145來源校碼、56,792既存的10項hash／計數與10月13日舊摘要完全一致。完整快照放 `src/cli/.local/teacher20-unicode-20261102/formal-snapshot.json`，file SHA另載receipt；正式identity唯讀證實seed/increment=1/1。八個全新allowlist本機庫均在 `127.0.0.1:14352`，沒有重用或清空舊庫。

隔離目標唯一差異為系名 `nvarchar(150)`，原collation不變；每庫都實查sys.columns/indexes/identity，14欄順序／nullability／其他型別、PK、八欄unique shape與identity一致。`VARCHAR`負例保留原型別。參照表只保留CLI所需欄位，並非完整報表view環境；SYS_SEQ未使用，不宣稱有驗不存在的業務配號。

## 兩庫連續雙輪

| 隔離鏈 | 首輪技職／MOE寫入 | 第二輪 | 最終raw |
| --- | --- | --- | --- |
| EMPTY | 21,808／34,996 | 兩來源皆0新增，全資料hash不變 | 56,804，皆ACTIVE=N |
| SNAPSHOT | 20／52，合計72 | 兩來源皆0新增，全資料hash不變 | 56,864＝原56,792 Y＋72 N |

[8次公開CLI收據與獨立oracle](evidence/unicode-positive-acceptance-20261102.json)保留stdout／CSV／lineage hash及每輪SQL結果。SNAPSHOT原56,792列以identity逐列全14欄完全相等；0007舊校鍵408列同值保留，1148新增12、1195新增52、原字新增8。原字 `料` 與既存 `料` 八列在真正unique index下並存，各自保持碼點；不修復或覆寫既存。原1085的對應52列亦完整保留。

## 負例、回滾與同庫重試

[七項負例／重試結果](evidence/unicode-negative-acceptance-20261102.json)：部分原因、同鍵異值、0007舊鍵異值、現行與舊雙鍵均整批拒絕，raw／參照／期間hash與identity不變；問題CSV逐列核對原件完整原格及原因。舊varchar目標在schema guard拒絕，0筆、identity與參照不變。

真SQL `CK_T20U_LATE` 在bulk內第4個identity配置後拒絕，identity由545868增至545872，證明實際嘗試bulk；raw仍56,792且全資料／參照／期間hash不變。只移除故障CHECK後，在**同庫不reset**重試成功新增20，identity到545892，原有56,792列全欄保留。identity四個空號容許；沒有假造配號回補。

## ACTIVE與view界線

[raw可見性投影](evidence/unicode-visibility-projection-20261102.json)以真SQL分組確認：一般ACTIVE=Y篩選原56,792列不變，新72列皆N；原字兩職級八列N與舊字兩職級八列Y分開，四原因合計與原件一致。若未來同時發布兩組字形，可能影響同一邏輯系所或校級總數，需另案review。此處是raw ACTIVE／嚴格字形投影，沒有執行兩個正式view的完整相依join或全欄輸出，因此教20-2完整view仍NOT_RUN。

正式兩view定義／32欄metadata已唯讀取回；初次driver讀定義失敗後改varbinary／UTF16LE讀取成功，原失敗保留。正式DDL、view metadata更新、下游契約及發布另見[正式schema草案](formal-unicode-schema-plan.md)。

## 證據歷史與重播

首次EMPTY寫入後，Python UTF-8連線直接讀CP950 varchar `isced_id` 把退場學校回傳成Latin1碼點，oracle因此停下；SQL儲存CP950 bytes正確。改以SQL nvarchar文字投影讀回後與原件一致，**runtime、原件、expected、DB資料都未改**。原CLI收據保留，未清庫；首次oracle失敗的程序輸出留於本次會話，repo保存修正摘要，不冒稱有獨立保存原始oracle失敗log；[修正紀錄](evidence/sql-oracle-read-projection-correction-20261102.json)及各 `unicode-projection-checkpoint-*-20261102.json` 以同一資料的舊driver hash和新Unicode hash建立唯讀橋接，兩種hash不冒稱相同。

完整產物、命令、JSON、CSV、正式快照與lineage在 `src/cli/.local/teacher20-unicode-20261102`。可讀腳本入口：`oracle/unicode_acceptance.py`（normalize/bootstrap/CLI）、`verify_unicode_case.py`（獨立原件oracle）、`run_unicode_positive_cases.py`、`run_unicode_negative_cases.py`、`resume_unicode_negative_verification.py`、`verify_visibility_projection.py`。腳本固定本機容器／port／database allowlist，拒絕重用bootstrap庫或覆寫run目錄；重現須以審查後的新名稱建立另一驗收鏈，不能刪除本輪庫以求重跑通過。
