# 教9 raw 匯入 Expected Graph

狀態：**Gate 2 LOCKED（主 agent 已核對 Python 5 案及 .NET 23 案有效 assertion RED）**；業務行為依[已鎖契約](contract-candidate.md)。後續 Observed Graph 須對照本圖，不改本圖掩蓋偏移。

```text
11410／12-18 第二次人事室教9單表（114學年度，100原列）
                  ↓
normalization.json 精確 sheet／15欄／比率來源尺度
                  ↓
共用 Python：通用 mapping 驅動欄轉換
                  ↓
平面 XLSX（比率百分點）＋轉換報告（原值/結果/異常）＋manifest
                  ↓
ReadSource          接受約定平面來源及追溯產物；不解析其他原始格式
Validate            原件／mapping／產物 SHA、sheet、欄序、年度與列號
ApplyBusinessRules  金額／百分點比率／分類逐原列驗證，無效列四職級拒絕
ShapeTarget         每有效原列展開正式字面 PROF/AP/Asst Prof/INSTRUCTOR 四筆
PrepareWrite        來源學校 master 唯一查詢；來源內正式自然鍵碰撞檢查
Commit              SQL 交易內查重，忽略既存且不更新，只配號補缺職級
ProjectResult       JSON totals 與 issues 按原列分組，含忽略／拒絕／回滾原因
                  ↓
dbo.MOE_TEACHER_AVG_SALARY raw
```

正式唯一鍵 `(YEAR,DATA_SOURCE,UNIVERSITY_KEY,OFFICIAL_POST,TEACHER_KIND,CONTRACT_RANK)`。Python 轉換與 CLI 業務驗證分離：前者僅依 mapping 轉比率尺度並記錄原值，無法轉換時保留原字面及原因；後者只驗百分點格式、原列資料及參照。只有 `Commit` 可以寫隔離資料庫；JSON 預覽與正式唯讀查詢均零寫入。SQL 故障後新增候選逐職級標 `rolled_back`，既存列不變，可重試。本圖不含正式庫寫入、view 與發布。
