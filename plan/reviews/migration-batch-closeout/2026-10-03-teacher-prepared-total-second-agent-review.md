# 教1-3 獨立提交前審查

Reviewer：root。結論：PASS_WITH_DISCLOSED_LIMITS；允許本表冊 scoped commit，提交前須同步下列進度欄位。

## Findings

無尚未修復的阻擋性程式問題。已關閉校碼 zfill／PadLeft 差異：P10 實際 assertion RED 後改用字面左補零。SQL 合成 fixture 的 CONTRACT_RANK 型別誤植亦已修正為 nvarchar(30)，未更動 runtime 或資料庫 schema；第一次失敗在 CREATE VIEW 前攔截。

文件一致性修正：inventory 教1-3 的 acceptance_status 尚為 NOT_RUN，與已核實隔離驗收不符；應更新為隔離 PASS、正式 NOT_RUN。提交後清單總結、scope 狀態及 handoff／worklog 須反映教1-2、教1-3 已完成，下一張教1-4 尚未完成。

## 獨立驗證

- 全文審查新增純 oracle、13 項測試、正式 contract／narrative、原 view DDL 與 legacy consumer；沒有新 writer、C# runtime、發布或歷史資料更新。
- 初始九案與 P10 的 compile／discovery／實際 assertion RED 已核；root 另用 test skill 重跑 13 案，全部通過，證據 `/tmp/teacher-prepared-root-green-20261003`。
- 核實完整 Python runner 240 passed／exit 0；fresh CLI build 成功，0 warnings／errors。證據分別在 `src/cli/.local/teacher-prepared-total-final-green/` 與 `src/cli/.local/teacher-prepared-total-full-green/build-log.json`。
- 核實既有架構證據 12 個 runtime source SHA 全相符、7 bindings；本次不冒稱新 Roslyn scan。
- root 在專屬 loopback DB 唯讀重跑來源推導及原 view 全列比較：280 列、25 欄、TOTAL 83298，全 multiset 相等且識別無重複；原兩份來源的 279684／2016 格比對亦重跑通過。
- 即時五表 snapshot 等於驗收 before／after：target 116199 列、SYS_SEQ 及三個參照表均未變。驗收 receipt SHA：`d19657167d58371f8a62056a74db77566ada95d3513a471fe89304eb47c6eb1f`。
- 六項原 SQL 關聯 characterization 已審；duplicate MTL／跨學期匹配依原 GROUP 聚合，不擅自去重。
- 核對 15 個已 stage 檔案均屬本表冊，cached diff check 通過；加入本 review 後為 scope 所列 16 檔，須再檢查。core.hooksPath 未設定，實際 pre-commit hook 不存在。

## 保留限制與交接

只完成選定來源的隔離驗收，正式 reference／identity／collation metadata 未驗。純 oracle 限定 17 欄與已知編制來源，不模擬 SQL lookup；真來源為單期 Current 唯一匹配，其他關聯以唯讀 CTE 驗證。三項 guard 測試為補充 characterization，未虛稱原始 RED。

僅允許此表冊本地 commit 與必要的提交後進度同步；不得 push。完成提交與 handoff／worklog 後，才依 SOP 開始教1-4。
