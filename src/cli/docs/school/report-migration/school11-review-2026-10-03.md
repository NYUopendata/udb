# 校1-1 review 作業紀錄

本頁保留2026-10-03歷史過程。最新狀態：2026-10-05已依核准字元規則完成隔離庫雙輪／回滾／重試，見[驗收紀錄](school11-acceptance-2026-10-05.md)；下列pending描述不得沿用為現況。

狀態：in-progress；新隔離庫與readonly smoke PASS，首HEDB JSON在Shape編碼失敗；僅sentinel1列／SEQ0，等待使用者NBSP決策。雙輪SQL／rollback尚未完成，不代表CLI完成。

## 最新阻擋：target encoding 候選0.6

首attempt已經Root核准執行，但HEDB E588的U+F9E4在嚴格CP950 Shape失敗，未進Commit。原始727字元＋emoji控制的唯讀SQL/native診斷已完成；兩CJK相容字映成標準字，NBSP則被legacy bestfit轉成問號。候選／來源欄位差異／QA見[0.6修正提案](school11-target-encoding-amendment-proposal.md)。NBSP selected:null，runtime未更動，正式contract仍0.5。

失敗before／after SHA同為`e71bd97fcfd75939cceaae3449b15f98cf09989cb11f91083c724b4791e2ff43`；DB只有完整GUARD sentinel及SEQ0。taskrunner缺write-plan先FileNotFound，外層exit1有實測，CLI子程序exit沒有落receipt，不得把程式推論2寫成實測。已修taskrunner先保存failedreceipt再assert，不補造舊receipt。續跑必須另目錄、原attempt hash綁定＋精確containerId＋唯一sentinel17欄／SEQ0 guard，不重插sentinel或reset；等待決策和修正review後才續跑。

## Acceptance oracle contract0.5／RED gate

- 範圍僅長期獨立驗收工具，不更動已核 runtime 業務規則。原始 openpyxl＋reference snapshot 是 expected，JSON／SQL 是 actual。
- 第一組26案例：compile exit0、collect26 exit0、pytest exit1，26 assertion failures／0errors／0skip；Root已核RED並批准pure helpers fill；同test SHA `26b0df233bdf5eb90a531a8a3405fedd72ce75fb48849d60c24dfaad6bf71743` GREEN26。完整證據 `src/cli/.local/school11/oracle-red`。
- Root pure review發現 identity101/3 被寫死為長期預設，判阻擋；已改成必填reviewed acceptance profile（identity、collation），7001/7第二profile regression經RED→fill→GREEN。這是驗收器缺陷，不改 runtime allocator。
- Process／replay／transport：`src/cli/.local/school11/oracle-replay-red/proof.json`、`red.xml`、完整stdout/stderr與collect。compile0、collect56 exit0、pytest1，29 assertion failures／27passes／0errors／0skip；Root已逐項核RED後批准fill。27pass含原26及missing snapshot拒絕案例：後者因reject-all stub已拒絕而通過，不算新行為RED，需valid receipt RED配對消除false-positive。
- 後續每組新增QA先RED再經Root批准fill：evidence-red2（65case）、marshaller-red（71case）、main-binding-red（79case）、schema-cli-red（85case），各proof保留當時command／exit／testSHA／full logs／JUnit。實際camelCase wrapper、完整7stage、artifactPath／argv／source／live終態、JSON無DB效果、時間窗串接均已納入。
- 純工具階段GREEN85，Python suite305passed（`src/cli/.local/school11/oracle-python-full.xml`）；當時資料庫NOT_RUN。後續transport修正與實smoke如下，不把此早期GREEN升格成表冊SQL驗收。

### Transport／schema review findings

- SQL query誤用`SEQ_NAME/SEQ`，實際DDL為`ID/NOW_VALUE`。根因是transport mock只回通用JSON，未約束DB欄名。修正先於該回歸測試，明記流程順序，不回填原始RED。長期test從repoDDL抽欄建SQLite驗name binding；隔離補證`src/cli/.local/school11/sequence-query-namebinding.json`保存舊query SHA `4e247a354d89c8356ae87ffccb4216bee5ec037a2a77c5ad64f78e4535a0e9c0`→拒絕、新query SHA `1512fdeb97ed5aa5dd83cae22c50864b45f57c0d8618b829b3278c3881d04851`→接受。這不是MSSQL dialect或live SQL驗證，所有fixed queries仍待真庫執行。
- Oracle誤把所有文字欄視varchar。Root指出後完整讀17欄DDL／bundle：CHARGES_STANDARDS_KEY、HAVE_DATA、ACTIVE、TRX_DATE、TRX_USER_KEY為nvarchar，sys.columns byte lengths分別24/2/2/38/24。真schema positive／downgrade RED後修正；byte19負例原先被錯type遮蔽，另以`schema-byte-sensitivity.json`證明忽略byte的inmemorywrapper讓該長期case assertion失敗、production則PASS，未改production檔案。PK經ERD及bundle確為RPT_SEQ。
- Root實測sqlcmd18.6確認`-h -1`和`-y 0`互斥；4案RED（`oracle-sqlcmd-red`，89case，4fail85pass，0error/skip）及字串內chunk追加2RED經審查後移除-h並加入NOCOUNT／完整JSON stream解析。Microsoft參數說明：https://learn.microsoft.com/en-us/sql/tools/sqlcmd/sqlcmd-utility?view=sql-server-ver17
- 新school庫首次smoke確認endpoint乾淨JSON，但empty target直接FOR JSON stdout0bytes而被parser拒絕。單純scalar外包又回NULL；唯讀`scalar-probe-v2`實證COALESCE固定scalar framing對空集合、SEQ非空及75000字元中文／空白exact parity。新framing RED後Root批准fill；不把任意空stdout默認成功。

### 隔離bootstrap／readonly smoke

- Root核manifest `8863fedb6f48db8867b37fe9deb42cff18dd809d0fb6f10c684ce1b04e52c37d`及6SQL／2contract後，operations建立唯一`udb-acceptance-school-20261003`、loopback14345、`IPWEB_SCHOOL11_ACCEPTANCE_20261003`成功。只00/01/02/03/90，沒有04/reset，沒有改其他容器。
- `src/cli/.local/school11/smoke-v2`全部11呼叫（inspect＋endpoint＋9fixed queries）exit0，17欄真schema／PK／identity101/3／CP950完整核對、139eligible學校、8來源學制＋1baseline；target0列，SEQ0。reader-result SHA `4c29fcd2bdb7f3fe32f1c2ff0522287cfad86c0226d9ab8077ed175c8ff3eba6`；summary SHA `089a238d2608a08063a6ad841971900d36557cfac98cffdc02b1a35bca46c417`。
- framing後完整Python314passed（school94），`src/cli/.local/school11/oracle-framing-green.xml`。這關閉了fixedquery欄名／sqlcmd選項／emptyJSON的真SQL有效性問題；尚未執行表冊import或rollback。
- 任務runner`src/cli/.local/school11/run-acceptance.py`經Root核准後首次執行，結果及目前停止界線見首頁最新阻擋。正式DB零存取、正式schema／reference NOT_VERIFIED。

## Baseline／contract／QA

- 基線 `00bbda94f3c83bd6f77f4770cbfe08fec296f20f`，functional 205 passed；test skill receipt `/tmp/udb-school-baseline/events/root/2026-10-03/events.json`。
- Target逆查：`SIRD_SCHOOL_FEES_CHARGES_STANDARDS_STATISTICS` 無既有CLI引用。全18張盤點另發現校8/9與10/11可承接既有student command，不另建重複writer。
- `/root` reviewer 查 legacy/Public.cs、現代 DapperUniversityQueryService、source observations 後核准0.1 scope／QA：raw-year五欄firstwins，費用文字與NULL literal，shared-current已存差異／missing空key，system firstrow/empty與header順序覆寫，YEAR int→varchar，remark空字串。
- 預期架構鎖定於contract narrative；ReadSource效果讀檔／readonly snapshot，Rules純業務、Shape容量、Prepare計畫、Commit port。新System QueryService只用既有IDbConnectionFactory+Dapper。
- 0.1 scaffold failure：`/tmp/udb-school11-red/events/root/2026-10-03/events.json`，缺SchoolFees型別而編譯失敗，**不是有效 behavior RED**。初版核心規則沒有留下「可編譯、因預期行為不成立而失敗」的先行證據；不得回填為歷史 TDD PASS。

## 流程偏差／COE（待複審）

正式事件記錄：[校1-1 behavior RED 證據缺口](../../../../../Docs/COE/2026-10-03-school11-behavior-red-evidence-gap.md)。使用者要求找出根因解決，未接受例外；隔離stub補救与SOP新gate均已Root review PASS，不再等待例外批准。後續SQL驗收仍未執行，整張尚未完成。

- 原因：將缺型別的 scaffold 編譯失敗錯當行為 RED，未在 fill 前建立可執行的最小 stub。影響為 0.1 核心規則 test-first gate 缺證；後續 0.2–0.4 行為 RED 不受此項否定。
- 處理：negative control先補現時測試敏感度，再於獨立副本還原原tests與可編譯stub作RED→GREEN補救；**不是原先 RED**。Root已逐讀10case的補救RED及填回當前實作後的10GREEN與完整logs，兩者確認PASS。
- 預防：後續切片先建可編譯 boundary stub，確認測試因規則差異失敗而非編譯／環境失敗，再 fill；環境、scaffold、behavior RED 分別記錄。
- Gate：Root已直接核隔離stub的RED與現實作GREEN全部10case、TRX與不變testSHA，historical_sequence_gap **retained**；remediation_red_green **PASS**；SOP1.19.1 new_gate **PASS**。本地流程根因修復已通過，不再等待例外批准；不可藉現時補救宣稱歷史test-first PASS或CLI_DONE。

完整補救證據保存在repo相對`src/cli/.local/school11/remediation/`，原10case與contract mapping及各SHA見正式COE。tests SHA `5446aeec4a470dac5c0e7109a88f49d4fcd05f1aa045ae838f137db14fceafee`全程不變；RED TRX `705801dce1595dc5b66a5c00fe9dafa58e536d50319ee53891d852debe9aeaef`，GREEN TRX `87bcc93a5fb11d9caba5a7e814c6ac9aea7940d46f6df9f99ff7bee2da6c0299`。兩次build與discovery各exit0；實test exit1→0、10executed/10failed→10executed/10passed、均無error/abort/skip，完整stdout/stderr保留。

### 現時 mutation 補證（不是原先 RED）

在 `/tmp/udb-school11-negative-control.MdBG2X` 獨立複本，以compile-time selector每次只啟用一個變異；沒有改本worktree runtime，沒有新增長期mutation runner。每項均成功編譯才發生指定assertion失敗。receipt目錄為 `/tmp/udb-school11-mutation-<代號>/events/root/2026-10-03/events.json`。

| 代號 | 可控錯誤 | 回歸測試觀察 |
| --- | --- | --- |
| fees | 費用文字改0 | 預期20075~26340、實際0；1 fail |
| dedup | 反向列順序使lastwins | 預期first、實際second；1 fail |
| missing | 空學校key略過 | 預期一列、實際空集合；1 fail |
| source | DATA_SOURCE強制空 | HEDB／TVEDB／STAT／parent token四例fail；unknown一例pass |
| invalidyear | 錯年度改0 | 預期FormatException、實際未throw；1 fail |
| rawyear | 去重前年度轉數值 | 預期2列、實際1列；1 fail |
| yearshape | YEAR輸出0114 | 預期114、實際0114；1 fail |
| system | 忽略後方名稱header | 預期空結果覆寫、實際SYS-RB1；1 fail |
| headers | 不驗必要表頭 | 預期失敗、實際成功；1 fail |

此補證顯示現有測試能辨識上述規則退化，但不補回歷史test-first次序。其他固定欄、output、blank語意的0.3／0.4 genuine RED另記，不與此合併；後續隔離stub補救另存證據。

## 審查發現與處理

| Review | 判定 | 處理與證據 |
| --- | --- | --- |
| normalized路徑不等於legacy原始完整路徑 | 阻擋 | Root/research交叉review核准0.2：required既有manifest；source原檔可讀與兩端hash先於lookup。3個實際red（missing manifest、output tamper、original identity）：3 fail／213 pass，`/tmp/udb-school11-provenance-red/events/root/2026-10-03/events.json`，之後fill。 |
| SQL補固定值而JSON缺固定欄 | FAIL | 0.3先修contract／red；ReadSource單次可注入clock一路不可變傳遞，Prepare完整17欄，SQL只替換business key。`/tmp/udb-school11-projection-red/events/root/2026-10-03/events.json`。 |
| output可能覆寫原始／normalized／manifest | FAIL | 0.3 fresh output preflight + FileMode.CreateNew原子寫，不fallback覆寫。與完整plan同輪red。 |
| Shape CP950隱含DB假設 | PASS_WITH_CONDITIONS | contract明列Chinese_Taiwan_Stroke_CI_AS/codepage950離線假設；bootstrap實核前不得SQL signoff；正式metadata仍未驗。 |
| legacy physical Blank不等於空字串／空白文字／formula | FAIL | 0.4先修contract並3個獨立red，`/tmp/udb-school11-blank-red/events/root/2026-10-03/events.json`；reader改判儲存格physical blank，不使用IsNullOrWhiteSpace終止。 |
| domain normalization entrypoint | additive design approved | 同一normalize_excel新增school metadata profile，不另寫腳本；pytest首次缺module只算環境失敗，切既有Agent venv後1 fail／8 pass（school dispatch缺少），`/tmp/udb-school-normalization-red2/events/root/2026-10-03/events.json`，才fill。 |
| Shape全域Encoding.RegisterProvider | 技術pure邊界修復 | Root再審指出全域註冊有副作用；查本機NET10 EncodingProvider API確認有fallback overload後改直接CodePagesEncodingProvider.Instance.GetEncoding，不碰全域registry。新增CP950 50/51中文字容量與不可編碼文字regression；首次測試namespace拼錯編譯失敗只記authoring error，修正後重跑，非behavior RED。 |

## 架構掃描

- 初版 `/tmp/udb-school11-graph.json`：1750 types／4728 methods／16793 calls／273 bindings／0 diagnostics。
- provenance版 `/tmp/udb-school11-provenance-graph.json`：1750／4733／16818／273／0 diagnostics。
- 完整plan／clock／physicalblank修訂版 `/tmp/udb-school11-reviewed-graph.json`：1750／4737／16824／273／0 diagnostics；三project compilationErrors均0。Root逐讀reader／Prepare／provider及七bindings後判定架構 **PASS_WITH_CONDITIONS**，准許fullgreen與bundle準備，但未准許啟動DB。
- 條件現況：CP950 collation已經隔離DB smoke實核，但source字元映射另遇首頁問題待決；ReadSource提前lookup錯誤優先序已明列；source→normalizer blank cell type限制已用兩指定來源逐cell oracle驗無blank資料列，不宣稱一般輸入皆等價；0.1 RED流程偏差COE補救已獨立review PASS。共用sequence int overflow為baseline風險未修，驗收只使用安全初值，不宣稱極限容量已通過。
- local encoding修正版 `/tmp/udb-school11-local-encoding-graph.json`：1750／4736／16824／273／0；Root確認沒有global RegisterProvider。Unit最新1250 passed（`/tmp/udb-school11-local-encoding-unit2/events/root/2026-10-03/events.json`），其餘五project彙總的1579/1skip是前一輪，見green JSON，不混成同輪已重跑。
- Bundle準備階段（歷史）：Root核6個SQL artifacts hashes、02identity(101,3)、90完整17欄及collation／sourcecodecoverage、03八個獨立synthetic mappings，技術PASS；當時DB尚未啟動。後續啟庫／smoke已完成，見上方現況，不沿用當時零DB狀態。
- 前兩次歷史掃描當時未取得Root架構PASS；後續完整plan／clock／physicalblank與localencoding fresh scan取得上述review判定。現在SQLbootstrap／smoke已完成，來源表冊驗收未完成，未commit／push。

## 限制

原始兩Excel SHA保持；校1-1來源高教1846、技專1173列，初盤raw-grain duplicate0與後續fixture lookup各按證據分開。來源有alphanumeric 1R03、文字費用範圍。正式DB零存取；Docker僅新增獨立school容器，現存sentinel1／SEQ0，其他容器未變；未完成gate保留pending。
