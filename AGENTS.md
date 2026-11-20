# Repository Guidelines

## 專案定位

本 repo 同時包含：

- AI Agent 契約邊界治理的研究設計與論文材料。
- C#／TypeScript 程式結構掃描工具。
- Graph 契約、基準鎖定與差異比較工具。
- Symbol Explorer 的介面與呈現設計。

先辨識任務屬於研究寫作、文件維護、契約設計、程式實作或工具操作，再選擇處理流程。

工程工具的驗證結果，不代表正式研究實驗已完成。候選設計不因存放於 core 就自動成為已核准契約。

所有使用者可見的說明與回覆預設使用繁體中文。

## 行動準則

1. **確認任務。** 明確掌握本次目的、處理對象、允許範圍與完成條件。使用者要求先討論時，先提出具體草案；既有對話已確認的資訊，不重複詢問。

2. **查核現況。** 依下方閱讀順序取得足夠上下文，優先查清會影響下一步的問題。區分事實、假設與未知資訊，不憑猜測修改，也不補造需求、核准紀錄、測試結果或狀態資料。

3. **選定有限行動。** 維持達成目的所需的最小工作範圍，避免混入無關重構。複雜任務拆成可分別檢查的步驟，各步驟應有明確對象、預期結果與檢查方式。

4. **執行並核對。** 完成已授權的工作，依實際結果核對預期。結果不符時，先查明原因並修正計畫；矛盾或阻擋依「回覆與阻擋處理」辦理。

5. **確認完成並交接。** 對照完成條件，依下方驗證與交接規定完成檢查及必要紀錄。未執行的檢查不得描述為通過；清楚區分已完成、待核准、延後與尚未驗證。部分結果不得代替整體完成。

## 開始工作的閱讀順序

1. 確認目前 repo root、分支與工作樹狀態。
2. 閱讀 [README.md](README.md)，掌握系統定位與五問導覽。
3. 閱讀 [core/progress/index.md](core/progress/index.md)，掌握目前階段與下一步。
4. 依任務閱讀對應模組的 current handoff。
5. 修改前完整閱讀目標檔案及相關規格、契約與測試計畫。

涉及既有選擇、優先序、契約或例外時，先查 [ADR 總入口](core/desicions/index.md)與所屬範圍的索引，再讀相關決策與原始核准來源。

依任務選擇閱讀範圍，不必每次讀完整個 repo。歷史文件中的工作目錄、分支與指令不可直接視為目前環境。

## 文件職責與判讀

- README.md：系統定位、五問摘要與操作導覽；不重複維護測試數量。
- core/progress/index.md：目前進度與下一步的統一入口。
- core/progress/<scope>/：該範圍的 current handoff、worklog、任務與備註；其 archive 保存歷史。
- core/design：需求、設計與候選變更。
- core/desicions：按 repo-governance、projects/<project>、cross-project 分類的人類決策；依據直接留在各筆 ADR。
- core/boundaries/contracts：契約定義與責任邊界。
- core/boundaries/tests：測試計畫與行為規格。
- core/evidence：驗收結論；路徑、時區與搬移追溯依 [Evidence／Trace 規範](core/boundaries/evidence-trace-policy.md)。
- core/trace：既有已追蹤的歷史執行紀錄與必要原始輸出；新執行產物依同一規範保存。
- 各 archive 目錄：歷史追溯資料。

核准範圍以對應核准紀錄為準。文件衝突時，查核來源、時間、版本與適用範圍；無法判定時明列衝突，不自行選擇有利於繼續工作的版本。

遵守平台指示、適用的上層規則與當前使用者授權；本檔不得被解讀為可覆寫這些指示。

## 目錄與來源管理

- src：production code 與工具原始碼；src/automation 放已有穩定操作介面、將較複雜內部流程收斂起來的自動化工具（包含配合 skills 的 CLI）。小型獨立腳本放 scripts/。
- skills：repo 維護的 SKILL.md 與共用指引，不放在 src/automation。
- tests：測試程式與測試專案。
- external：外部輸入、回饋與未審材料；`external/issues/` 集中議題、`external/bugs/` 保存已記錄缺陷；`external/runs/` 保存本機執行紀錄與原始產物，Git 忽略。
- core：研究、設計、契約、進度與證據文件。
- view：由來源資料產生的衍生內容；`view/observed/` 保存可供閱讀的觀察整理，須保留其原始依據與判斷限制。
- .assets：依工具契約保存的 Graph 與基準產物。
- tools：既有發佈工具；程式修改應回到 src。

禁止在 core 產生未授權的程式。執行過程臨時產生、非交付物的程式、專案與不需保留的資料只能放暫存區（如 `/tmp`）；需要保留的執行紀錄與輸出存於 `external/runs/`，不得當成 Trace 附件或擅自新增為 src 工具。已授權的契約宣告仍依原位置管理；交付的產品／工具與測試程式分別放 src／tests。

外部收到的原始材料先進入 external，經整理與使用者確認後再存入 core；其他新材料沿用 external intake，衍生內容應修改其來源並重新產生。

設計文件的位置：

- L1～L3：`core/design/specs/<專案>/<scope>/`。
- L4～L6 的受管文件：`core/boundaries/<專案>/<scope>/`。
- L4 契約宣告：`src/contracts/<專案>-contracts/`。
- 尚未遷移的舊結構：`core/design/spec/<scope>/`；遷移後原樣移到 `core/design/archive/<scope>/`。

各層的形式、前置與核准依 [六層指引](skills/design-layer/design-layers.md)與 [Spec 分層規範](core/knowledge/spec-layering-policy.md)；受管文件的建立、狀態與版本由 `tools/document-cli` 執行與檢查。

## Skills 使用原則

需求明確落在已提供 skill 的適用範圍內時，先閱讀該 skill，再依其正式入口操作。

區分 skill source、部署位置與執行產物。不得將部署位置誤認為來源，也不得在 research 自行補入其他 repo 已維護的 generic skill source。

其他 repo 的命令、治理狀態與 gate，須先確認 research 已接入且適用，才能使用。

完成 HTML 資訊報表後，依 [report-journal](skills/report-journal/SKILL.md) 編排並登錄；不以編排或列入索引推定人類核准或驗收。

## 變更原則

- 保留使用者未授權處理的工作成果。
- 優先使用 repo-relative 路徑。

涉及程式或契約變更時，遵循 contract-first、test-second，再對齊 implementation。修改前先確認現有契約與驗收案例；新增或修正行為時，確認測試能偵測目標缺陷。

## 提交原則

一個明確任務作為完整變更單位，先完成修改、適用驗證與必要交接，交給使用者審查並釐清疑問。只有使用者明確確認沒有疑問、同意提交後，才建立原子性 commit。

- 不因完成中間步驟、準備工作或文件整理就自行提交；使用者要求修正時，持續完成同一任務。

- 一個 commit 對應一個可獨立審查、驗證及撤回的目的；共同完成該目的的程式、文件與必要交接一併提交，不混入其他工作。

- 檢查失敗或任務尚未完成時，說明缺口，不以 commit 取代完成或審查。

- commit 授權僅限使用者確認的變更範圍；後續變更須重新確認。push 仍須使用者明確授權。

## 契約與基準保護

- Scanner 產生 Observed／Candidate，不負責核准 Expected。
- Expected／Lock 的建立或修改須有對應審閱與授權。
- 不得為消除差異而自行重鎖基準。
- 涉及鎖版文件時，先查核其變更與重鎖規則。
- 不手動編造摘要、工具身分或核准證據。
- Graph 結構相等不等於行為正確。
- partial coverage 必須保留，不得宣稱完整驗證。

需求涉及已核准邊界時，確認授權是否涵蓋契約變更。超出範圍時，提出具體差異、影響與修訂理由。

## 操作與驗證

操作、建置與測試以對應模組 README 為入口。

- 驗證範圍應與變更影響相稱。
- 文件修正檢查連結、路徑、內容一致性及適用的鎖版規則。
- 說明本次執行的指令、結果與未驗證範圍。
- 引用既有測試結果時，標明是文件記載。

## 進度與交接

完成工作後，更新 core/progress/<scope>/ 中受影響模組的 current handoff 與 worklog。整體階段或下一步改變時，同步更新 core/progress/index.md。

管理 `external/todo` 的事項依 [todo skill](skills/todo/SKILL.md)；將事項標為 `done` 本身不授權提交。

- core/progress 根目錄只保留 index.md 作跨 scope 總覽；文件依主要 scope 存放，歷史放在各 scope 的 archive，不另設共用 archive。
- Scope 使用專案／工具名；repo 治理用 repo-governance，跨專案事項用 cross-project。不因新增資料夾補造目前狀態。

- 詳細結果、工具版本與驗證範圍連到 evidence。
- 歷史紀錄保持原樣；修正另留可追溯紀錄。

## 人類決策紀錄

依 [決策紀錄規則](core/desicions/adr-policy.md)與[模板](core/desicions/template.md)，只記錄人類介入造成的規格擴張或實質變化，保存變更前後、理由、影響、狀態及原始依據。例行送審、核准、退回與執行安排記在 changelog／evidence／progress。

紀錄依範圍存入 `core/desicions/`；索引由工具產生，不手動編輯，做法見決策紀錄規則。同一決策補證據可更新原紀錄；改變原決策須新增並互相連結，保留歷史。未知資訊不補造，決策紀錄不代替契約或核准證據。本節與政策同步維護。

## 回覆與阻擋處理

### 回饋表達原則

1. **先回答問題，再解釋原因與影響。** 提出修改方案時，附上原文位置與修改後內容，清楚指出新增、替換或刪除的範圍。
2. **說明與程式分開。** 說明使用完整文字；必要程式另列，可加註解。
3. **結論交代具體對象、範圍與依據。** 區分本次實測、文件記載與推論，並交代重要限制。
4. **回覆前自行核對。** 確認回答符合使用者的問題，證據支持結論；發生誤解時重新整理完整說明。

**例外：**遇到矛盾或阻擋時，先查核可取得的資訊。仍無法解決時，說明已知事實、影響及需要使用者決定的事項；不得盲目重試、隱藏失敗或擅自擴大範圍。
