# 助學金完整資料驗收

Version: 0.1.0；2026-10-01；final review PASS。

來源原始xlsx SHA256 `3b7ed9d55ee03f8b52b04d5ca7509ce80931e30c616694a5ca6fcd6c2938d512`；工作表1、303列、13欄、113/1、TVEDB。不是把114folder當成114data，也不是從result.xlsx取衍生結果。raw source唯讀；normalized source保持所有303列的cell值，manifest與validation report已保存。

命令：`python src/cli/tools/normalize_student_excel.py --source <authoritative-source> --config src/cli/config/student-normalization.headers.json --out <external-normalized>`。mapping `student-sird-assistances-for-student-tvedb`。

CLI從隔離bootstrap run-dir執行：`dotnet <clean-cli.dll> student-sird-assistances-for-student import --file <normalized-xlsx> --sheet 工作表1 --data-source TVEDB --target json --output <write-plan.json>`；接著`--target mssql`兩次，Test environment與local connection override只在/tmp。密碼只存原驗收credentials.json，oracle用SQLCMDPASSWORD，不納入證據。

驗收DB `IPWEB_ASSISTANCE_SOP_20261001`（同一隔離SQL2022 container、localhost14336的全新database，未變更境外生DB）。原始學校名單union147、0conflicts；period113/1=RPTMST1131。所有來源學校皆resolve，bootstrap target/SEQ起始0，dependency inventory四個真實objects、sharedbaseline其他objects只供bootstrap readiness。

Independent Python oracle：`python src/cli/tools/verify_sird_assistances_for_student_mssql_acceptance.py --source <raw> --normalized <normalized> --run-dir <run-dir> --server 127.0.0.1,14336 --database IPWEB_ASSISTANCE_SOP_20261001 --ddl Docs/ERD/HEIP_114_PRODUCTION/tables/SIRD_ASSISTANCES_FOR_STUDENT.md --output <facts>`。它自行讀original/normalized、exact legacy mappings、Int32 fallback、male-major expansion，不调用C# stage；逐列比較606個JSON物件與兩輪1212個DB物件，16欄schema／values／keys／audit全覆蓋。

| 判定 | 結果 |
| --- | --- |
| raw→normalized→JSON→DB | PASS；303→303→606→606，每輪606；第二輪總共1212 |
| 10類別／gender numeric buckets | PASS；COUNT、MOE_DOLLAR、SCHOOL_DOLLAR row counts與sums一致 |
| source C=A+B | 606checks PASS，C只verification，不加入persistence欄／row |
| JSON DB sideeffect | 前後target0、SEQ0，PASS |
| sequence across imports | 第一輪0..605、NOW606；第二輪606..1211、NOW1212；hex keys000000000001..0000000004BC，PASS |
| schema | documentedproductionDDL、SQL、DataTable、model16欄order/types/length/nullability，decimal18,2、runtimeTRX_DATE19與auditY/N/Robot/1，PASS |
| equivalence scope | TVEDB真实來源完整驗收；HEDB沒有正式source，只有共用來源碼／pipeline契約能力，不宣稱HEDB真实資料已验收 |

[機器事實](acceptance-facts.json)、[schema probe](datatable-model-schema.json)、[ledger](sequential-ledger.json)、[bootstrap](bootstrap-summary.json)、[normalization manifest](normalization-manifest.json)、[normalization verification](normalization-validation-report.json)。沒有source／output巨大檔／credential提交。
