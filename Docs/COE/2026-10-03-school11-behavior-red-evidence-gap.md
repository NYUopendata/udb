# 校1-1 behavior RED 證據缺口

日期：2026-10-03。狀態：本地流程根因修復及補救驗證經Root審查通過；歷史缺口保留，遠端CI／SQL驗收未完成。不再等待例外批准。

## 範圍與證據

分支 `refactor/school`，基線 `00bbda94f3c83bd6f77f4770cbfe08fec296f20f`，未提交的校1-1新CLI。初版0.1測試因缺SchoolFees型別無法編譯，卻在作業紀錄稱為RED。Root reviewer於本輪複審發現，要求分離scaffold失敗與behavior RED。

本地原始receipt：`/tmp/udb-school11-red/events/root/2026-10-03/events.json`。後續審查、修訂、有效RED與負向控制逐項證據见 [校1-1 review](../../src/cli/docs/school/report-migration/school11-review-2026-10-03.md)。沒有遠端CI run ID：本次尚未commit／push／提交PR，遠端CI未執行。

## 根因與影響

根因為流程分類錯誤：未先建立可編譯的最小boundary stub，將scaffold編譯失敗誤認行為RED。不是環境flake，也不是已證實的資料損毀。初版無法證明fill前測試曾以預期業務差異失敗；不能事後改寫次序。後續0.2 provenance、0.3完整write plan／output、0.4physical blank則有可編譯的實際assertion RED，應分別保留。

精確時間線：13:24:33（UTC+8）新增原10個case，沒有DTO／可編譯stub，隨即執行test skill；13:24:37實際dotnet test exit1，SchoolFeesChargesStandardsTests.cs(8,20)出現CS0246：SchoolFeesResolvedRow不存在。原始完整stdout沒有Test run、discovery或test result。此時工具事件明記FAILED、tests_passed=false、gates_unlocked=[]，並未授權RED或自動解鎖；agent仍人工把一般失敗升格有效RED並進入fill，是主要根因。

工具助因不是產品修復依據：test skill把assertion及build失敗同列logic-bug，reason明寫assertion-or-build-failure；stdout_preview只取最後40行／4000字，實際CS0246被後方warnings擠出。外層exit0是事件發布成功，內層dotnet exit仍1。這些資訊粒度較粗，但不能免除人工核實責任。本輪不擴改Agent repository公共skill。

## 限制與修復

- 立即更正review：0.1記scaffold failure及缺證，不再稱test-first PASS；整張不標CLI_DONE。
- 使用者未接受例外，而是要求根因修復。Root核准隔離副本stub補救與本repo SOP客觀RED gate，兩者現已review PASS。後續先完成長期acceptance oracle再按既定gate啟DB，不再等待例外批准。正式DB保持零連線。
- 在獨立暫存source複本進行9項compile-time mutation；每次只一個錯誤，成功編譯後既有behavior assertion實際失敗。涵蓋文字費用、firstwins、missing key、完整路徑來源、非法年度、raw-year grain、年度表示、學制header順序、必要表頭。補證顯示現時測試敏感度，不是原先RED。
- 任務mutation機制不納入長期測試專案；長期保留單目標behavior regression本身。

## 驗證及警告分類

Root已判定補證足以支持測試敏感度，但不能補回歷史test-first順序。最新架構為PASS_WITH_CONDITIONS，與已通過的流程根因補救分開裁決。本地五個.NET專案實際runner receipt彙總1579 passed、1 SQL test skipped；SQL測試刻意未給連線，不算完整資料驗收。Python220 passed，先前缺openpyxl collection失敗屬環境失敗而非產品RED。

既有測試的nullable及xUnit2031警告不屬本次校1-1新增runtime錯誤，記為基線follow-up，不擴張修改其他表冊；mutation複本的unreachable警告由compile-time selector造成，只限任務複本。新的reader nullable警告已修正。遠端CI未跑，故不滿足general COE的CI關閉條件。

## 預防及決策

後續切片需先建立可編譯boundary stub，分別記錄環境失敗、scaffold失敗、behavior assertion RED，review確認第三類後才fill。補證或green不自動解除gate。此次尚無重試迴圈或未知根因，不新增循環模型。

Root已核准以隔離副本還原原10個case，測試檔SHA固定為5446aeec4a470dac5c0e7109a88f49d4fcd05f1aa045ae838f137db14fceafee。DTO存在、Rules／Shape回空typed batch且不throwNotImplemented；build成功0error、discovery列10後，TRX確認10實執行／10assertion fail／0pass／0error／0abort。補救RED與GREEN仍分別記錄review，不把現時補救寫成歷史test-first PASS。

本repo SOP1.19.1已加入build/discovery、指定IDs、完整log/TRX、實際process exit與失敗原因review；沒有增加family專用長期runner。Root已直接核10個RED assertion、GREEN TRX與不變testSHA，並核SOP精準diff。狀態：historical_sequence_gap **retained**；remediation_red_green **PASS**；new_gate **PASS**。原先RED缺證不抹除，不宣稱歷史test-first PASS。遠端CI未跑，SQL驗收未完成，未commit／push。

## 補救證據保存

完整logs、TRX、原tests與stub/current快照存於repo相對路徑`src/cli/.local/school11/remediation/`，只作任務證據，不進長期tests。`proof.json`列逐test IDs及RED原因，build-red.json／build-green.json保留完整建置stdout／stderr。RED及GREEN的build exit均0、discovery exit均0且恰10case；測試實際exit分別1與0，TRX均10executed、0error／0abort／0notExecuted，結果分別10failed與10passed。

| 證據 | SHA-256 |
| --- | --- |
| snapshots/original-tests.cs（RED與GREEN同byte） | 5446aeec4a470dac5c0e7109a88f49d4fcd05f1aa045ae838f137db14fceafee |
| snapshots/stub-stages.cs | 1d9f08bbde4d2fa1e29d36881ce185c988caa2a25e0fafd8a0005052add4654c |
| snapshots/current-stages.cs（同本worktree） | 4329a30002fb87f50f2c308dc898463ee225765336a573a7aa2ffe29f8bebd75 |
| evidence/red/red.trx | 705801dce1595dc5b66a5c00fe9dafa58e536d50319ee53891d852debe9aeaef |
| evidence/green/green.trx | 87bcc93a5fb11d9caba5a7e814c6ac9aea7940d46f6df9f99ff7bee2da6c0299 |

## 原10個case與契約對應

所有RED為空stub造成的真實assertion失敗，沒有NotImplementedException、unexpected pass或測試未執行；GREEN使用完全相同tests。下列為現時補救，不是历史證據。

| Case（類別SchoolFeesChargesStandardsTests） | 契約 | RED → GREEN |
| --- | --- | --- |
| Rules_preserve_fee_range_and_null_literal | fee_values文字保留 | Assert.Single空列 → PASS |
| Rules_keep_first_resolved_grain_row | duplicate_policy first_wins | Assert.Single空列 → PASS |
| Rules_do_not_skip_missing_university | missing_university空key保留 | Assert.Single空列 → PASS |
| Rules_preserve_filename_precedence／高教-技專-統計處 | DATA_SOURCE ordered lastwins=STAT | Assert.Single空列 → PASS |
| Rules_preserve_filename_precedence／高教 | DATA_SOURCE=HEDB | Assert.Single空列 → PASS |
| Rules_preserve_filename_precedence／技專 | DATA_SOURCE=TVEDB | Assert.Single空列 → PASS |
| Rules_preserve_filename_precedence／unknown | unknown_data_source空 | Assert.Single空列 → PASS |
| Invalid_year_fails_instead_of_skipping | invalid_year fail_not_skip | Assert.Throws未丟FormatException → PASS |
| Distinct_raw_years_are_not_deduplicated_after_numeric_conversion | raw_year grain保留 | Assert.Equal預期2實際0 → PASS |
| Shape_preserves_empty_remark_and_formats_year_as_text | year_storage與empty_remark | Assert.Single空列 → PASS |
