# 共用結構轉換與原件追溯契約修訂

本輪收斂學生、教師、研究、校務目前額外專表前處理，沿既有共用正規化工具；原始資料與正式資料庫不由本執行單位修改。表冊設定與原件獨立驗收由 root 負責。

- 原件多層表頭與資料起點由 sourceHeaders 明定，不假設第二列。columnMapping 沿一基來源欄序列選欄與排序；非 null 來源欄仍須唯一。
- columnMapping 允許 null，且每個 null 必須有唯一 missingColumns 項目，欄位僅 outputColumn 與非空 reason。僅輸出空字串，不支援補數值、補預設值；與既有 physicalProjection.constantColumns 的 profile-metadata 分開。
- valueTransforms 新增 mapText：outputColumns、mapping（字串到字串）、unmapped=preserve、reason。精確比對，不自動 trim、不推測別名，未列值保持；不得以本功能將數字／缺值補 0。既有 scaleDecimal 維持既有契約。
- 四類共享來源／產物／config／validation-report SHA 綁定；report 保留完整原列 sourceDataRows、原列號、sourceRowMapping、columnMappings、缺欄理由與逐格 valueTransformations。manifest.validationReportPath 與 validationReportSha256 綁定報告；不同表冊不得有專用 Python 分支。
- 現有 projection／physicalProjection／unpivot 模式的資料、ledger、隔離、雜湊、無覆寫規則保留；新 plain 選欄能力不得靜默混搭後被忽略。schema 與 runtime 的合法設定需一致，未知屬性不得藉 additionalProperties=true 放行。
- HE-S22 CLI 仍只解析標準 15 欄。新 provenance 驗證接受原始 23 欄經共用 Python 轉換；檢核 config/output/source/report hashes、ledger原列與輸出對應及欄位紀錄。不得在 C# 重做 Python 轉換、猜原表欄位／學制別名。
- HE-S22 診斷保存 canonical 原值及完整來源原列/原件路徑/列號；所有機構數空值仍由 CLI TryParse 0 並警告。聚合／append／SQL 整數邊界及負值政策維持前契約。
- 原先15欄 canonical 已驗證路徑保留相容；有新 report provenance 宣告時必須完整驗證，不得失敗後回退舊路徑。

Expected Graph：mapping → load_config（宣告檢查）→ 共用 normalizer（選欄／缺欄留空／文字別名）→ 共用 artifacts（原列ledger+hash綁定）→ HE-S22 ReadSource（通用 provenance validator+標準欄讀取）→ 原七階段業務處理 → diagnostics（canonical+原件定位）。root 獨立原件 oracle 比對；本單位不新增專表前處理器。

RED：缺欄宣告、文字別名、四類共用原列與reporthash、schema接受標準宣告、HE-S22多層表頭原件接受／report篡改拒絕。回歸：既有plain、physicalProjection、unpivot、scaleDecimal與CLI業務／診斷測試。有效RED審查後才fill。

核准擴充：同一共用 provenance boundary 接至 CurrentTeacherImportCommand.ReadVerified（含 period 共用呼叫）以及 SpinOutReadSourceStage 的 spin-out-current/cooperative-current。僅調整讀取驗證，保留原件路徑供來源判斷與舊非current profiles。新增 RED 驗證教師原件投影可讀、研究原件投影通過 ReadSource 後仍由既有 Validate 嚴格拒絕錯誤業務表頭。

來源表頭空白分隔列：多列 sourceHeaders 可明示全空字串列，整個表頭區塊必須至少一個非空欄值；單列全空仍拒絕。明示空白列列入表頭座標，不視為資料列、不使用靜默跳過資料列替代。適用既有 plain／physicalProjection 共用 config 檢查。

XLS來源：原件SHA持續綁定，需透過共用工具宣告sourceConversion（工具版本、convertedPath、convertedSha256）讀取轉檔，manifest/report必須同一宣告並驗證轉檔SHA；來源診斷路徑仍保留原始XLS。此驗證不等同再次執行或證實第三方轉檔語意，root以原件獨立驗收。

研究後續接線：research-authorization-current、intellectual-property-current、teacher-research-sponsor-current 使用共用追溯驗證，只解析標準輸出，保留原件路徑、原列序與既有業務模型/參照處理。舊非current仍走原驗證。研6/7使用者已裁定技專本次 '--' 為0：只對 current TVEDB 確切 '--'（既有Cell trim後）金額補0並輸出完整原列警告；其他技專非法金額及舊profiles拒絕維持，高教已核准政策不變。此規則屬CLI業務，不得放mapText。

標準輸出固定文字：CLI拒絕normalized工作表的合併、公式與非文字儲存格，但原件可保留已核准數值表達。manifest.configMapping若宣告必須等於config中選中的mapping；原件／標準輸出的讀取限制分開，避免原件合法數值被新閘門拒絕。

教師current補充：授課時數TeacherClassHourReadSourceStage新report分支接共用追溯驗證，保留20/21標準欄及來源kind、七階段業務；不假定原件列2或原件已平面。CurrentTeacher.ReadVerified需另帶原件path/sheet/hash/row/cells，教20/21 sourceGroups與diagnostics、教8 employment warnings原件欄位不得在投影時遺失；canonical OriginalCells保留原用途。新metadata不參與業務鍵與數值判斷。

校務 physicalProjection 接線修訂：共用 provenance 驗證既有固定標準欄、原件/config/report/output SHA、原件多層表頭與逐格 inventory。六個 reader（必選修學分、畢業學分、助學、董監事、公開網址、外語授課）僅讀已驗證的標準值及 semantic presence，不重新投影原件。保留實體欄順序、原始列號、排除列、零起算資料 inventory ordinal；metadata 常數不列為 presence，absent 不偽造實體空白欄。助學 higher-non-a 本批缺學期允許明示 profile-metadata 學期1（已核准既有業務）；其他新增數值預設禁止。原始列序不因多層表頭而增加，畢業 area allocation 仍足夠容納全資料 inventory。新 report 路徑失敗不得回退舊 reader；舊無新 report 路徑維持原驗證。

Expected Graph 擴充：school 六 reader → shared physical provenance（通用 ledger／原始格／來源與輸出座標驗證）→ 原各表 semantic cells/固定標準欄模型 → 原業務/參照/寫入。RED 六 reader 對多列表頭、改欄排序、未選原欄及明示 derived 學期的合法 fixture 能通過 ReadSource 邊界；追加負向控制拒絕 source/report ledger 篡改、presence 造假、derived/absent 不對稱、excluded 無完整追溯。

本屆屆數明示本批政策（並非完全 Legacy 缺格等價）：Legacy FrmSirdDirectorAndSupervisorList.cs:145–150 只有遇到空字串實體格才設 '-'；CreateDirectorAndSupervisorCommand.cs:22/26/51 顯示完全缺格預設 null 並原樣傳遞。本批舊 canonical 已將缺格表示為標準欄空字串並匯入 '-'。僅對新 verified provenance 路徑，本屆屆數在固定標準欄為空時沿既有CLI空值→'-'，原件缺格 presence 仍保留；另外九欄仍須實體存在。舊無新 provenance 路徑不變。以 source 上明示 verified-standard 邊界旗標傳遞，不以檔名／年度猜測。RED：本批缺屆數允許且目標'-'；九欄各別缺格與舊路徑缺屆數拒絕為控制。

實體表頭 ledger 保留 OpenXML 原列實際寬度，與宣告表頭比較時只允許補空字串尾欄；超出宣告寬度的非空值拒絕，不修改原 ledger。sourceCells 的 numberFormatId／numberFormatCode 必須與原件儲存格 style 的實際格式一致；僅驗證格式事實，不在 C# 重跑 Python 數值顯示轉換。RED：省略空尾合法、重綁 report hash 仍拒絕格式 ID／code 篡改。
