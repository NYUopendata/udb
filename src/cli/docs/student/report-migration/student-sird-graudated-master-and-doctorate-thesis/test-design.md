# Test Design — SirdGraudatedMasterAndDoctorateThesis

## Python normalization

1. **GWT** HEDB `學20-3` note + title + grouped headers workbook，**when** 套 `student-sird-graudated-master-and-doctorate-thesis-hedb` mapping，**then** 產出 canonical 23 欄 normalized workbook。
2. **GWT** TVEDB `學2-4` flat-header workbook，**when** 套 `student-sird-graudated-master-and-doctorate-thesis-tvedb` mapping，**then** alias header 會被 canonicalize 成 `學校代碼` / `單位代碼` / `學制名稱` / `修習比率(%)(B)` / `延後及不公開比率(%)(D)` / `遴聘稀少或特殊條件之考試委員人次比率(%)(H)`，且會在輸出尾端補一個 blank `學籍分組`。

## Unit tests

1. **GWT** alias headers，**then** header map 能接受 `學校代碼(統計處)` / `單位代碼(統計處代碼)` / `學制班別` / `學位論文-延後及不公開比率(%)`。
2. **GWT** business rules，**then** blank `學籍分組` 會 fallback `"-"`。
3. **GWT** percentage parsing，**then** `%` literal、decimal fraction、blank 都會轉成正確 numeric。
4. **GWT** HEDB scientific notation fraction，**then** `3.85E-2` 之類的 normalized literal 仍會依百分比欄規則轉成 `3.85`。
5. **GWT** data model/data table，**then** master/detail 欄位名稱與 DDL 對齊。
6. **GWT** JSON persistence，**then** artifact 會保留 1 master + 13 detail 的 deterministic write plan。
7. **GWT** SQL persistence offset，**then** master/detail 都用 `MAX(RptSeq)+1`，且 query column 名不能漂移成 `rpt_seq`。

## Functional tests

1. **GWT** flat-header TVEDB workbook，**then** importer 會展開 1 master + 13 detail，且 `DataSource=TVEDB`。
2. **GWT** raw grouped-header HEDB workbook，**then** compatibility path 可讀並以 `學制名稱` lookup；必要時 fallback `學制代碼`。
3. **GWT** HEDB blank `B/D/H`，**then** importer 會把三個 detail percentage 值寫成 `0`。
4. **GWT** 缺少必要 header，**then** importer 在 `Validate` 階段停止。
5. **GWT** invalid command options，**then** command 層回傳 structured failure。

## Acceptance

1. 兩份 raw workbook 都先經 Python normalization。
2. 先做 JSON replay，驗證 source row counts、prepared master rows、prepared detail rows。
3. 用 shared bootstrap renderer 建 acceptance DB，必須包含 `SYS_B_UNIVERSITY`、slice-specific `SYS_SYSTEM_DET`、`SYS_SEQ(SEQRPT)`、以及兩張 target table。
4. HEDB / TVEDB sequential MSSQL import 後驗：
   - total master rows = `3667 + 949 = 4616`
   - total detail rows = `4616 * 13 = 60008`
   - `SEQ_RPT.NOW_VALUE = 64624`
   - master / detail 各自 `RPT_SEQ` continuity
   - `GROUP BY DataSource` row counts
   - `B/D/H` spot checks（HEDB blank -> `0`；TVEDB `%` literal -> same numeric）
   - TVEDB synthetic blank `學籍分組` 仍會在 importer 端 fallback 成 `"-"`
