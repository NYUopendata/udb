# 校1-2 驗收條件（已核准）

## 規則與行為測試

| ID | 條件與預期 |
|---|---|
| ReadSourceManifest | 原件、byte-copy 與 manifest 三者 SHA 對應；被竄改則拒絕；不得覆寫來源。 |
| PhysicalPresence | 缺席 fee cell 不輸出；實體空白 cell 輸出空字串；完全空白列停止；依舊 blank-column break。 |
| Classifications | 19 個表頭逐一映射 DB1..DB8、D21..D31，輸出依實體欄順序。 |
| YearInt32 | signed Int32 成功，格式與 overflow 拒絕，不增加年度範圍規則。 |
| FeeText | 0、空字串、NULL 字面值、range 均保留為文字；NBSP 轉空白；相容字不轉換。 |
| SourcePathOrder | full original path 上高教/技專/統計處/教育部獨立匹配，MOE 最後覆蓋。 |
| Lookup | 使用 shared v3 source-master；missing 為空 key，exception/duplicate fail，非 CURRENT/缺 state 仍保留來源 key。 |
| ShapeAndAudit | 不去重，保持 source row/cell 次序；13 欄、nullable FEE、YEAR int、audit defaults。 |
| NoWritePreview | JSON/preview 零 DB mutation；SQL 不接受 preview；JSON 輸出不得覆寫既存檔案。 |
| Transaction | actual emitted count 配置 SEQ_RPT，bulk 真失敗回滾 rows/SEQ；identity gaps 可存在。 |
| SchemaGuard | 13 欄/順序/type/length/nullability/CP950/identity 核對，不符零寫入。 |

## RED 與架構

可編譯 boundary stub 後凍結精確 test IDs，保存 stub/test SHA、build exit 0、discovery、完整 stdout/stderr、TRX。逐 case 確認是 assertion failure，不是依賴或啟動失敗。Reviewer 明確核可才 fill。Expected Graph 本候選從契約推導，不由 Observed 反產；fill 後 fresh Roslyn 比對。

## SQL 真來源

只建立校1-2 專屬 loopback 容器及資料庫；連線最高優先 env 明確覆寫。兩來源各 JSON 比對、保留既存 rows 連續兩輪、不 reset；每來源另外 real bulk fail / rows+SEQ snapshot / retry。Oracle 直接讀原始 XLSX physical cells，不引用 runtime parser。逐欄核對全部 13 欄（identity 依配置另驗），fee 文本及可解析數字合計並驗。模擬 reference 和正式 snapshot 分開，正式 identity 未確認。

## 差異與限制

- Legacy allocator = 第一列分類數 × 100；新流程 actual emitted count，避免過配／不足並和 bulk 原子提交。
- Shared lookup 3.0 是本 worktree 既有核准基線，legacy lookup 差異不在本 slice 回退。
- 原件平面來源：高教 74 列、1184 fee；技專 73 列、285 fee（不是 header 14 × 73）。其他原始多列表頭檔不在本次來源 profile。
- 依 research 工作樹 SOP 加上使用者已檢視的 school SOP Behavior RED gate 執行；不合併其他 school commit。

## ReadSource materialization 與交付

ReadSource 是 Effect，materialize shared v3 lookup 與單次 clock；其他 stages 僅 Commit 是 Effect。Rules/Shape/Prepare 不查 DB、不讀時計。Prepare 建構 13 field PlanRow；persistence 再映射 Infrastructure.Persistence DataModel，不令 Contracts 依賴 CLI。批內相同時間是相對 legacy 每 row 取 clock 的明示差異；格式維持 yyyy/MM/dd HH:mm:ss。

專屬 normalize_moe_tuition_fee_standard.py 的 source/output/manifest 三參數提供可重現 byte-copy CLI；manifest schema、五欄、絕對路徑與新檔限定依契約。單元測試涵蓋既存輸出、symlink、hash/path/schema mismatch。雙 profile 都使用同一 CLI，非只靠臨時驗收 runner。Duplicate headers、formulas、merged 與未審核 display format 拒絕是新增 fail-closed 規則，明確測拒絕且零 persistence。

已審核數值格式：高教原件 A2:A75 的 74 個 YEAR 儲存格為 format3 (`#,##0`)，值均114；整數以 invariant N0 重現顯示，千分位逗點不移除，非整數拒絕而不捨入。兩個 format3 正例先取得失敗，另測fractional拒絕。
