# 教12 Gate 1 來源盤點

狀態：本批已核定 114 學年度技職司與高教司的後續平面檔；112／113 年另案。空備註、來源重複、重匯與 `ACTIVE` 規則見 [Gate 1 鎖定契約](contract-candidate.md)；2026-10-12 主 agent 審查通過。來源根目錄為本機 `local-imports`（位置見 `../inventory.json`）。原件沒有修改；正式 `HEIP_114_PRODUCTION` 僅執行 SELECT，寫入 0。

## 114 學年度候選

| 單位／版本 | 來源相對路徑 | 工作表 | 尺寸 | 資料列 | SHA-256 |
| --- | --- | --- | ---: | ---: | --- |
| 技職司回填 | `11410/資訊公開/教育部/技職司/原始資料/(1階)教12.學術主管不符合聘任資格(技職俞志)-回填.xlsx` | 教12 | 24×9 | 11 | `3846fd7ee58dc0318b657e06f69366825947d5d7e8dcd3070d2c9abd01efaaa6` |
| 技職司後續平面（核定） | `11410/資訊公開/教育部/技職司/教12. 學校學術主管不符合聘任資格統計表-以「校」統計.xlsx` | 工作表1 | 12×8 | 11（第 2–12 列） | `423143bdb92ad3ced152f18da30ad567fa9a9c9a4e161e752f4787faa92a563d` |
| 高教司 1210 | `11410/資訊公開/教育部/高教司/1210/(1階)(高5科至良)教12.學術主管不符合聘任1210-1.xlsx` | 教12 | 27×10 | 12 | `6ee28a028191c40cfd9a551a8af1892a687ed1b22ffeb129f925b4b7d66486c1` |
| 高教司後續平面（核定） | `11410/資訊公開/教育部/高教司/教12. 高教-學校學術主管不符合聘任資格統計表-以「校」統計.xlsx` | 工作表2 | 13×8 | 12（第 2–13 列） | `0d9a73cf5eb5e3431dffe14fa9df8a166857698cc9e50b5b037551af6302f655` |

資料列按第一欄 `114` 計數，不含表頭與說明列。技職兩版在年度、校碼、校名、主管類別、單位名稱、備註六欄逐列同值。高教兩版同樣有 12 列，惟 1210 原件第 3 列「開南大學／人文社會學院」校碼為 `1048`，核定平面第 2 列為 `1049`；其餘六欄值一致。正式 `SYS_B_UNIVERSITY` 的 `1048` 是亞洲大學、`1049` 是開南大學。原始 1210 檔非本批輸入，保持原值唯讀，平面版本差異保留追溯。

回填檔額外「是否為技術類」11 列皆填否；1210 檔額外職稱／身分類別為院長 1、主任 7、所長 4，技術類 12 列皆填否。依使用者裁定，這些欄位只留在來源版本比對，不寫入教12 raw；核定平面表本身沒有這些欄位。兩份原件與兩份平面表按 `(學校代碼, 單位名稱)` 皆無重複。技職備註 11 列皆空，正式對應 `COMMENT=NULL`；高教備註 10 列有文字、2 列空，正式對應 10 列有文字、2 列 `COMMENT=''`。依使用者裁定，本批 13 個真空白備註都應表示為 `COMMENT=''`，故正式技職 11 列會有預期表示差異，不以正式既存值覆寫契約。

112 年候選包括技職司兩版各 11 列、高教司兩版各 14 列、最終修正兩版各 13 列。113 年候選包括技職司原件 17 列與平面 15 列、高教司原件兩版與平面各 15 列。15 份候選的完整路徑與 profile 見 `../inventory.json`；112／113 年版本尚未核定，也未比對完整差異。

## 目標與既有行為

Legacy `ImportExcel/OpenData/Teacher/FrmSirdUniversityUnqualifiedAcadDirector.cs` 寫入 `SIRD_UNQUALIFIED_ACAD_DIRECTOR`，將三種主管類別轉為 `Col`、`Dept`、`Div`，設 `DATA_SOURCE=MOE`、`HAVE_DATA=Y`、新列 `ACTIVE=N`，並對同一檔內 `(UNIVERSITY_KEY, UNIT_NAME)` 重複只留首列。其查重鍵沒有主管類別，也沒有跨檔或既存資料處理。Legacy 固定讀第 1 張工作表、第 1 列表頭；114 兩份原件的 `教12` 是第 2 張工作表，且第 1 列為標題、第 2 列才是表頭；兩份平面檔符合舊格式。

2026-10-12 正式 `sys.columns`／`sys.indexes` 唯讀查詢：`RPT_SEQ int identity` 為主鍵；唯一鍵是 `(YEAR, DATA_SOURCE, UNIVERSITY_KEY, UNIT_NAME, MANAGER_TYPE)`。欄位依序為 `RPT_SEQ int`、`UNQUALIFIED_DIRECTOR_KEY varchar(12)`、`UNQUALIFIED_DIRECTOR_SERIAL_KEY int`、`YEAR int`、`DATA_SOURCE varchar(12)`、`UNIVERSITY_KEY varchar(12)`、`UNIT_NAME varchar(200)`、`MANAGER_TYPE varchar(12)`、`HAVE_DATA varchar(1)`、`ACTIVE varchar(1)`、`TRX_DATE varchar(19)`、`TRX_USER_KEY varchar(12)`、`TRX_USER_SERIAL_KEY int`、`COMMENT nvarchar(200)`；僅 `COMMENT` 可為 NULL。無欄位預設、外鍵與 check constraint；兩個索引皆無 filter，`IGNORE_DUP_KEY=OFF`；字串欄定序為 `Chinese_Taiwan_Stroke_CI_AS`。正式 114 年已有 `MOE` 23 列，全部 `HAVE_DATA=Y`、`ACTIVE=Y`、serial 1。正式自然鍵與兩司平面檔的 23 列一致，文字備註一致；正式 `UNIT_NAME varchar(200)` 的 Big5 bytes 須正確解碼後比較。兩司空備註的正式表示方式不同，如上所記。此對照不構成來源核定或新匯入政策。

## 關卡

已核定新列 `ACTIVE=N`；同鍵同值忽略時既存 `ACTIVE` 不變。Gate 2 RED、實作與隔離驗收狀態由後續紀錄更新。
