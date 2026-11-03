# 教9 raw 匯入 Observed Graph

狀態：Gate 3 實作觀察，待主 agent 審查。對照 [Expected Graph](expected-graph.md)；本圖的 SQL 分支為程式路徑，尚未宣稱隔離資料庫驗收或正式寫入。

```text
核定 12/18 工作表1（100 原列）
  └─ normalization.json → 共用 Python valueTransforms(scaleDecimal)
       ├─ 平面 XLSX：四比率欄百分點字串
       ├─ validation-report.json：逐格原值／結果／轉換異常
       └─ manifest.json：來源、mapping、輸出及報告 SHA／列欄對應
            ↓
teacher-private-inside-salary import 公開命令
  └─ TeacherPrivateInsideSalaryImporter.ReadSource
       ├─ 校驗核定來源 SHA、mapping SHA、產物／報告 SHA、15 欄／100 列／列號
       ├─ 原件和平面逐格比較；四比率格須逐一對上報告
       └─ 對原件和平面資料各重算 checksum
            ↓
  └─ ContractBoundary.ProcessRows → 四職級展開或整原列 rejected
            ↓
  └─ ResolveSchools → 來源主檔唯一 key；缺漏／歧義整原列 rejected
            ↓
  └─ ValidatePreparedNaturalKeys → 來源內碰撞整批拒絕
       ├─ json → preview，400 ready／零寫入
       └─ mssql → BatchBoundary.Run
            └─ SqlPersistence.Commit（同一交易）
                 ├─ TableGateway.ReadExisting：鎖定範圍查既存
                 ├─ PlanAgainstExisting：按職級 ignore／write；字串差異保留
                 ├─ SEQ_RPT 僅對缺列配號；BulkInsert；Commit
                 └─ 例外 → rollback，待寫職級標 rolled_back
            ↓
  └─ ProjectResultJson：totals＋issues 按原件列號分組
```

七個邏輯階段與 Expected Graph 對應；實作延用教8的 importer／boundary／persistence 分層，沒有另建 `TrackedPipelineDefinition`。現有全域 architecture suite 37/37 通過；此 suite 並未單獨驗證教9七階段註記。Python 6/6、教9 C# 23/23、公開 CLI 原件 JSON 預覽成功（100 原列、400 ready、零 issue）。SQL 寫入、既存忽略、部分補缺、真實回滾／重試及獨立 oracle 仍待 Gate 4 隔離環境核驗。
