# 匯入品質判斷的原碼對照

I15直接執行舊`FrmRptQueryImport.ImportUniversity`的逐校迴圈，補足181筆`SBR_IMPORT_ERROR`先前僅有報告對資料庫的驗證。原方法內的條件、投影先後及重複錯誤均保持原文；只替換資料庫配號、期間查詢與UI外殼。I15當時沒有修改產品業務規則；I30另依使用者指示修正校本部有效檢查；I32修正院主管獨立招生條件，歷史數量不回寫。

## 判準與邊界

[擷取器](../../../src/ulist-cli/tests/IPWeb.Ulist.LegacyOracle/generate_projection_oracle.py)原樣擷取完整逐校迴圈、`CheckUniversityComment`、`AddErrorMessageRow`、郵件與網址檢查。它與I13原Reader／AppService／DataTable共用同一測試專案，`--check`會比對產生檔與原始碼。原迴圈中的DB寫入與外層catch不執行；例外會使驗收失敗，不沿用舊外層catch後回true的行為。

[測試轉接](../../../src/ulist-cli/tests/IPWeb.Ulist.LegacyOracle/LegacyQuality.Adapter.cs)從標準來源欄位建立舊domain物件；學校、學院、學系及教師依原Reader與AppService建立。品質檢查照原次序在`AddTeacherRow`角色改寫後執行。合成鍵只用於把原錯誤的學校與DataKey映回來源，既不呼叫正式配號，也不連線資料庫。

**輸入集合是新版已選入正常候選的物件。** 本輪獨立證明這組物件的品質問題與關聯指向，不反過來宣稱已獨立證明來源選入／拒絕資格。WRONG欄位、父關聯、表示錯誤與儲存容量分別沿用I5～I7／I13的證據；完整WinForms UI未啟動。

## 明訂差異

| 差異 | 執行方式 | 全量結果 |
| --- | --- | --- |
| 教師來源列不去重 | 舊AppService仍建立原Teacher；只對已證明是相同教師ID的舊拒絕補回該物件，保留各自來源與內部鍵 | 58筆來源獨立保留 |
| 六碼郵遞區號 | 原條件只檢查空字串／NULL；另依使用者指定，以六個ASCII數字獨立算期望 | 增加2筆 |
| 專長35中文字當量 | 獨立掃描原始標準文字的Unicode碼點；英文字母半字，其餘一字。按原角色改寫後的Teacher加入問題 | 增加110筆 |
| 校本部有效檢查（I30） | 在未修改的舊迴圈結果外，以舊Organization物件的Locations.Any(Category.Id==0)獨立計算核定差異；新版使用具名MainCampusCanNotBeEmpty.Apply | 合成案例與容器驗證；未重新統計全量來源 |
| 學院主管獨立檢查（I32） | 在原結果外，由舊College物件的主管、院名及所屬學制STATUS=Y獨立判斷，補上原缺系主管旗標漏報，列ApprovedCollegeManagerRecruitingDepartment | 合成案例與容器驗證；未重新統計全量來源 |
| 每校至少一名師資（I34） | 由舊Organization的校聘、院聘及系聘物件獨立確認Teacher是否存在；無時新增校級問題，列ApprovedUniversityTeacherRequired | 合成案例與容器驗證；未重新統計全量來源 |
| 學校本身為學院（I35） | 從未改動的AddUniversityRow產物讀UNIVERSITY_SORT，再由舊College物件檢查識別碼／名稱；列ApprovedCollegeSchoolFields，不修改舊錯誤集合 | 合成案例與容器驗證；未重新統計全量來源 |
| 全欄HTML編碼（I36） | 使用者核定來源拒絕規則，發生在正常／WRONG投影之前；不修改舊品質迴圈，也不藉其候選集合反證拒絕資格。詳[新規則](html-encoding.md) | 255欄位注入及Python→實際CLI容器驗證；未重新統計全量來源 |
| 公函與代理姓名 | 沿用I13的明示人工補值替代；元培只跳過公函自動補值，代理姓名取本人 | 不放寬其他品質檢查 |

舊迴圈產生69筆問題，加上兩項已核定格式差異112筆，合計181筆。以來源列、學校來源、DataKey token、表名、form、kind及訊息七項組合比較完整多重集合，差異為零。先前只證明「報告與DB相同」的限制由這個明確範圍取代，不能擴張為全部輸入資格已由舊Form判定。

## 可辨識退化的合成案例

[LegacyQualityTests](../../../src/ulist-cli/tests/IPWeb.Ulist.UnitTests/LegacyQualityTests.cs)包含五個執行案例：

- 學校沒有任何子資料且簡史含`#<br>`，須保留八筆舊錯誤，包括兩個不同的缺校區訊息；I30起依核定修正另加一筆「無校本部」；I34再加一筆「學校無任何師資」，原始八筆與兩項核定新增各自計數。
- 普通主管姓名含問號，學院主管重複產兩筆姓名錯誤；行政教師的亂碼／字數訊息也保留原重複分支。
- 主管職稱改為副校長後，按原迴圈順序不再計入Manager；招生狀態Y且缺系主管時，連動系與院主管問題。
- 狀態N不產上述缺主管與零年限問題；「不分院」只排除缺院主管問題，仍保留缺系主管。
- 三個年限／學分值為0且狀態Y時，保留六筆原檢查；相同教師來源、五碼郵遞區號及36字專長依核定差異驗證。

曾暫時移除產品中的第二筆學院主管姓名錯誤。新測試確實失敗，指出原碼期望2筆、新版僅1筆；還原後319項一般測試、Release build／publish通過，零警告零錯誤。mutation未提交。初次fixture的代理旗標「測試值」超過IS_AGENT一字容量而未選入主管，另一次使用錯誤簡史欄名；均修正測試輸入並保留失敗log，不算產品缺陷。另斷言七筆教師確實選入，避免空集合比對假通過。

## 全量與容器重現

沿用[匯入欄位對照](import-field-equivalence.md)的ProjectionReplay與容器命令。新版oracle另產生`expected-quality-issues.jsonl`、`quality-mismatches.json`及`verification.json.Quality`。期望來自原迴圈與上述明訂例外，不從新版Issues回填。

[容器驗證器](../../../docker/ulist-import-mssql/test-import-projection.py)若收到含Quality的新oracle，會以新唯讀連線查`SBR_IMPORT_ERROR`，用當批row map還原學校與DataKey，逐項核對來源、欄值及重複次數。學校或非空DataKey找不到對應會失敗，不能以空值掩蓋。舊I13 oracle仍可用，但會明示`original_quality=null`，不聲稱執行了新增檢查。

最新新容器已逐項核對181筆品質問題的七項組合、目標參照與重複次數；原正常／WRONG的3,271,139存庫欄值也再次核對，容器已確認移除。私有資料不得加入Git，正式資料庫本輪未存取。詳[I15證據](evidence/implementation-import-quality.json)與[handoff](handoff.md)。

## I30核定校本部修正

新版移除保留舊失效條件的相容處理，改以每校可匯入校區的分類代碼0判定。只產一筆校級品質問題，寫入SBR_IMPORT_ERROR及結果Excel，不新增整校拒絕。原legacy檔及自動擷取的原迴圈保留作歷史比對，不修改舊答案；測試轉接另列ApprovedMainCampusRequired。新舊其餘品質差異仍須為零。詳[I30證據](evidence/implementation-main-campus-i30.json)。
