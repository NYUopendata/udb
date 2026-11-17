# Goal 多輪執行與原子提交

本文件規定後續 agent 如何使用 [state.json](../state.json) 接續工作；不會自行啟動 goal、實作服務或部署。使用者已要求每輪更新狀態並執行 atomic coding commit；執行範圍仍受已核定需求、各項前置與實際授權約束。

## 唯一執行狀態與範圍

- `items.json` 保存工作定義、依賴與驗收條件；`state.json` 保存唯一的執行進度、驗收結果、阻擋、輪次與下一步。不得在兩份檔案各維護一套進度。
- 狀態檔所有路徑都相對 repository 根目錄；時間使用 UTC ISO 8601。讀取後先確認 branch、plan SHA-256、規格 SHA-256、23 項 ID 與依賴一致。
- `goal_binding` 只是接合資訊。真正 goal 是否啟動、暫停、完成或 blocked，以當次 goal 工具為準；建立 JSON 不是建立 goal，也不得把文件中某項 BLOCKED 直接當成整個 goal 的狀態。
- M01–M20 已確認，不重問；Q/X/K 未解部分只阻擋其依賴工作。先做可獨立完成的讀取、查證及修復，不猜測正式 DB、業務答案或接受結果。
- 每輪依下方「按實際依賴判定門檻」核對當次子成果。未核定業務僅阻擋依賴它的操作；缺正式輸出或部署證據不全面阻擋API設計與隔離實作。正式接合與驗收仍須取得相應真實證據。
- 每輪至多處理一個 WI 的可審查子成果；一個 WI 可以跨多輪。輪次完成不等於 WI 驗收完成。依優先順序選取實際前置成果已可用的子項；上一項仍待審查可以保留PARTIAL，不以假造結案換取開始下一項。

<a id="dependency-gates-2026-11-18"></a>

## 按實際依賴判定門檻（2026-11-18）

使用者對「把全部證據設為前期阻擋過嚴；部分證據應在對應功能驗收補齊，不全面阻擋不受影響的設計與實作」回覆「是」。此裁定取代原本「上一WI全部結案才能進下一WI」的全域開始限制；不取消WI成功條件、獨立複核或實際驗收。

`items.json.execution_policy` 是機讀政策。每輪在state的 `dependency_consumption` 列出當次消費的上游成果、證據、允許動作與尚受阻動作。上游可以PARTIAL；只有當次真正需要的成果已具備且可追溯才開始，不把未決業務解釋成預設規則。編號、23個WI及depends_on關係保留，不藉此刪除工作或重算完成數。

| 既有缺口 | 保留證據的驗收位置 | 可以先進行的工作 |
|---|---|---|
| READY-02 部署版本與使用情況 | WI-17來源對帳、WI-18正式等價結論、WI-21切換演練 | 依既有來源與已確認需求進行API設計、隔離實作及合成測試 |
| READY-03 實際核章／下載輸出 | WI-10輸出版面與內容、WI-11附件保存、WI-18相關API驗收 | 身分介接查證、核心規則與不依賴正式樣本的實作；不可宣稱樣本等價 |
| READY-04 獨立複核 | WI-01及各WI結案、WI-18／21放行 | 使用可追溯成果接續不受影響子項；不把使用成果當作審查通過 |

已確認M01–M20仍是實作依據；Q/X/K未知項只阻擋依賴的行為。任何隔離測試都不能取代IdentityServer正式接合、實際檔案或最終業務驗收。API先於UI，正式資料唯讀、禁止自動push與WI-22／23授權邊界不變。

## 每輪流程

1. **恢復**：讀 state、plan、對應規格、前輪證據及工作目錄。先核對前輪 commit，再判斷工作是否已做過；不因中斷重做已提交寫入或重新建立 goal。
2. **確認前置**：列出對應 WI 及本輪要交付的最小成果。核對依賴、業務裁定、環境、可回退範圍及測試命令；未完成的部分留 BLOCKED，不把缺資料記成產品 FAIL。
3. **開始記錄**：新增唯一 `round_id`、WI、起始 HEAD、開始時間、本輪目標及精確允許變更路徑；設 active_round。工作檔原子寫入（同目錄暫存後替換），保留前輪 history，單一 writer 操作。
4. **實作與驗證**：依切片 SOP 執行對照、契約審查、有效 RED、實作及驗收；準備項以查證及審查成果為主。執行必要 build/test、文件檢查與故障案例。證據記命令、環境、退出碼、預期／實際及限制，不把 NOT_RUN／環境失敗算 PASS。
5. **更新狀態**：記成果、證據、問題、已驗／未驗斷言、回退／恢復位置、下一個具體動作。成功條件齊全且審查通過才結案 WI；否則記 PARTIAL、BLOCKED 或 FAILED，維持未完成。
6. **準備原子提交**：同一提交納入本輪成果、必要測試／證據及更新的 state。若本輪僅補證據或記錄外部阻擋，也可作一次真實的紀錄提交；不得混入不可建置的實作。先審查所有變更，再逐路徑 stage，禁止 `git add .`。
7. **coding 提交**：使用 [coding skill](/home/cys/.codex/skills/coding/SKILL.md) 的 generate → validate → commit。標題採 `type: 中文主旨`，body 記本輪工作、成果、測試與限制，加入唯一 trailer `Verification-Round: <round_id>`。必要檢查未通過且無本次適用的例外時，保持 COMMIT_BLOCKED 並說明原因；不可繞過 hook 或假稱已提交。
8. **確認提交**：確認成功 SHA、提交檔案與本輪 allowlist、state checkpoint 一致，且無本輪遺留修改；再按實際依賴決定續做同一 WI、其他可執行 WI，或等受影響的外部條件。push 不屬於每輪預設動作，依明確授權執行。

只有沒有新成果、沒有新證據、也沒有狀態變化時，不製造空 commit。記錄已存在的同一阻擋即可，不反覆寫日期製造進度。若需向使用者澄清，先完成不依賴答案的必要工作；等待不是核准。

## Commit 與狀態如何互相核對

commit SHA 包含 state 檔內容，因此 state 無法在同一 commit 裡預先寫入該 commit 的最終 SHA。採用輪次 trailer 作穩定識別：

- 提交前 state 的 `commit_checkpoint.phase` 為 `PREPARED`，保存起始 HEAD、輪次 trailer、允許路徑及驗證結果；`resolved_commit` 為 null。這只表示準備提交，不表示成功。
- 提交成功後，以目前分支歷史中的唯一 `Verification-Round` trailer 找到實際 commit；核對其 parent、changed paths，以及該 commit 內 state 的相同 round_id。若有額外提交、分支移動或內容不同，停止自動前進並對帳。
- 不為回填本輪 SHA 再建第二個 commit，也不反覆 amend。下一輪開始時把前輪的真實 SHA 與核對結果寫入 `resolved_commit`，隨下一輪成果一起提交。
- 最後一輪可以維持磁碟快照上的 PREPARED／null；此時 Git 中相符的 commit 是提交成功的權威證據。宣告完成前必須實際查到它，不能只看 state 的工作成果已完成。
- 若進程在 commit 後、回報前中斷，恢復時先查 trailer。找到且驗證相符就接續，不能重複 commit；沒有找到則先檢查 index／working tree，再完成原輪提交。
- 若進程在 stage 前或提交失敗時中斷，state 及未提交成果只是 checkpoint。先修復阻擋並重新驗證，不把它算已結案。取得檢查例外時，將使用者同意的範圍及原文記入本輪再重新準備提交。

舊的 `0f18d894` 是這份規劃前的已提交基線；沒有輪次 trailer，不假造為新 round 的 commit。前次環境例外記錄僅作已發生事實，本次或未來能否適用，必須依實際授權範圍判定。

## 狀態語意

| 欄位 | 值與規則 |
|---|---|
| work_items.execution_status | NOT_STARTED、IN_PROGRESS、BLOCKED、FAILED、DONE；DONE 必須同時滿足下列 acceptance 與提交核對 |
| work_items.acceptance.status | NOT_RUN、PARTIAL、FAIL、REVIEWED、ACCEPTED、RELEASED、RETIRED；準備項以 REVIEWED、實作／驗收以 ACCEPTED、切換以 RELEASED、退役以 RETIRED 為成功 |
| round.work_outcome | IN_PROGRESS、PARTIAL、COMPLETED、BLOCKED、FAILED；僅表示本輪成果，不直接變更 WI 成功 |
| round.commit_checkpoint.phase | NOT_PREPARED、PREPARED、COMMIT_BLOCKED；是否實際已提交以 Git trailer 核對，不能以欄位自行宣告 |
| blockers | stable ID、範圍、來源 Q/X/K、可否自行查證、解除條件、負責角色、證據及重複觀察數；不要只寫「需要確認」 |
| next_action | 明確工作對象、預期產物及開始條件；不能只有「繼續」 |

驗收證據包含：契約版本、受測程式版本、真實依賴與替身、資料來源、命令、環境、退出碼、逐案判準與結果、故障／回復紀錄及獨立複核。前輪 PASS 只有在依賴及內容未變且範圍仍適用時才能沿用，需記錄沿用理由。

每輪前校驗 plan digest。若工作定義因新裁定而變更，先更新追溯、影響項及相應狀態，再更新 digest；不得自動覆蓋 digest 來掩蓋改版。刪除、合併或替代 WI 要保留原因和後繼 ID，避免重算分母掩蓋未完成項。

## 停止、恢復及完成

- 前置不足：停止受影響操作，保留證據並繼續可獨立進行的查證；不能用模擬 PASS 補上正式依賴或裁定。
- 越權、目標 DB 不明、資料損壞或提交結果不確定：停止相關寫入，先對帳／回復。批次已成功項依 M17 保留，不盲目回滾或重試。
- required check／commit 失敗：修正同一輪；未通過則不進下一輪、不標完成。使用者只批准提交例外不等於批准切片驗收或上線。
- 真正 goal 的 blocked／paused／complete 更新遵守當次工具規則；工作項目的 BLOCKED 不等於 goal 必須立即 blocked。相同外部阻擋反覆出現時記錄可稽核事實，不把多次內部查詢誤算成多個 goal turn。
- WI-22 正式切換及 WI-23 退役仍需規格中的業主放行；不得由「自行多輪實作」推導正式 DB 寫入、發布或刪除歷史授權。
- 只有目標範圍所有必須工作已驗收、無遺漏交付、末輪 commit 已核對，才宣告對應 goal 完成。若 goal 只涵蓋 API 或某個 WI，成功範圍需事先明確，不可宣稱整體 23 項完成。

## 後續啟動用語

可指定：「建立 goal，依 `external/as-is-candidates/verification/state.json` 接續資訊公開表冊檢核遷移，遵守 `work-items/goal-runbook.md`，每輪完成先更新 state 再 atomic coding commit。」

指定 goal 的完成範圍後，agent 應從 state 恢復既有進度，依實際依賴選取下一個可執行子成果；已有可用授權與已確認業務不重問，缺少的正式環境及裁定綁定其真正影響的操作與驗收。
