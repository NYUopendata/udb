# Internship：獨立 oracle／baseline review

日期：2026-10-02。範圍：internship/verify-acceptance.py、capture-db.py、source-manifests.json、before-department-text-facts.json及九個Python adversarial cases（原七個＋兩個 P2 regression）。只讀code／保留exports，不修改runtime、不mutation／reset DB。

## 最新 verdict

**PASS：兩項 P2 已關閉，工具、完整 before-only 與 after two-round oracle gate 通過。** 以下保留初次 finding 的歷史；此 PASS 不含正在執行的 actual negative／reference restore 與 live DB final acceptance。Architecture gate 另以本日 architecture review 核對。

## 初次 findings／verdict（歷史）

**Tool gate暫不PASS：兩項P2待修正。** 不否定目前baseline實際數據，也不簽尚未完成freshRoslyn的architecturegate。

1. **P2 — schema probe optional。** main在存在probe才validate_schema，缺任一DataTable/model probe仍輸出schemaPASS；只能證明actualDB對DDL，沒有證明五model／DataTable alignment。Full oracle須mandatory五份probe，before-only若未提供亦須fail或明列alignment NOT_RUN，不能含糊PASS。補missing-probe反例。
2. **P2 — numeric lexical policies比runtime窄。** hours regex拒`.5`、`1.`、`1+`及`-0`，但原Number／nonnegative可接受；count拒Integer的`-0`。須依原Number／Integer lexical能力獨立實作，numericvalue非負判斷，不引進scientific／percent／blank或真正負值支援。補上述合法forms與原unsupportedcontrols，runtimepolicy不改。

## 已確認能力

Canonicalpins固定四config，workdirmanifest除paths／generatedtime逐欄exact，raw／normalizedhash重算與OpenXMLlexicalmatrix保留。Whole before／after artifact schema、完整metadata／orderedparents／children都由來源重建，既有8equity／10stats／5hours tokens／zero及source-major順序保留。Readonly name-onlyTOP1先選再KeyANDId檢查，不能跳過無效首筆。

business_id原trimsourceyear／school／dept＋UTF8SHA256前12uppercasehex，Institution包含industry；在targetDepartmentName NFKC前計算Id，沒有把storedname回灌hash。Before17字形例外由canonicalindex／id／source／db固定，對來源重建Id／name逐欄核對；after只InstitutionDepartmentName NFKC，其他欄exact、Situation不normalize，原Id／childId維持。

ActualrowexactSQLcolumnsets／每值／各rpt_seq與parentbusinessIds，比count／sum強；五DDL精確type、nullability、bytelength、precision／scale及order。SYS_SEQ完整snapshot與原before比較，沒有新增allocator使用。capture只固定五表SELECT／INCLUDE_NULL_VALUES／ORDER、sys.columns與完整SYS_SEQ，環境credentials、identifierguard、sqlcmd-b，無runtimeimport／reset能力。

## 獨立 before 驗證

獨立重跑七cases：7／7PASS；新兩P2不在原七cases。另以 `--workdir /tmp/student-internship-role-20261002 --before-only` 完整唯讀oracleexit0：四profilelexical／sourcepins及beforewholeplanexact，Institution3337+3344、Situation1512+1449；DB Institution6681／Equity53448／Situation2961／Stats29610／Hours14805，全欄／Id／parentlinks／DDL及17限定文字例外PASS，sequenceunchanged。此為目前提供probe的實際baseline，不表示missing-probe漏洞不存在。

Aftertwo-round、actualsecond／thirdBulkjointrollback、missingSchool／System structured fail-stop及reference restore均未簽。FormalreferenceNOT_RUN，使用者授權source-derivedfixture不等於正式DB驗收。FreshRoslyn／architecturegate亦另待handoff，不從oraclecode推得PASS。

## P2 獨立複核／resolved

本輪實讀修訂後工具及新增 tests，獨立重跑 `python3 -m unittest discover -s src/cli/tests/python -p test_internship_role_acceptance_oracle.py`：9／9 PASS。`require_schema_probes` 強制讀五份 probe，main 無 conditional skip；新反例逐一刪除每種 probe 都必須 FileNotFoundError，完整提供時五 tag exact。第一項 P2 關閉。

Hours 補原 Number 可接受的 leading-dot、trailing-dot、trailing-sign（含內部 sign 前空白）與 negative-zero；Integer count 補 -0。九 cases 核 `.5`、`1.`、`1+`、`1 +`、`0-`、`-0`，以及 double-sign／sign 後空白／true-negative／blank、原 exponent／percent、round-capacity 上下界反例。仍由 numeric value 非負判斷，沒有變更 runtime lexical policy。第二項 P2 關閉。

獨立重新執行新版 `verify-acceptance.py --workdir /tmp/student-internship-role-20261002 --before-only`，exit0：四來源 pinned hashes／lexical matrix／完整 ordered whole-plan、五表所有欄與 parent Id、mandatory 五 model／DataTable probes、canonical DDL schema 15／10／13／10／9 columns 均 PASS；before rows6681／53448／2961／29610／14805、17限定 DepartmentName 例外及 full sequence unchanged PASS。這次結果使用修訂後 mandatory probes，不再沿用原 optional gate 結果。Formalreference NOT_RUN；after／rollback／reference restore 留待 final handoff。

## 完整 after oracle 獨立複核

負向 harness 執行期間僅讀 retained exports，未下 live DB signoff、未 mutation／reset DB。獨立重跑 `verify-acceptance.py --workdir /tmp/student-internship-role-20261002` exit0。四 pinned profile raw／normalized lexical matrix、完整 before／after ordered whole-plan，五表所有欄／RptSeq／原 business Id／parent links／numeric buckets 均 PASS。After 兩輪 Institution13362／Equity106896／Situation5922／Stats59220／Hours29610，數值加總為 before 一輪的兩倍，full SYS_SEQ snapshot unchanged。

實讀 workdir acceptance-facts.json：before／after phases、rounds、五表 rows、sequence policy 與独立 stdout 一致。Repo schema-facts 五個 actualSql arrays 與 retained after schema exact；五個 modelAndDataTable arrays 與 mandatory schema-probe exact，15／10／13／10／9 SQL／DataTable／model column counts一致。工具再與 production canonical DDL 核 ordered SQL type／byte length／nullability／precision／scale，不以 CLR String 取代 SQL type 證據。

Before 固定17個 DepartmentName source／DB codepoint 例外與來源 Id 關聯逐一核；after expected 只 Institution DepartmentName FormKC，其他字串／Situation全欄 exact。Id 在 raw-source trim／SHA 生成，after 不回灌 storage NFKC；完整 before／after source-derived plan 與五 DB tables 的父子 Id 全欄比較 PASS，沒有用改 Id 掩蓋文字修正。四來源每輪同17個限定 NFKC projections，不是新增其他欄位 normalization。

Validation packet記錄 fullCLI1058（771unit／195functional／46integration／37architecture／9analyzer）、Python125、build0warning／error；此處核對 packet，未重新執行完整 suites。九 adversarial tests已於前輪獨立通過。Actual second／third Bulk rollback、missing reference fail-stop、restore與全snapshot hash仍待 final handoff；正式 reference NOT_RUN 不升格。
