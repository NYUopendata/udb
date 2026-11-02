# 校4 交接

校4四個113/2與114/1平面來源已完成離線migration、root A–E review、4JSON／雙輪SQL／各profile回滾重試與獨立逐欄重算。最終4,912列含sentinel，SEQ4,912；[驗收紀錄](moe-lecture-info/acceptance-2026-10-05.md)與封存為證據入口。

下一張校5：`FrmStatUniversityLibeary.cs` → `STAT_UNIVERSITY_LIBEARY`。須重新依現行SOP完成來源／legacy／schema契約、有效RED、架構、隔離SQL驗收及scoped commit；不得直接套校4的dedup、current、Int32、report period語意。等待root確認本次hash/clean後再交下一張，尚未編輯校5。

校4限制：正式schema／identity／collation與references未驗；CP950與identity為離線overlay，學校/current/name/period皆synthetic。校17歷史DONE仍須本輪新版SOP最後補驗審查。未push、未部署、未連正式DB。

可重用流程入口：

- 獨立驗收runner：`src/cli/tools/acceptance/school_moe_lecture_info_acceptance.py`，僅重用manifest/loopback/raw logs/no-reset/rollback框架；校5oracle及欄位規則須獨立重寫與有效RED。
- RED命令及TRX/SHA索引：[behavior-red.md](moe-lecture-info/behavior-red.md)。Python interpreter `/tmp/udb-school12-relocate-venv/bin/python`。
- 真Roslyn：`src/cli/docs/shared-cli-runtime/roslyn-architecture-audit-2026-10-01/reproduce/collect.py <repo> <inputs>`後以`reproduce/execution-roslyn/ExecutionScanner.csproj`執行`<repo> <inputs> <output.json>`；再由slice `architecture.py observed --roslyn ...`比對鎖定Expected。
- coding：`/home/cys/core/projects/Agent/.venv/bin/python /home/cys/.codex/skills/coding/scripts/coding.py`；session validate的stdout是event，worklog render須取其`artifacts.validated_bundle_path`，不是直接讀event JSON。
- 新隔離容器入口：`core/operations/import-acceptance-db/run.py --artifacts <已review包> --name <全新名稱> --port <未使用loopback port>`。校4僅獲准提交經root核實後stop保留資料，不准rm/reset或操作其他容器。
