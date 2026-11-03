# 教1-2 初次實作架構審查

狀態：root 最終獨立 review PASS_WITH_DISCLOSED_LIMITS；本地commit `3c7c305ffa730646a185eb5dc86ad1a4f671f89c`，CLI_DONE（隔離），formal reference未驗。歷史初次fill記錄僅作追溯。

使用者已明確批准：納入三項 canonical 職級轉換並驗證報表結果，限定本次匯入，不更新歷史資料。Root r4 複審為 PASS_WITH_CONDITIONS：七 bindings／shared support／Period 技術投影通過。Root 另審核 bundle manifest `26b63befcc703cca96c47b4769ede52874cd9657afa70ff59ac65c1ae7845f6e` 後批准建立專屬隔離 DB；schema gate 與真 SQL Dapper Period 已 PASS。正式 reference 仍 NOT_RUN。

## 正式 authority 與變更

- `teacher-stat-teacher-integration.contract.yaml` v1.0.5：17欄來源、22欄SQL，七階段。
- 原 candidate v0.0.1 已 superseded，不再作 runtime authority。
- 三項職級轉換只套本次新列；不更新既有資料、不發布 ACTIVE。
- 學校採共用 Current／non-old／active／unique lookup，明列與舊 first/current:false 的差異。
- manifest原路徑分類；hash驗證先於 lookup。Reader只處理OpenXML與physical Blank，不含業務規則。

## 建置與 fresh Roslyn

- 必要 CLI build 成功，0 diagnostics；build skill log `/tmp/build-log-us6kwper.json`。
- fresh semantic inputs：`/tmp/teacher-roslyn-inputs-20261003`。
- 首次 graph `/tmp/teacher-roslyn-graph-20261003.json`：3 projects、1752 types、4748 methods、16882 calls、273 stage bindings、0 compilation errors。
- 教師 pipeline 正好7個實際 definition bindings；executor參數解析為該 definition field，不是以命名猜測pipeline。
- Rules的輸入只有 materialized DTO/snapshot，未引入QueryService／Dapper／IO。
- ReadSource實際呼叫 report-specific reader、共用school port、period port；Commit呼叫單persistence port。
- JSON與MSSQL消費同一provider-independent plan；Prepare設定serial/HAVE_DATA/ACTIVE/Robot等，adapter僅keys/clock與技術投影。
- CLI duplicate dry-run補上一個compiled red後改為usage error，最終graph會重跑，不能拿修正前snapshot冒充最終版。

## 首次 fill 歷史（不是最新進度）

- 57 compiled red：Rules45、provenance4、output guard1、provider1、reader5、command1；compiler failures不計入。
- Full green **NOT_RUN**；Seedflow／22欄/schema／provider／command變體仍需補足測試與執行。
- Normalization teacher schema registry、真來源 lexical parity、報表多層68numeric欄oracle尚待完成。
- SQL雙輪／rollback／view驗收 **NOT_RUN**；DB未建立；正式reference **NOT_RUN**。
- Root預審發現平行support未核准，已改shared ImportRequest與AccountingSeedPipelineContext／StageExecution／ErrorMapper，刪除未交付的重複support檔。
- Root核准超寬列不可裁切，新增compiled red後改只pad；relative sourcePath拒絕與InvariantCulture日期亦各有實際assertion red。
- 補正red共4個（sharedrequest、rowwidth、relativepath、culturedate），累積61；重新fresh scan與root複審前不跑green。

## 補正後 fresh scan

- Build `/tmp/build-log-kyl6aqka.json`：0 diagnostics。
- Graph `/tmp/teacher-roslyn-graph-20261003-r3.json`：3 projects、1746 types、4731 methods、16862 calls、273 bindings、0 errors。
- [教師部分觀測投影](architecture-observed.json)保留7個bindings、sharedsupport／query／reader／persistence邊界calls與來源hash；完整graph為本機evidence，不宣稱此投影是全部runtime行為。
- 最終 r5 `/tmp/teacher-roslyn-graph-20261003-r5.json` 維持上述 counts 與零 diagnostics；root 已確認七階段實接線、無平行 support 框架，Period int→varchar 技術投影通過。

## 最新驗證

- Unit 1305、Functional 205、Architecture 37、Analyzer 9、Integration 64 本機案例、Python 227 全 PASS（含4種teacher真產物JSONSchema guard）。
- 實際隔離 SQL 的通用 Period 測試 1/1 PASS；正式 reference 測試不連線、不列 PASS。
- 17 欄真來源 58,098 行、987,666 cells 原始→normalized 全相符。
- 首輪 JSON／SQL 22 欄全相符；PART1 9,996 cells 與原 view 2,793 cells 全相符；哨兵 22 欄不變。
- 第二輪同庫 append 116,196 列、第一輪 hash 不變；PART1／view 全欄符合2倍期望。四個失敗案例皆全列＋SEQ回滾；合法2列重試與CP950中文150bytes邊界通過，原始116,197列不變。
- 首輪 SQL 已寫入後，驗收驅動 FreeTDS 把 CP950 varchar 解碼為 latin1；伺服端 nvarchar 投影證明資料庫中文正確。只以唯讀方式恢復核對，沒有重匯／reset。receipt 明列 recovery，不偽造已遺失的首輪 stdout outcome。
- 對應進度以 [verification-progress.json](verification-progress.json) 與隔離驗收 receipts 為準。

## 最終獨立 review 補證

Root 已讀完整 runtime／純 report oracle／task runners，重核receipt與runner hashes，並獨立唯讀連隔離DB，確認116,199列／SEQ116,198與receipt exact相同、retry前全部列hash不變，四種失敗確在預期boundary。驗收主體 PASS_WITH_DISCLOSED_LIMITS（首輪stdout未保留／readonly recovery、formal NOT_RUN）。Root另以test skill獨立跑純oracle3/3PASS，state `/tmp/teacher-root-oracle-review-20261003`。

讀取 school SOP 1.19.1 新Behavior RED gate後，精確發現歷史10例NotImplemented stub不符新門檻；已依root核准隔離remediation。原3test bytes不變，build/discovery成功，10例皆實际Assert RED；root審後填回production bytes，10例GREEN。保留historical_sequence_gap，不改寫原始test-first歷史。見[COE](../../../../../../Docs/COE/2026-10-03-teacher-integration-red-stub-evidence-gap.md)及[逐案憑證](red-remediation-evidence.json)。
