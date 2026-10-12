# 教12 學術主管不符合聘任資格 raw 匯入契約候選

狀態：**Gate 1 LOCKED（2026-10-12，主 agent 依使用者逐項裁定與來源／正式唯讀盤點審查通過）**。共通程序依 [migration SOP](../../../shared-workbook-normalization/migration-sop.md)；來源版本與正式表唯讀事實見 [Gate 1 盤點](gate1-source-inventory.md)。本批只處理 114 學年度兩司 raw；112／113 年、衍生 view、正式庫寫入與發布均不在本批。

## 已核定來源

原件根目錄：`/home/cys/external/plan-work/匯入資料`。兩份檔案均唯讀，須以精確路徑、工作表與 SHA-256 識別；不得以同值或原始回填版本替換。

| 單位 | 核定檔案／工作表 | SHA-256 | 有值列 |
| --- | --- | --- | --- |
| 技職司 | `11410/資訊公開/教育部/技職司/教12. 學校學術主管不符合聘任資格統計表-以「校」統計.xlsx`／`工作表1` | `423143bdb92ad3ced152f18da30ad567fa9a9c9a4e161e752f4787faa92a563d` | 第 2–12 列，共 11 列 |
| 高教司 | `11410/資訊公開/教育部/高教司/教12. 高教-學校學術主管不符合聘任資格統計表-以「校」統計.xlsx`／`工作表2` | `0d9a73cf5eb5e3431dffe14fa9df8a166857698cc9e50b5b037551af6302f655` | 第 2–13 列，共 12 列 |

兩來源共 23 個有效原列，各有 8 欄相同表頭：`學年度`、`設立別`、`學校類別`、`學校代碼`、`學校名稱`、`單位主管類別`、`單位名稱`、`備註`。高教司較早 1210 原件第 3 列「開南大學／人文社會學院」校碼 `1048`，核定後續平面第 2 列為 `1049`。正式來源主檔中 `1048` 屬亞洲大學，`1049` 屬開南大學；本批以核定平面的 `1049` 為輸入，保留版本差異紀錄，不改寫 1210 原件。

Gate 1 唯讀重查：兩份核定檔的第 1 列八欄表頭完全相符，資料列分別正好第 2–12 列與第 2–13 列，無第九欄或尾隨資料列。23 列校碼全部為四碼 ASCII 大寫英數；14 個不同校碼在正式 `SYS_B_UNIVERSITY` 各有唯一一列。23 個單位名稱皆可用 Big5 編碼，最大編碼長度技職 24 bytes、高教 22 bytes，均小於 `UNIT_NAME varchar(200)`；Gate 4 仍須在隔離 SQL 寫入後逐列讀回並比較字元與 bytes，不能由本次唯讀檢查代替。

較早回填原件的額外職稱／身分類別與「是否為技術類」欄位，依使用者裁定只記來源版本差異，不寫入教12 raw；核定平面檔本身不含這些欄位。

## 已核定資料語意

- 每份來源各需 JSON mapping、共用 Python 平面產物、轉換報告與 manifest，保留來源檔、工作表、原列號及原列八格，並核對各檔及產物 SHA。即使核定來源已是平面格式，也須走同一前處理。CLI 僅接收約定產物。
- `學年度` 必須為 `114`。`學校代碼` 為四碼 ASCII 大寫英數，原字面保留；以來源 `SYS_B_UNIVERSITY` 查唯一 `UNIVERSITY_KEY`，不借 SBRD 展示狀態過濾。缺失、歧義或格式不符時整批拒絕。`設立別`、`學校類別`、`學校名稱`保留追溯，不覆寫來源主檔。
- `單位主管類別`：`學術(學院)主管→Col`、`學術(系、所、學位學程)主管→Dept`、`學術(科)主管→Div`。未知類別整批拒絕；`單位名稱` 不得為空，寫入後須符合正式 `varchar(200)` 表示範圍。
- `單位名稱` 寫 `UNIT_NAME`。`備註` 寫 `COMMENT nvarchar(200)`；來源真空白經核定為空字串 `''`，不是 SQL NULL。114 技職 11 列及高教 2 列真空白。高教 10 個非空備註最大 8 個 UTF-16 code units，均可寫入 `nvarchar(200)`；正式 114 技職對應 11 列為 `COMMENT=NULL`，因此正式唯讀對照在此欄有預期表示差異；不可為消除差異改寫本規則。
- 來源重複一律拒絕。來源及目標自然鍵均按正式唯一鍵 `(YEAR, DATA_SOURCE, UNIVERSITY_KEY, UNIT_NAME, MANAGER_TYPE)` 判定，不沿用 legacy 僅依學校與單位保留首列的行為。須跨兩來源檢查；任一重鍵指出所有來源列並整批拒絕。
- `DATA_SOURCE=MOE`、`UNQUALIFIED_DIRECTOR_SERIAL_KEY=1`、`HAVE_DATA=Y`、新列 `ACTIVE=N`。業務鍵由交易內 `SEQ_RPT` 配發；`RPT_SEQ` 由 SQL identity 配發；`TRX_USER_KEY=Robot`、`TRX_USER_SERIAL_KEY=1`，`TRX_DATE` 依交易時間寫入。
- 重匯遇既存同自然鍵且業務值相同時忽略且既存列不變；異值時整批拒絕、零寫入。同值比較涵蓋 `COMMENT` 的**字面表示**（`NULL` 與 `''` 不相同）、serial 及 `HAVE_DATA`。`ACTIVE`、業務鍵、identity、交易日期與使用者是既存狀態／稽核欄，排除同值比較；忽略時不得改動既存 `ACTIVE`，包括正式既存 `Y`。因此正式既存技職 11 列的 `COMMENT=NULL` 與本批預期 `''` 是異值，直接對正式庫重匯應拒絕；本批不對正式庫寫入。

正式目標為 `dbo.SIRD_UNQUALIFIED_ACAD_DIRECTOR`；唯一鍵、欄位、空值與既存 114 `MOE` 23 列資料見 [Gate 1 盤點](gate1-source-inventory.md)。正式既存 `ACTIVE=Y` 與新列 `ACTIVE=N` 分別是狀態與新增預設，不得因既存 `Y` 修改新列規則。

## 既有行為與核准變更

Legacy 固定讀首張工作表／首列表頭、來源同校同單位只留首列、未知主管類別保留空碼、新列 `ACTIVE=N`、空備註依舊流程可能成 NULL，並直接 bulk insert。核准新流程以精確 SHA 的兩份後續平面檔為來源；所有來源重複拒絕；空備註寫空字串；同鍵同值忽略、異值拒絕；新列 `ACTIVE=N`，忽略時保留既存 `ACTIVE`。原始回填檔的額外欄只作版本差異比對。

## 七階段與交易邊界

| 階段 | 職責 |
| --- | --- |
| ReadSource | 取得兩份經 JSON mapping 與共用 Python 產生的約定平面 XLSX、報告與 manifest，保持核定來源唯讀 |
| Validate | 核對兩檔 SHA、sheet、8 欄順序、原列 11＋12、年度、追溯與產物雜湊；格式或資料列不符整批拒絕 |
| ApplyBusinessRules | 驗校碼、主管類別、單位名稱與備註表示；查來源主檔唯一學校鍵，跨來源按正式自然鍵拒絕所有重複 |
| ShapeTarget | 每有效列形成一筆 raw 候選；三類主管轉碼，空備註成 `''`，固定 `MOE`、serial 1、`HAVE_DATA=Y`、新列 `ACTIVE=N` |
| PrepareWrite | 查既存自然鍵與業務值；同值標忽略，任一異值整批拒絕，確定缺鍵列後才配業務鍵 |
| Commit | 兩來源單一交易，僅寫缺鍵列；任何 SQL 故障完整 rollback，既存列和交易序號保持原狀，可 retry |
| ProjectResult | JSON 預覽零寫入；按來源檔、sheet、原列號及完整八格回報 ready／written／ignored／rejected／rolled_back，總數守恆 |

兩來源視同一次教12批次；不得一份成功一份失敗。異值、重鍵、無效參照在交易前拒絕；SQL 故障後不得將未提交列回報 written。對已忽略、拒絕及回滾的來源列，結果需保留完整原列與原因。正式庫僅唯讀對照；交易驗收在本機隔離庫完成。

## Mapping 規格與 Gate 2–4 案例

每來源各有一份 JSON mapping：精確檔名、工作表、首列八欄表頭、資料列到第一個實體空白列、八欄依序輸出，不在 Python 改業務值。具體草案見 `normalization-tvedb.json`、`normalization-hedb.json`。Python 讀取並驗證核定原檔的路徑、SHA、工作表、表頭與列界，產生平面產物、逐列來源對應、轉換報告及來源／mapping／產物 SHA manifest，並確認前後原檔雜湊不變。CLI **只讀平面產物、manifest、mapping 與報告，不解析也不重新開啟原始 Excel**；核對 manifest 中鎖定的來源 SHA、mapping ID／SHA、sheet、原列 11／12、八欄對應、產物／報告 SHA、來源列映射及報告成功狀態。任何一項不符拒絕。Gate 4 須另以獨立原件 oracle 核對 manifest 所指的來源列與值；不能僅因 manifest 自述即宣稱原件對帳通過。

1. 兩份來源各 8 欄、11＋12 列、23 筆；Python 平面、CLI JSON 與隔離 SQL 須由獨立原件 oracle 逐來源列、逐欄、逐鍵核對，原始備註真空白與 SQL `''` 的核准表示差異分別記錄。
2. 錯 SHA、錯 sheet／表頭／欄序、非 114、錯校碼、未知主管類別、空單位、重複自然鍵（同來源或跨來源）、缺失／歧義學校，皆需指出原列並整批拒絕、零寫入。
3. 隔離庫首匯 23 筆；保留既存資料再匯時應新增 0、忽略 23，既存 `ACTIVE` 及其他欄位全不變。部分既存只補缺列。任一同鍵 `COMMENT` 異值（含 NULL 對空字串）或其他業務值異值，整批拒絕。
4. 驗證 JSON 零寫入、真 SQL 故障完整 rollback、既存列及 `SEQ_RPT` 不變，排障後 retry 成功；正式 schema／參照快照與隔離庫驗收分開標示，不宣稱正式匯入。

Gate 2 的可編譯 stub、Expected Graph、有效 Behavior RED 須由主 agent 審查後才可填充實作；Gate 1 鎖定不表示 RED 或驗收已通過。
