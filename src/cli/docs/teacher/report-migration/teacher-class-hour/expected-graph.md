# 教4-1 逐人匯入 Expected Graph

狀態：核定行為的設計預期；此圖在既有實作之後才建立本輪鎖定紀錄，不補稱原先實作前已鎖定。範圍是 114 技專／高教第三次逐人明細；隔離資料驗收屬本輪，報表平均另案。來源版本、欄位和交易規則以[本表契約](contract-candidate.md)為準。

```text
核定原件 (.xlsx/.xls)
  -> JSON mapping -> 共用 Python 正規化
  -> normalized.xlsx + manifest + validation report
  -> ReadSource       驗證來源版本、mapping、產物及原列追溯
  -> Validate         精確固定表頭、欄數及列格式
  -> ApplyRules       學期/代碼/缺值/時數/ACTIVE=N
  -> ShapeTarget      SIRD_TEACHER_STATISTICS 全目標欄投影
  -> PrepareWrite     參照鍵、批次範圍及預覽計畫
  -> Commit           同年度/學期/來源既存即拒；單一交易全部寫入或回滾
  -> ProjectResult    來源、寫入筆數與錯誤狀態
```

| 邊界 | 預期約束 |
| --- | --- |
| Python → CLI | CLI 僅接受平面產物及配對 manifest，不解析原始 Excel 表頭；高教轉檔資訊包含工具版本與中間檔 SHA。 |
| ReadSource → Validate | 來源 SHA 必須為核定第三次原件；config ID、工作表、精確表頭、原始列號和 normalized SHA 均核對。 |
| Validate → ApplyRules | 每來源列有獨立原列號；不得以同值去重，不依報表 view 條件排除零時數或兼任列。 |
| ApplyRules → ShapeTarget | 所有目標列 `ACTIVE=N`；缺值使用核定的 legacy 預設與 114 別名。 |
| PrepareWrite → Commit | 查詢參照鍵與批次存在性；預覽不寫庫，寫入在一個交易內拒絕重複批次或完整回滾。TEACHER_KEY 由同交易 SEQ_RPT 配號；BulkCopy 只映射非 identity 的 44 欄，RPT_SEQ 由正式表 IDENTITY(1,1) 產生。 |
| Commit → ProjectResult | 結果只報告已提交的寫入筆數；失敗不得回傳成功。 |

正式 schema 的 identity、欄型別及索引狀態已有[唯讀 metadata 查證](formal-schema-readonly-check.json)；本輪須另查正式參照快照並在隔離庫驗收實際寫入；此圖只定義程式邊界。
