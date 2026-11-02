# 研究類正式參照隔離重播審查

## 批次範圍

基準commit `88170a24ef0b4ddeec16e134a72501b8e287b2e0`。正式HEIP_114_PRODUCTION只執行SELECT，擷取六張目標表schema、SYS_SEQ schema及三份參照；在新本機隔離庫驗收12個最新113年度來源profile。研2沿用研1raw入口。保留各slice既有lookup、補零、numeric轉換及FirstOrDefault；不變更產品runtime、原件或legacy。

本批候選檔案（未stage／commit）：

- `core/operations/import-acceptance-db/run.py`與`tests/test_run.py`：識別字允許ASCII大小寫，保留非法SQL token拒絕；22測試通過。
- `src/cli/docs/research/report-migration/research-migration-checklist.yaml`及`.md`
- `src/cli/docs/research/report-migration/formal-readonly/2026-10-05-*`
- `src/cli/docs/research/report-migration/formal-replay/2026-10-05-*`
- 本prompt及相同前綴second-agent-review.md。

## 審查證據

受保護本地目錄 `src/cli/.local/research-formal-replay-20261005/`：

- `bundle/snapshot.json`、`bootstrap.sql`：正式54個SELECT擷取；各欄bytes、PK／unique、identity(1,1)保留；不匯出正式報表列。
- `replay-task-attempt1.py`、`replay-task.py`：保留首輪研4oracle準備失敗與修正後resume；研4／研5使用既定來源型別轉換，raw parity獨立驗證。
- `replay/`：研1與研3各兩個來源JSON、SQL兩輪、首來源constraint rollback/retry。
- `replay-resumed/`：核對前次DB state及binary SHA後接續研4–7，不重置；收據合併前次證據並保存／複驗SHA。
- `../udb-acceptance-research-real-20261005/result.json`：新container、loopback14363、建庫及表數驗證。

## 必要判定

1. 先列findings；不能以腳本成功碼取代來源→DB全欄位及兩輪／rollback證據。
2. 複核原件SHA、normalized raw parity、原oracle、每次SEQ_RPT與DB identity、JSON零寫入、舊列／參照不变、六個slice rollback及retry。
3. 複核首次schema／reference bytes及resume狀態連續性、所有evidence hashes。
4. 多key只保證本快照查詢結果的執行對照，不保證正式跨server／未來第一筆穩定。
5. reference trigger省略、MTL view projection、SYS_SEQ從0起始是隔離限制；正式寫入／部署／完整歷史參照重播不在本次驗收內。
6. 完成結論限12個指定113 profiles；各歷史年度既有離線證據維持獨立，不將校名統一或教師分母當匯入gate。

## 診斷續跑

研6第二輪遭正式unique index拒絕，完整rollback。`replay-final/`接續四個研6／研7來源診斷，保留全部既有證據與hash；12個profile首次JSON／SQL通過，8個profile雙輪通過，4個profile重複拒絕且rollback；六次另行constraint rollback後重試通過。總收據success=false／BLOCKED，不把完整診斷等同正式migration通過。

## 提交前核准範圍

使用者已核准研6／研7「首次一致、重複拒絕且完整rollback」作為驗收條件；追加兩份contract.yaml的1.0.1修訂及formal-replay/2026-10-05-repeat-import-amendment.yaml。現行summary／清單列PASS，原始BLOCKED收據與363個hash不變。使用者已要求commit，所有本批文件納入選擇性stage；不包含.local原始reference、帳密或正式報表資料。

## 提交前驗證

- CLI `dotnet build --no-restore`成功，4項既有CS8602警告、0 errors。
- solution `dotnet test --no-restore`：1918 passed、1 formal-reference skipped、0 failed；TRX存於 `/tmp/research-formal-commit-trx/`。
- CLI Python suite：435 passed、28 subtests passed；operations suite：22 passed。
- `git diff --cached --check`通過；未設定core.hooksPath，預設pre-commit不存在。
- 核准修正後第二位agent review通過；363個原始證據SHA保持不變。
