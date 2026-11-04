# 學術專長 Decisions + Responses API 正式處理與回測

## 正式處理（production）

正式流程可接收 `expertise-diff --mode commit` 的 operation ID，或直接指定一個以上匯入批次 ID；後者透過既有 `ULIST_IMPORT_ROW_MAP` 對應資料，只納入 `QC_TEACHER_EXPERTISE.ACTIVE='Y' AND CHECK_STATUS='N'` 的待檢核列。資料庫查詢只有 SELECT；不讀取 `QCT_EXPERTISE_ERROR`，也不載入歷史人工標籤或備註。API只收到去年／今年專長文字與固定分類準則，使用本機流水號作案例識別，不會收到姓名、教師識別碼、QC key、人工標籤或備註。

```sh
python3 Scripts/ExpertiseCheck/expertise_check.py prepare \
  --operation <expertise-diff-commit-operation-id>
python3 Scripts/ExpertiseCheck/expertise_check.py run
```

若資料庫未建 operation ledger，使用來源批次建立正式輸入：

```sh
python3 Scripts/ExpertiseCheck/expertise_check.py prepare \
  --batch <ULIST_IMPORT_ROW_MAP.BATCH_ID> [--batch <another-batch-id>] \
  --year <year> --expected-count <pending-qc-count> --output <private-output-directory>
python3 Scripts/ExpertiseCheck/expertise_check.py run --decisions-only --output <private-output-directory>
```

`prepare` 預設輸出到 `Scripts/ExpertiseCheck/expertise-output/production/`；目錄非空時會拒絕覆寫，需用 `--output` 指定新的目錄。確認 `OPENAI_API_KEY` 已設定後，`run` 預設呼叫 Decisions 與 Responses API並產生費用；Responses 備註預設以 8 路並行處理，可用 `--responses-workers` 調整為 1 至 32。完成備註逐筆寫入 `results.jsonl`，中斷後沿用同一輸出目錄可接續；失敗後加 `--retry-errors` 只重試失敗列。只跑分類可加 `--decisions-only`。

正式 Excel 位於 `<output>/openai/results.xlsx`，以「中立資料／AI處理／人工處理」分區。人工分類與人工備註欄留空供本批次覆核；AI要求人工確認、失敗、拒答或備註未完成／不支持分類的列會標黃。摘要只列處理數量與耗時，不產生準確率或混淆矩陣。

35字由Python依原始今年專長先行檢查；超過35中文字當量加入K，K不送進Decisions，其餘類別仍照常判斷。ASCII英文字母每字0.5，其餘每字1。

## 實驗回測（非正式日常流程）

歷史實驗命令改為 `backtest-prepare`、`backtest-run`、`backtest-summarize`。回測會讀歷史人工判例並將模型結果與標籤比較；正式流程不使用這些實驗資料與報表。

回測使用 `IP_Conn` 讀取 `IP_114_PRODUCTION`，以 106–113 年歷史人工判例建立 context，抽取 100 筆 114 年 FIRST 與 113 年 SECOND 專長不同、已有人工判定的資料。資料庫操作只有 SELECT。`run` 預設讀取環境變數 `OPENAI_API_KEY`，呼叫正式 Decisions 與 Responses API；缺少 key 時直接報錯，不會改用模擬。離線模擬須明確指定 `--mode mock`。

目前使用 **v4 精簡語意判準**，預設目錄為 `Scripts/ExpertiseCheck/expertise-output/backtest-114-113-v4/`。context與錯誤選項說明只包含判斷準則、分類界線、例外與短例；筆數、原始備註、案例索引及執行過程保留在本地分析檔，不送給模型。舊版本保留供比較。

## 執行流程

context、選項說明與100筆樣本已備妥。回測續跑執行 `backtest-run`，不必再次分析歷史或抽樣。

執行流程只保留三層：Python機械檢核 → Decisions分類 → Responses產生備註，再匯出Excel。第四層Decisions複核及其 `review` 指令已移除；既有實驗結果保留供查閱。需人工確認的REVIEW與黃色列標示繼續保留。

```mermaid
flowchart TD
    A[載入既有 context、選項說明與100筆樣本] --> B[讀取每筆113、114年學術專長]
    B --> L[Python：35字機械檢核]
    L --> C[Decisions：預測錯誤類別與分數並合併字數結果]
    C --> D[Responses：依兩年專長與預測類別生成備註]
    D --> E[檢查引用原文與人工確認標記]
    E --> F[匯出 Excel]
    F --> G[與歷史人工答案比較]
```

### Python前置35字檢核

取得每筆今年專長後，先用原始文字計算中文字當量：ASCII英文字母A–Z、a–z每字0.5，其餘字元（含空白、數字、標點與全形字母）每字1。不trim、不正規化、不先遮罩；恰好35不算超過。

不論是否超過35字，都繼續呼叫Decisions檢查其他問題。送入Decisions的context、選項與選項判準均移除K，由Python獨立負責字數。最後合併結果：超長＋模型A→K；超長＋模型D→D、K；超長＋REVIEW→REVIEW、K。模型失敗仍保留失敗狀態與K，不能當成全部檢核成功。

結果保留 `length_check`（字數、上限、是否超過、規則版本），合併時 `classification_source` 為 `decisions+local_length_check`，原始模型判定另存 `model_result`，`code_sources` 區分Python與Decisions。K沒有模型機率，其他模型分數與API用量保留；每筆另存 `.length-check.json`。Excel標示K的Python來源與字數，摘要列出 `local_length_classified`。兩個API均正常計費。

context與classification-guide的產生器及檢閱文件已移除K。讀取舊prepared.json時會在記憶體中投影並移除K段落，不修改來源；歷史結果仍保留。Responses共享context也不含K段落，但針對K生成備註時會收到該選項的規則與Python計算的實際字數，無須自行重新計數。

若有超長資料，`--remark-method auto` 自動選per-option，讓choice合併後的多個選項也能分別生成備註。此時指定single會在呼叫API前報錯，請使用auto或per-option。

加入本規則後，執行簽章已變更，舊實驗目錄不得直接續跑。請在新輸出目錄準備輸入再執行，保留舊結果供比較；本規則不改寫舊prepared.json或舊報表。

目前兩個API階段都可模擬。正式模式先完成分類，再生成備註；每筆各自保存進度。分類失敗或拒答者不呼叫Responses，備註標記未生成；Responses拒答、失敗或不支持分類時，保留原分類與機率並標記需人工確認。

## 使用 API key 正式執行

在 repository 根目錄執行。現有環境已具備套件，沿用已保存的樣本即可，不必重讀 production。若環境已設定 `OPENAI_API_KEY`，直接執行：

```sh
python3 Scripts/ExpertiseCheck/expertise_check.py backtest-run
```

此命令會使用預設 v4 資料，正式呼叫 API 並產生費用。若尚未設定 key，可在 zsh 中輸入：

```sh
# zsh：隱藏輸入，不把 key 放進命令歷史或檔案
read -rs 'OPENAI_API_KEY?OpenAI API key: '
printf '\n'
export OPENAI_API_KEY
python3 Scripts/ExpertiseCheck/expertise_check.py backtest-run --output Scripts/ExpertiseCheck/expertise-output/backtest-114-113-v4
unset OPENAI_API_KEY
```

結果：`Scripts/ExpertiseCheck/expertise-output/backtest-114-113-v4/openai/results.xlsx`。

Excel「回測結果」以兩層表頭分為「中立資料」「AI處理」「人工處理」。需複核的整列標黃，末欄列出原因：AI要求人工確認、分類或備註未完成／失敗／拒答、備註不支持分類，或AI與歷史人工類別不一致；模擬結果也標黃。歷史人工分類僅供比對，不視為絕對正確。「處理明細」保留key、API識別碼、原始狀態及耗時，「閱讀說明」說明欄位與標色規則。

遇到 401、403、400、404 或餘額不足會停止後續呼叫，保存已完成結果並匯出部分報告。修正 key、權限或額度後，執行：

```sh
python3 Scripts/ExpertiseCheck/expertise_check.py backtest-run --retry-errors --output Scripts/ExpertiseCheck/expertise-output/backtest-114-113-v4
```

預設choice＋single每個案例一次 `/v1/decisions`、分類成功後再一次 `/v1/responses`，100筆完整執行通常共200次呼叫；暫時性失敗各最多重試兩次。兩階段都有獨立 request、response 與結果記錄。已完成列不重送，備註失敗可單獨接續，不重做分類。若遠端已處理但本地尚未收到或落盤就中斷，重試仍可能重複計費；本工具不保證遠端 exactly-once。

兩階段預設模型均為 `gpt-6-luna`。`--decisions-only` 可只做分類；日後移除此參數即補跑備註。`--remark-model` 可在首次生成備註前指定其他相容Responses、Structured Outputs及 `reasoning.effort=none` 的模型；已有備註後變更模型或提示詞，需使用新的實驗目錄以保留可比性。

## 明確選用離線模擬

```sh
python3 Scripts/ExpertiseCheck/expertise_check.py backtest-run --mode mock --output Scripts/ExpertiseCheck/expertise-output/backtest-114-113-v4
```

結果：`Scripts/ExpertiseCheck/expertise-output/backtest-114-113-v4/mock/results.xlsx`。不用 key、完全不呼叫外部 API。模擬器使用少量固定文字規則產生合法的 Decisions 回應，機率是假值，執行者為 `MOCK/rules-v1`。模擬器不解讀 context，因此不能用各版 mock 結果比較 context 的優劣。報表不將模擬結果計算成模型準確率。

備註模擬器引用各案前後文本，執行者為 `MOCK/remarks-v1`，一律標記需人工確認；它只驗證資料流，不宣稱語意判斷有效。

每筆處理後會輸出耗時（秒）；結束時輸出本次總耗時、Decisions階段、Responses階段、Excel輸出耗時，以及本次處理／沿用筆數，並存入 `summary.json` 的 `timing`。總耗時從讀取實驗資料計到Excel寫入完成，不含最後摘要寫檔與終端列印。Excel「回測結果」保留每筆兩階段耗時，「執行耗時」工作表列出本次各階段與處理耗時（不含Excel輸出）。計時包含重試等待；續跑只計本次實際經過時間，不把沿用結果的歷史耗時算入。模擬耗時不能用來估算正式API延遲。

## 模型使用的文字

目前 v4 的檢閱文件已移至 [context.md](../../../core/knowledge/ExpertiseCheck/context.md) 與 [classification-guide.md](../../../core/knowledge/ExpertiseCheck/classification-guide.md)。`run` 實際讀取 `prepared.json` 的 `context`、`options` 與 `standards`；修改檢閱文件不會自動改變已凍結的API輸入。分類規則由兩個API共用：Decisions用於選項說明，Responses用於所選類別說明，完整context則兩者都會收到。日後prepare／summarize在各實驗輸出目錄產生Markdown副本，不覆寫此處的檢閱文件。

`context.md` 是精簡的學術專長判斷準則，含分類說明、必要例外、少量語意範例與備註撰寫原則。`classification-guide.md` 對每個錯誤選項用一段話說明歸類條件及相近類別界線。Decisions choice descriptions與Responses的所選類別說明使用同一份規則。

兩份文字均不含資料筆數、年度分布、統計頻率、來源索引、選例過程或API執行說明。35字上限與英文字母0.5的換算改由Python處理，不放進共享context。統計與原始案例放在`corpus-analysis.json`、`summary.txt`、`error-casebook.jsonl`與`conflicts.json`供稽核。

Responses依這些判準產生每案200字以內的備註、支持原分類與否、需人工確認與否，以及引用原文。程式檢查結構、長度及引用是否存在於指定欄位；這不等於已驗證模型的語意論證正確。

## v2 全量摘要

沿用凍結的100筆樣本與相同隔離條件，對170,497筆歷史紀錄做全量分析（166,691筆無誤、3,806筆有誤）：

- 每筆納入年度、文字模式、備註主題及完全相同前後文本的異判統計。
- 備註主題規則允許重疊，未歸類文字與每個獨特備註的頻率全部保留；不宣稱逐筆由LLM審核或已覆蓋全部語意。
- 代表例依年度、可見模式與備註主題的覆蓋選取，不再每類固定4筆。覆蓋率僅指這些明示面向，不是準確率。
- 完全相同輸入卻有不同人工類別的327組、2,386筆紀錄獨立保存；不放入一般代表例，不用多數決當標準。
- 修正E的「斷字」定義為包含末端截斷，並明示B/E/K、B/F1/F2、H/J、F3/A等分類邊界。K的歷史文本大多未實際超長，標記為證據限制。
- 僅45,590筆有歷史專長，其餘不能支持跨年度變化規則。

新版檔案：`summary.txt` 是閱讀摘要；`context.md` 是API完整上下文；`corpus-analysis.json` 保存所有分類、備註頻率與覆蓋證據；`error-casebook.jsonl` 保留全部3,806筆錯誤案例；`conflicts.json` 保留全部異判組。

離線重建新版（需新的輸出目錄）：

```sh
python3 Scripts/ExpertiseCheck/expertise_check.py backtest-summarize \
  --snapshot Scripts/ExpertiseCheck/expertise-output/source.json \
  --prepared Scripts/ExpertiseCheck/expertise-output/backtest-114-113/prepared.json \
  --output Scripts/ExpertiseCheck/expertise-output/another-v4
```

此命令目前產生v4，檢查來源雜湊、保留完全相同的100筆樣本；全量統計獨立保存，模型文字由已整理的語意判準產生。

## 重建資料

新環境可先安裝獨立環境：

```sh
python3 -m venv Scripts/ExpertiseCheck/.venv
. Scripts/ExpertiseCheck/.venv/bin/activate
python3 -m pip install -r Scripts/ExpertiseCheck/expertise/requirements.txt
```

直接從 production 擷取，或使用本次已保存的快照。重建請使用新目錄，避免覆蓋既有實驗：

```sh
python3 Scripts/ExpertiseCheck/expertise_check.py backtest-prepare --year 114 --baseline 113 --count 100 \
  --output Scripts/ExpertiseCheck/expertise-output/another-run

# 離線重建（相同快照、參數與 seed 會選出相同樣本）
python3 Scripts/ExpertiseCheck/expertise_check.py backtest-prepare \
  --snapshot Scripts/ExpertiseCheck/expertise-output/source.json \
  --output Scripts/ExpertiseCheck/expertise-output/offline-replay

python3 Scripts/ExpertiseCheck/expertise_check.py backtest-run --mode mock \
  --output Scripts/ExpertiseCheck/expertise-output/offline-replay
```

可用 `EXPERTISE_SQL_CONNECTION` 環境變數覆蓋 SQL Server ADO.NET 連線字串。程式仍檢查資料庫必須是 `IP_114_PRODUCTION`；不輸出連線字串。SQL Server 字串一律在伺服器轉為 NVARCHAR，避免舊 VARCHAR 的 Big5 編碼在 FreeTDS 出現亂碼。錯誤類別 `Ｉ` 是資料庫原有的**全形字母**，不改成 ASCII `I`。

## 來源及回測邊界

- `QC_TEACHER_EXPERTISE` 是比較紀錄，`SYS_B_TEACHER` 提供今年專長；`HIS_EXPERTISE` 是舊系統保存的歷史專長。
- `QCT_EXPERTISE_ERROR.TEACHER_KEY` 在一般編輯紀錄連到教師 key，快捷「正確」紀錄可能連到 QC key。兩者均讀取，同一標籤依序號去重。
- `SSYS_COMBOBOX_LIST` 的 `SKILL_ERROR_CODE` 提供 13 個原因選項；`CHECK_COLUMN` 判斷是不是專長欄位。`A` 為填報無誤，`REVIEW` 是本實驗保留值，不是新增資料庫選項。
- 依舊程式的跨年度邏輯，以同校、同姓名找 113 年 SECOND 教師，有穩定來源教師編號時優先縮小集合；必須唯一且其專長與 `HIS_EXPERTISE` 完全相同，才納入回測。未建立113年配對、新聘或歷史專長空白者均排除。
- 本年只取 FIRST、已人工檢核且前後專長不同的列。姓名、網址、多重或矛盾類別、缺少教師資料、教師資料在人工判定之後異動的列不納入這版100筆回測。原始資料仍保留於快照。
- 每個教師 key 至多一筆；目標 50 筆無誤、50 筆有誤。有誤案例按原因輪流抽取，不足時從其他合格案例補足。預設 seed 為 `114113`。
- context 只取目標年度之前的人工判例；排除測試教師，以及今年專長正規化後完全相同的文本，降低重複案例洩漏。它不是所有近似語意的全面去重。
- 歷史分析涵蓋資料庫中的各年度有效紀錄，並非重播每一筆 LOG 版本；inactive 紀錄統計會保留，未當作最終人工答案。`historical_errors.json` 保留各年度可關聯的問題案例；未能關聯的原始標籤仍在 `source.json`。
- 字數規則沿用 `ExpertiseText.ReportingLength`：ASCII 英文字母每字 0.5，其餘每字 1。這是實驗判斷線索，不能把所有歷史標籤視為完全符合此規則。

## 判例與分析產物

初版分析產物位於 `Scripts/ExpertiseCheck/expertise-output/backtest-114-113/`，回測預設執行目錄為 `Scripts/ExpertiseCheck/expertise-output/backtest-114-113-v4/`：

| 檔案 | 用途 |
| --- | --- |
| `prepared.json` | 凍結的實驗輸入、人工答案、context、抽樣參數及來源雜湊 |
| `context.md` | 提供 API 的精簡判斷準則、分類界線與語意範例 |
| `options.json` | 資料庫錯誤原因代碼與名稱 |
| `samples.json` | 100 筆樣本與人工答案（只留在本地） |
| `analysis.json` | 各年度筆數、歷史錯誤分布、判例選取、候選分布與排除原因 |
| `historical_errors.json` | 有問題的歷史個案，包含未進入 context 的案例 |
| `mock/`、`openai/` | 兩種模式的獨立呼叫紀錄、checkpoint、Excel、摘要 |
| `mock/remarks/`、`openai/remarks/` | Responses請求、回應與獨立備註checkpoint；每筆記錄輸入雜湊 |

`source.json` 位於第一次擷取的輸出目錄；本次先前擷取的原始快照位於 `Scripts/ExpertiseCheck/expertise-output/source.json`。

context 的標準為實驗初稿；特徵共現不等於已證實的必然規則。歷史人工標籤也可能互相矛盾。表面格式改變、專長縮短、研究方向新增均不能單獨判錯。`analysis.json` 可追到來源 `history_<QC RPT_SEQ>`，供後續人工修訂標準。

## API 契約與機率

判定方法使用 `methods.py` 的 `DecisionMethod` 介面；備註方法使用 `remark_methods.py` 的 `RemarkMethod` 介面。兩者分開登錄，主流程只負責保存、續跑、重試、計時與匯出。

| 參數 | 方法 | 行為 |
| --- | --- | --- |
| `--method choice` | 預設單選 | 原本的主要類別判定，命令相容；加入前置規則前的checkpoint需另開實驗 |
| `--method predicate` | 多標籤 | 每筆一次Decisions請求，內含各選項的獨立predicate問題 |
| `--remark-method auto` | 預設備註策略 | 無超長的choice使用single；predicate或有超長資料使用per-option |
| `--remark-method single` | 單選備註 | 每案一次Responses；不接受predicate或超長合併結果 |
| `--remark-method per-option` | 逐選項備註 | 每個命中選項各一次Responses，可搭配兩種判定方法 |

例如正式執行多標籤及逐選項備註（會產生費用）：

```sh
python3 Scripts/ExpertiseCheck/expertise_check.py backtest-run --method predicate --remark-method per-option
```

離線驗證加上 `--mode mock`。單選仍可使用原本的 `run` 指令；同一規則版本的已完成結果不重送。若要把新的判準送給API，仍須建立包含新context的prepared.json，不會自動讀取檢閱文件。

predicate預設命中門檻0.8，可用 `--predicate-threshold 0.8` 指定（須大於0.5且不超過1）。達門檻的錯誤類別全部保留；介於 `1−門檻` 與門檻之間的錯誤類別或REVIEW機率會轉人工複核。只有A達門檻、其他模型類別均不高於 `1−門檻`，且無拒答時，模型才輸出A；若Python確認超長，最終仍改為K。無誤與錯誤判定矛盾、部分拒答或未能確定無誤時，保留已命中的錯誤類別並附加REVIEW。這是尚未校準的初始門檻，不能宣稱已降低偽陰性。

多標籤結果用 `codes` 保存完整集合，`probabilities` 保存各類別獨立條件機率；不加總為1，也不捏造單一總機率或confidence。各類別拒答另存 `refused_codes`。Excel保留分組檢閱版，新增「逐選項備註」工作表，逐項顯示機率、備註、支持與否、引用原文、處理狀態及複核原因。人工比對與混淆表比較完整類別集合，不取第一個類別。

per-option的每個工作傳送該選項、兩年專長與判準；K另附Python字數結果，不傳人工答案或機率；每個選項沿用原文引用檢查。拒答或不支持分類會標黃，不改寫Decisions分類。每個選項獨立保存request、response、usage及checkpoint，`--retry-errors` 只補失敗選項；未處理的選項會續跑。拒答保留待人工確認，不自動重送。計時中的Responses處理筆數在此模式表示選項呼叫數；摘要另列 `remark_options_*` 與案例層級 `remarks_*`。

輸出路徑：

- 預設choice＋single：保留 `<output>/<mode>/results.xlsx` 與 `remarks/results.json`。
- predicate分類：`<output>/<mode>/predicate/results.json`。
- per-option備註：分類目錄下的 `remarks/per-option/`；檔名含案例與選項。
- per-option報表與摘要：分類目錄下的 `reports/per-option/results.xlsx`、`summary.json`。

切換備註策略可沿用相同分類結果，各備註策略與報表分開保存。方法版本、predicate門檻與備註請求均受續跑識別檢查；修改後須使用新實驗輸出目錄，避免混用。

擴充判定方法時實作請求、呼叫、模擬與解析並登錄 `METHODS`，輸出單選 `code` 或多選 `codes`。擴充備註方法時實作 `jobs`、呼叫、解析與 `aggregate` 並登錄 `REMARK_METHODS`；每個job須有穩定唯一的 `job_id`、`code`、`payload`，彙整結果使用共用 `status/note/category_supported/needs_review/evidence`。行為改變須遞增版本。主流程不依賴個別API的請求與回應格式。

使用 OpenAI **Decisions API**，`POST https://api.openai.com/v1/decisions`，預設模型 `gpt-6-luna`。預設單選每筆用一個 `choice` 問題，將判例放在固定共享 `input`，待判專長放在該問題中。這樣可重用相同 context。

`probabilities` 中被選類別的數值對應 Excel「機率」；API 的 `confidence` 另存一欄，兩者不混用。兩者都不能直接解讀成已驗證的正確率。

Decisions負責類別與分數。Responses使用 `POST https://api.openai.com/v1/responses`，透過 `text.format` 的JSON Schema輸出個案備註，設定 `store=false`。Responses只收到兩年專長、預測類別及語意判準；不收到分類機率、人工答案或人工備註。兩階段共用 `OPENAI_API_KEY`。

Excel「備註」顯示Responses個案文字；另增「備註處理狀態」「備註執行者」「備註支持原分類」「需人工確認」「備註引用原文」「Responses id」及時間欄。分類判準另存欄位，不冒充個案解釋。Responses若無法支持原分類，應明示待確認處；程式不因其備註改寫Decisions結果。

正式執行者為 `OpenAI/gpt-6-luna`，另保留模式、處理狀態、時間、response id。未知類別、答案ID錯誤、不完整機率、拒答及 HTTP 錯誤均不會被當成「無誤」。正式報告提供分類覆蓋率、已分類的一致率、全體樣本正確占比及混淆矩陣；因分層抽樣，不能直接代表真實母體準確率。

API 輸入僅含判例與兩年專長，不傳送教師/學校獨立欄位、key、原人工執行者及測試答案；文本中與已知姓名、來源教師編號、校名相同的片段也會遮罩。這不是對自由文字的完整匿名化。原始資料與 Excel 保留本地，整個 `Scripts/ExpertiseCheck/expertise-output/` 已被 Git 忽略，寫入使用僅使用者可讀的檔案權限。

官方文件（2026-11-02 查閱）：[Decisions API](https://developers.openai.com/api/docs/guides/decisions)、[Responses結構化輸出](https://developers.openai.com/api/docs/guides/structured-outputs?api-mode=responses)、[gpt-6-luna](https://developers.openai.com/api/docs/models/gpt-6-luna)、[API credits 訂閱福利](https://developers.openai.com/api/docs/guides/chatgpt-api-credits)。符合條件的 Pro／Business 可申領 API credits，需自行綁定 organization；仍需該 organization 的 API key。是否已取得福利、餘額與模型權限，以帳戶實際設定為準。

## 驗證

```sh
python3 -m unittest discover -s Scripts/ExpertiseCheck/expertise -p 'test_*.py' -v
```

包含兩種舊資料 key 關聯、年度/標籤排除、抽樣重現、答案隔離、姓名遮罩、兩階段API格式及重試、備註拒答與截斷、引用不存在的原文、不支持分類的人工確認標記、預設正式模式的 key 傳遞、缺 key 不回退模擬、離線端到端、分階段續跑與Excel公式防護。自動化測試以測試替身代替正式網路呼叫。

2026-11-03 已使用簡單測試文字完成正式 API 冒煙測試：`gpt-6-luna` 模型查詢、Decisions choice 分類與現有回應解析器、Responses 結構化輸出均通過（HTTP 200）。此測試不包含完整100筆回測或實際學術專長備註驗收，也未取得帳戶剩餘金額。

Exit code：`0` 完成、`1` 設定或資料錯誤、`2` API失敗或仍有待處理列、`130` 人工中斷。
