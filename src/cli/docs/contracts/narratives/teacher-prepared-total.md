# 教1-3 專任教師數－以校、編制內外統計

契約版本：1.0.0。正式行為依 `../teacher-prepared-total.contract.yaml`；逐張 gate 與驗收證據依 `../../teacher/report-migration/teacher-prepared-total/`。

本表是教師整合明細的衍生報表，沿用教1-2 的匯入 CLI，不新增 writer、入口或重複匯入。純驗收函式 `appointment_totals` 接受已讀取的 17 欄明細，僅處理專任列，以年度、字面左補零四碼校碼、編制內外分組，輸出 13 個職級分類桶及其總和。男女加總；技術人員與技術教師合併。OTHER 指定職級不受教師種類限制，未知職級與早期助教不入數值桶，但保留已有分組。

純函式沒有 IO、lookup 或資料庫操作，其 width / appointment guards 是鎖定來源 domain 的檢查，不是修改匯入器的 skip / fail 語意。校碼 `-1` 左補零為 `00-1`，不能用會移動符號的數字補零。

既有 view 另包含 11 個年度、學校、编制與 ACTIVE 識別欄，共 25 欄。SQL 關聯語意不由純 raw oracle 模擬：MTL 為 inner join；Current 用原 key，非 Current 用 group key，NULL state 因 SQL UNKNOWN 走 ELSE 原 key。Period 子查詢 DISTINCT 包含 semester，但最終 group 不含 semester，多匹配會累加，不能去重掩蓋。

隔離驗收沿用既有兩批 ACTIVE=N 明細；不發布 ACTIVE、不更新歷史、不重匯或 reset。全部 25 欄以 multiset 比較並拒絕重複識別，target、序號及三個參照表前後完整 hash 不變。統計處系所 68 欄、技職學校 14 欄各保留來源 profile，不因共源而合併掉來源身份。

正式資料庫未連線。隔離 schema 的 identity / collation / lookup 為顯式模擬假設；本張實際來源只覆蓋單期 Current 唯一匹配，其他關聯邊界以原 SQL、顯式型別與 collation 的唯讀 CTE characterization 驗證，不宣稱正式環境等價已確認。
