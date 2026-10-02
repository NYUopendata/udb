# Legacy reverse／Root cause matrix／條件守則

Version: 0.1.0；2026-10-01。Authority：共用migration SOP 1.17.0、legacy FrmSirdAssistancesForStudent、production DDL。只遷移本slice。

| Legacy 事實／缺口 | Contract action | Test／acceptance action |
| --- | --- | --- |
| 所在folder是School，但Procedure歸Student；技專檔名TVEDB、高教HEDB | 新command明示data-source，只允許二者，避免正規化改名失去來源 | option拒絕，真實來源TVEDB parity |
| 第一個sheet、10個必需flat欄，逐cell trim，資料303列 | 指定工作表1；13來源欄完整保留，無data transform | full原始／normalized cell parity，header拒絕 |
| first row year/semester決定全批period，上→1下→2 | 本批113/1；拒絕mixed period，不新增跨期組合 | equivalent semester正向、mixed-period red |
| 六個int欄各自try/catch預設0，不清掉其他值 | signed Int32逐欄fallback，負值維持 | blank、invalid、逗號、decimal、overflow及後續欄 |
| kind只有6種exact map，其他trim raw | 校內住宿優惠維持原名、空名維持空字串 | exact／unknown／trim／empty案例 |
| 先全部male再全部female，兩次key配發 | Shape male-major，Prepare一plan；既有sequence port一次配發全批仍維持相同key順序 | 2來源order、source→JSON→DB606完整逐列 |
| legacy SQL沒RPT_SEQ而production DDL主鍵要求 | 如既有CLI，由SEQ_RPT hex key推導連續RPT_SEQ，transaction同bulk | two runs 0..1211、NOW_VALUE1212、schema16欄 |
| 大集合自行編排可能漂移 | Importer只委派既有Seed；泛型帶readonly source/ruled/target/plan | Roslyn call/binding gate、zero-commit fail-stop |

DB dependencies／DDL／seed／verify見contract inventory；shared baseline其他table不是本slice假造的call-site依賴。SEQ_RPT與target先reset；驗收僅isolated IPWEB_ASSISTANCE_SOP_20261001，不連production。

| 條件守則 | 判定與理由／證據 |
| --- | --- |
| materialized header matrix | skip：原始已單列13欄flat，沒有merged/presentation transform；normalization manifest cells parity |
| verification-only totals | apply：C=A+B男／女兩欄，只驗證606個來源總和，不寫入多餘資料列／欄 |
| same-pipeline derived summary | skip：只有一target，无companion summary |
| identifier/text parity | apply：既有UniversityCode補4碼、kind raw中文落varchar；full ordered parity |
| container config precedence | apply：bootstrap run-dir local override、Test environment；JSON前後DB/SEQ不变 |
| scientific numeric | skip：legacy int.Parse，scientific/decimal/overflow不可變成有效量，逐欄0；decimal為targetmoney型別 |
| multi-sheet single table | apply單一boundary原則：本批一sheet，仍只有一plan／transaction；不擅自batch多期 |
| Unicode NFKC | skip：kind exact/raw是legacy規則，本來源中文varchar已證明無失真；不增加rewrite |

過程修正：第一次填充時，contract/narrative/test packet先行，但CHANGELOG與逐條guard projection未在填充前同步；完整green也早於正式架構判定。closeout前將填充暫存、回到空stage red baseline，補齊治理文件，依contract→QA→red→實作→Roslyn→完整green順序重跑；不能把初次嘗試宣稱為逐步SOP完成。
