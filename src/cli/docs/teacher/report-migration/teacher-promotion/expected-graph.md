# 教7 raw 匯入 Expected Graph

狀態：**Gate 2 候選，待主 agent 審查鎖定**。行為與來源以 [Gate 1 契約](contract-candidate.md)為準；本圖不表示已實作或已驗收。

```text
11410 第三次技專 113 年教7單表（167列）  ──┐
                                          ├─ 各自 normalization.json mapping
11410 第三次高教 113 年教7單表（145列）  ──┘   ↓ 共用 Python
                                 各自平面 XLSX + manifest + 轉換報告
                                           ↓
ReadSource       同次收兩組平面 XLSX／manifest；各自核對原件、mapping、產物雜湊與原列號
Validate         兩來源皆通過精確 9 欄、合計 312 列、113 年；碰撞整批拒絕
ApplyBusinessRules  整數及授權驗證；空白方式拒絕；非空未知方式 Unknown
ShapeTarget      每來源列 1 筆 A + 3 筆 B，保留零值與原升等方式文字
PrepareWrite     來源學校 master 唯一參照，組 JSON 預覽與待寫計畫
Commit           兩來源合併後單一交易按自然鍵忽略既存，僅缺少細目配 SEQ_RPT key
                 並寫 raw；RPT_SEQ 由 DB IDENTITY 配號
ProjectResult    回傳來源／展開／新增／忽略及 COUNT 不同忽略筆數
                                           ↓
                  dbo.SIRD_REGULAR_TEACHER_PROMOTION_STATISTICS
```

Python 不 trim 高教 14 格尾端空白；CLI 在升等方式代碼查詢時 trim，預覽與證據同時呈現原字與映射代碼。自然鍵為 `(YEAR, DATA_SOURCE, UNIVERSITY_KEY, MOE_AUTHORIZE, PROMOTION_TYPE, PROMOTION_STATUS, RANK)`；來源內碰撞拒絕與正式庫既存忽略分開。唯 `Commit` 可寫庫，JSON 預覽零寫入；第二來源無效時第一來源零寫入，交易失敗回滾兩來源本批所有新增。衍生 view、其他年度、正式庫寫入與發布不在本圖範圍。
