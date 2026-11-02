# 校1-2 Behavior RED 證據

Stub 與測試快照：`src/cli/.local/school12/red/snapshot/`；每檔 SHA：`snapshot-hashes.json`。尚未 fill。

- Build skill：`build-event-final.json` SUCCESS，原始 build stdout/stderr 已保存；另 `build-direct.process.json` 真正 dotnet build exit 0。
- Discovery：`discovery.process.json` exit 0；完整 `discovery.stdout.log`。
- .NET：`red.process.json` exit 1；`red.trx` 53 executed / 53 assertion failures / 0 pass / 0 skip。
- Python：`python-red-unittest.process.json` exit 1；`python-red-unittest.xml` 5 executed / 5 assertion failures / 0 error。stdlib unittest runner，因此無套件安裝。
- 每 case：`expected-cases-review.json` 保存 ID/name/outcome/assertion；規則對應 `qa-plan.md` 與名稱。
- 初次 python pytest 無模組的啟動失敗另保留 `python-red.*`，不算 RED。

完整 raw stdout/stderr、argv 與實際 exit 同目錄，不以 build skill outer exit 或 test 一般 FAILED 作 RED 授權。需 root 確認後才 fill。
