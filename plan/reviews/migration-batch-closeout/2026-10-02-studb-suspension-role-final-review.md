# 學基庫休學角色修正：精確 staged 最終獨立驗收

2026-10-02。判定：**PASS**。沒有未解 finding。核准既有來源與授權 simulated-reference 範圍內的本批 closeout；正式 reference acceptance 仍為 NOT_RUN。

## 精確範圍與等價性

依 [第二人 review prompt](2026-10-02-studb-suspension-role-second-agent-review-prompt.md) 核對25個 staged files，逐檔確認 index bytes 與已閱讀 current workspace exact；`temp/` 未 stage，沒有 credentials／local override／normalized workbook。該25檔的 path與SHA256串列再SHA256為 `b3fe95d47c27b345a43f244efa5c1d011cb777b06879c3fb4d800b4f98a0cdb1`。本 review 文件及prompt範圍刷新由作者後續加入，再跑cached check。

Runtime僅既有 Stages／SqlPersistence兩檔。Year invariant移Apply第一private、Shape三key12字容量及adapter wide−1checked修正，與 [Design／QA PASS](2026-10-02-studb-suspension-role-design-review.md)／[architecture／tool PASS](2026-10-02-studb-suspension-role-architecture-review.md) 一致；原Count policy、counts-before-query、readonly HEIP exact-name／unordered TOP1／no ACTIVE／trim／missing empty與1:1八counts均保留。CLI positive year公開grammar不改；typed混合錯誤的structure-first是明示核准差異。沒有新增編排、query port、DTO copy、business engine、非負count限制、小計rewrite或runtime MAXrepair。

已對照legacy FrmStudbFllowUpOfStudentStatus、Public.GetHeipEduSystemIdByName及17欄production ERD。原source休學literal header正常，113原休學年度追蹤至114，不套用退學表頭typo／alternate決策。原每批AutoIncrement0碰PK的既有SEQ_RPT修復策略保持，sequence／Bulk共同transaction與未completed Dispose rollback不變。

## 獨立重跑與 live DB 複核

Reviewer實跑下列唯讀驗證，全部exit0；沒有匯入、reset、reference mutation、DDL mutation或runtime修改：

```text
python3 src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/studb-suspension/verify-acceptance.py --workdir /tmp/student-studb-suspension-role-20261002 --phase both
python3 -m unittest discover -s src/cli/tests/python -p test_studb_suspension_role_oracle.py -v
python3 src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/studb-suspension/capture-db.py --database IPWEB_STUDB_SUSPENSION_ROLES_20261002 --workdir /tmp/studb-suspension-independent-final-live --phase independent
git diff --cached --check
```

Capture僅SELECT；SQLCMDPASSWORD由既有安全檔傳入process environment，沒有輸出secret。另SELECT DB_NAME／target rowcount／MAX(RPT_SEQ)／NOW_VALUE／CHECK count，結果為明示isolated DB、1262 rows、MAX1261、NOW1262及CHECK0，故NOW>MAX readiness通過。

Both oracle直接核raw source pin `6434406762e7f257e6093d3894eec4740f015616625488b7032327d4ae2bae17`、兩列merged-anchor materialized headers對原sourcefacts、113year、631×13 raw／normalized lexical matrix與零data transforms；before／after各wholeJSON631、各two-run DB1262所有17欄、canonical schema／model／DataTable probe、八numeric buckets、1893個source-only小計與SEQ1262均PASS。Before／after probes亦exact，小計只是oracle驗收，不是runtime新增業務限制。

四項Python對抗controls PASS：signed Int32固定來源邊界、artifact identity／envelope、所有17DB欄位與完整欄位set/order、canonical pin不可self-rehash與model probe必填。Python oracle僅代表pinned來源token，不取代runtime CurrentCulture grammar。

新獨立live capture與原after完整bytes/hash一致：

| Snapshot | SHA256 |
| --- | --- |
| target rows | `bd5231d0bb7f7b39652a3cc09e499bf1f3763bec213cfd38c2aeb413873ca24e` |
| target schema | `0ec1fe260e19ea52f94ac66b179e10a23241a787ed81cdca2b30ba159b7ad0fe` |
| 全SYS_SEQ | `3114d58330ba34c40b75543f2670f96c0ea2c580e69175e0cd46f0fa3950e8ed` |

Full149schools與8HEIP所有rows逐欄exact原baseline，完整HEIP schema亦exact `original-education-schema.json`（所有column、type、length、nullable、precision、scale）；不是只核HEIP id長度。獨立證據保留 `/tmp/studb-suspension-independent-final-live/independent-final-facts.json`、readiness及七份capture snapshots。

## Actual negative、rollback與相容性

唯讀閱讀實際negative runner、七份失敗outcomes與hash assertions，沒有重新執行會改DB的runner。Canonical facts／stored outcomes／snapshot assertions一致：

| Case | 實際觀察 |
| --- | --- |
| Bulk CHECK failure | SQL實際CK_SUSP_ROLE衝突，已進Prepare、未成功Commit；target與SYS_SEQ共同rollback。 |
| missingSchool | UniversityKeyNotFound／UniversityId、零成功Commit。 |
| unavailableHEIP | ReferenceLookupUnavailable／EducationSystem、零成功Commit。 |
| actualLateSequenceOverflow | 臨時NOW2147483647建立overflow baseline、實际overflow在Prepare後；三snapshot對該臨時baseline unchanged，最後恢復NOW1262。 |
| CLI year0 | InvalidYear、無stage trace，before-read失敗，DB無變更。 |
| derived兩列lateInvalidInteger | 第三Excel列原末numeric欄InvalidInteger，無部分寫入。derived fixture sheet literal休學(全)，不是其他sheet名稱。 |
| lateShapeCapacity | 隔離HEIP暫擴13字、第3來源列EducationSystemId FieldTooLong，成功trace止於Apply、無Prepare／Commit；finally全部8rows與完整schema恢復12字。 |

普通negative-current／negative-restored的target／schema／sequence bytes均exact原after；overflow-baseline／overflow-current各三bytes也exact。Live full reference與schema／CHECK0複核確認temporaryfixture完整收回。

Missing-degree compatibility另完整631 rows與原after plan逐欄比對，唯一差異為educationSystemId空字串；JSON provider成功631／631、hasDatabaseSideEffects false。沒有新unknown-degree拒絕政策或partial-row遺漏。

## 驗證範圍與commit限制

已確認validation-facts全部八份log pins；完整CLI五project實際counts為Unit1226／Integration61／Functional195／Architecture37／Analyzer9，共1528 PASS；Python174 PASS；fullbuild0warnings／0errors。必要第一次build62既有warnings／0errors如實保留。Formal compiled red27＝15 assertion failures／12 controls，及focused40／7／4的限制沿architecture review；完整suite這次確有Architecture／Analyzer coverage。Reviewer未為此再重跑full suite。

Cached diff check PASS。作者已執行SQL／secret safe hook subset；impl commit的process-only hooksPath override與Linux全legacybuild/test限制沿既有已核COE，不能寫成全repo legacy或遠端CI通過。此review不授予新的skip exception。Commit前加入本檔／刷新prompt後應再cached check與既定safe hook，僅提交本批，impl與progress分開。

Evidence包含source workbook replay、兩輪DB完整parity與本次live snapshot confirmation，符合contract既有evidence分級；正式school／HEIP SQL **NOT_RUN**。模擬HEIP僅使用者明示授權acceptancefixture，無runtime mockbranch，不宣稱production-equivalent reference驗收。正式SQL到位必須新隔離庫／同來源／actual reference snapshot與coverage gate。

本休學PASS可作最後pipeline的本批closeout依據。全26的總board／圖與handoff仍由作者在implcommit後依已完成各slice證據收斂；正式CITY／HEIP reference、助學HEDB來源、四排除／兩取代與legacy COE等既有deferred狀態不因本review改變。

2026-10-02 全體收斂分類訂正：以上「會計11／77」依raw實際namespaces為Accounting10／70＋School.TeacherTeachingRatio1／7（非學生合計11／77）。學生26／182、37／259總數及所有簽核不變；目前精確分類與主線會計接線比對見final-role-facts.json。
