# 教8 raw 匯入 Expected Graph

狀態：**Gate 2 LOCKED（主 agent 審查原 22＋追加 4 案真實 RED 後鎖定）**；行為依[已鎖契約](contract-candidate.md)。RED 前來源快照另封存於 `evidence/red-source-snapshot.tar.gz`，不修改 Expected 來掩蓋實作偏移。

```text
11410 第三次技專 113 年教8單表（584列） ─┐
                                         ├─ 各自 normalization.json mapping → 共用 Python
11410 第三次高教 113 年教8單表（450列） ─┘              ↓
                              各自平面 XLSX + manifest + 轉換報告
                                              ↓
ReadSource          一次接收兩組平面 XLSX／manifest，驗來源與產物追溯
Validate            雙來源 SHA、sheet、精確八欄、113年及原列號；結構錯誤整批拒絕
ApplyBusinessRules  專兼任、證照、人數逐列驗證；無效列 rejected 並保留原值
ShapeTarget         每有效原列映射一筆 raw；零值保留，不補高教缺組合
PrepareWrite        期間及學校來源 master 唯一參照；來源內鍵碰撞整批拒絕
Commit              兩來源共用一個 SQL 交易；同鍵 ignored 且不更新，只新增缺列
ProjectResult       每原列 JSON 原值、原列號、ready/written/ignored/rejected/rolled_back、錯誤原因
                                              ↓
                        dbo.SIRD_EMPLOYMENT_COUNSELOR
```

唯一正式自然鍵 `(DATA_SOURCE,RPT_MST_KEY,UNIVERSITY_KEY,SERVICE_KIND,HAVE_LICENSE)`；`RPT_SEQ` 由 DB IDENTITY 配號，新增列的 `EMPLOYMENT_COUNSELOR_KEY` 使用 `SEQ_RPT`。唯 `Commit` 可寫庫；JSON 預覽零寫入。SQL 故障須完整 rollback 並回傳逐列 `rolled_back`、非零 exit；前置結構／參照故障則批次錯誤、零寫入。正式資料寫入、發布、其他年度與衍生 view 不在本圖範圍。
