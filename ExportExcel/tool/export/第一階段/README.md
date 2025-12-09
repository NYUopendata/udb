# 學生類報表匯出工具

本工具用於從資料庫查詢學生類資料並匯出為 Excel 檔案，支援按學校分類匯出和統合報表匯出。

## 功能特色

- 📊 **完整學生類報表**：涵蓋所有39個學生類報表（學1-1至學17-2）
- 🏫 **按學校智能匯出**：可按學校匯出所有相關的學生類報表
- 📈 **統合報表匯出**：支援匯出不分學校的統合報表
- 🗂️ **中文檔名**：使用中文報表名稱作為檔案名稱，清楚易讀
- 🌐 **網路路徑匯出**：支援匯出到指定的網路共享路徑
- 📅 **日期自動化**：路徑中的日期變數 `{yyyyMMdd}` 自動替換為當前日期
- 📊 **動態表頭對應**：從 `SBR_REPORT_DISPLAY_FORM` 資料表動態載入表頭定義
- 🎯 **智能欄位過濾**：只匯出資料庫表頭定義中的欄位，按照定義順序排列
- 📈 **統計說明整合**：自動載入並加入統計說明到 Excel 檔案

## 支援的學生類報表

### 在學學生統計（6張）
- **學1-1.正式學籍在學學生人數-以「系(所)」統計** (StatStudent)
- **學1-2.正式學籍在學學生人數-以「校(含學制班別)」統計** (StatUniversityStudent)
- **學2-1.畢業生人數-以「系(所)」統計** (StatGraduateStudent)
- **學2-2.畢業生人數-以「校(含學制班別)」統計** (StatUniversityGraduateStudent)
- **學3-1.境外學生(港澳生)人數-以「系(所)」統計** (StatStudentOverseasHK)
- **學3-2.境外學生(陸生)人數-以「系(所)」統計** (StatStudentChina)

### 特殊學習狀況（6張）
- **學4.延長修業學生人數** (SirdProlongedStudyStudent)
- **學5-1.跨校修讀輔系、雙主修、學分學程人數** (SirdStudySituationInterscholastic)
- **學5-2.推廣教育及交換生人數** (SirdContinuingEducationAndExchangeStudent108)
- **學5-3.學生修讀輔系人數** (SirdStudySituationMinor)
- **學5-4.學生修讀雙主修人數** (SirdStudySituationDoubleMajor)

### 註冊率統計（3張）
- **學6-1.新生註冊率-以「系(所)」統計** (StatDepartmentRegistrationRate)
- **學6-2.新生註冊率-以「學制」統計** (StatSystemRegistrationRate)
- **學6-3.新生註冊率-以「校」統計** (StatUniversityRegistrationRate)

### 休退學統計（4張）
- **學7-1.退學學生人數-以「系(所)」統計** (StatDropOutStudent)
- **學7-2.休學學生人數-以「系(所)」統計** (StatSuspendStudent)
- **學7-3.退學學生人數-以「校(含學制班別)」統計** (StatUniversityDropOutStudent)
- **學7-4.休學學生人數-以「校(含學制班別)」統計** (StatUniversitySuspendStudent)

### 學生參與及出席（3張）
- **學8.學生參與學校事務與公共事務** (SirdUniversityParticipation)
- **學9.學生出席率統計** (StudbUniversityStudentSchoolAttendanceRate)
- **學10.經濟弱勢學生人數** (SirdCollegeGrandPeople)

### 境外學生統計（5張）
- **學11-1.境外學生人數-以「系(所)」統計** (StatForeignStudentGroupByIdentity)
- **學11-2.境外學生人數-以「校」統計** (StatOutlandStudent)
- **學11-3.境外學生(外籍生)人數-以「系(所)」統計** (StatForeignStudent)
- **學11-4.境外學生(外籍生)畢業人數-以「系(所)」統計** (StatForeignGraduateStudent108)
- **學11-5.境外學生(外籍生)畢業人數-以「校」統計** (StatUniversityForeignGraduateStudent108)

### 國際學術合作（3張）
- **學12-1.雙聯學制學生人數** (SirdJointDualDegreeStudent108)
- **學12-2.境外專班學生人數** (SirdJointDualTransnationalDegree108)
- **學12-3.雙聯學制合作案件數** (SirdJointDualDegreeCase108)

### 研究生相關（2張）
- **學13-1.博碩士學位論文-以「系(所)」統計** (SirdGraudatedMasterAndDoctorateThesis)
- **學13-2.博碩士學位論文-以「校」統計** (SirdUniversityGraudatedMasterAndDoctorateThesis)

### 兼任助理（3張）
- **學14-1.兼任助理人數** (SirdUniversityAdjunctAssistant)
- **學14-2.兼任助理時薪及平均工作時數** (SirdUniversityPartTimeStipendSituation)
- **學14-3.兼任助理年度支領金額** (SirdUniversityAdjunctAssistantPaymentAmount)

### 實習相關（2張）
- **學15-1.學生校外實習情形** (SirdInternshipSituation)
- **學15-2.學生校外實習權益保障** (SirdInternshipRightsProtection)

### 新版休退學統計（4張）
- **學16-1.休學學生人數(新)-以「系(所)」統計** (StatSuspendStudent_New)
- **學16-2.休學學生人數(新)-以「校(含學制班別)」統計** (StatUniversitySuspendStudent_New)
- **學17-1.退學學生人數(新)-以「系(所)」統計** (StatDropOutStudent_New)
- **學17-2.退學學生人數(新)-以「校(含學制班別)」統計** (StatUniversityDropOutStudent_New)

## 檔案結構

```
student_university.py    # 主程式：按學校匯出學生類報表
student.py              # 原始程式：統合學生類報表匯出
../config.env          # 配置檔案（在父目錄）
../db_service.py       # 資料庫服務（共用模組）
../excel_generator.py  # Excel 生成器（共用模組）
```

## 配置設定

在父目錄的 `config.env` 中設定：

```env
# 資料庫配置
DATABASE_SERVER=140.125.243.100
IP_DATABASE=IP_114_PRODUCTION
HEIP_DATABASE=HEIP_114_PRODUCTION
DATABASE_USERNAME=loyc
DATABASE_PASSWORD=your_password

# 匯出路徑設定
EXPORT_BASE_PATH=\\140.125.180.162\OpenInfo\03_每年檢核用\{yyyyMMdd}\loyc\v1\

# JSON 統計說明檔案路徑
JSON_BASE_PATH=../../../slnOpenInfo/Static/udata/json
ACADEMIC_YEAR=114
```

## 使用方法

### 1. 匯出特定學校的所有學生類報表

```bash
# 匯出國立政治大學的所有學生類報表（每個報表限制10筆資料）
python student_university.py university 0001 10

# 匯出國立臺灣大學的所有學生類報表（每個報表限制100筆資料）
python student_university.py university 0002 100
```

### 2. 匯出所有學校的學生類報表

```bash
# 匯出所有學校的學生類報表（每個報表限制100筆資料）
python student_university.py all_universities 100
```

### 3. 匯出統合報表（不分學校）

```bash
# 匯出所有學生類統合報表（每個報表限制50筆資料）
python student.py all 50
```

### 4. 查看學校清單

```bash
# 顯示所有可用的學校清單
python student_university.py list_universities
```

### 5. 匯出單一報表

```bash
# 匯出特定類型的統合報表（不分學校）
python student.py StatStudent 500
python student.py SirdContinuingEducationAndExchangeStudent108 1000
```

## 輸出目錄結構

### 按學校匯出
```
\\140.125.180.162\OpenInfo\03_每年檢核用\20251205\loyc\v1\
├── 0001-國立政治大學\
│   ├── 學1-1.正式學籍在學學生人數-以「系(所)」統計.xlsx
│   ├── 學1-2.正式學籍在學學生人數-以「校(含學制班別)」統計.xlsx
│   ├── 學2-1.畢業生人數-以「系(所)」統計.xlsx
│   └── ... (所有39個學生類報表)
├── 0002-國立臺灣大學\
│   ├── 學1-1.正式學籍在學學生人數-以「系(所)」統計.xlsx
│   └── ...
└── ...
```

### 統合報表
```
\\140.125.180.162\OpenInfo\03_每年檢核用\20251205\loyc\v1\AllReports\
├── 學1-1.正式學籍在學學生人數-以「系(所)」統計.xlsx
├── 學1-2.正式學籍在學學生人數-以「校(含學制班別)」統計.xlsx
├── 學2-1.畢業生人數-以「系(所)」統計.xlsx
└── ... (所有39個學生類報表)
```

## 報表ID對照表

| 報表ID | 報表名稱 |
|--------|---------|
| StatStudent | 學1-1.正式學籍在學學生人數-以「系(所)」統計 |
| StatUniversityStudent | 學1-2.正式學籍在學學生人數-以「校(含學制班別)」統計 |
| StatGraduateStudent | 學2-1.畢業生人數-以「系(所)」統計 |
| StatUniversityGraduateStudent | 學2-2.畢業生人數-以「校(含學制班別)」統計 |
| StatStudentOverseasHK | 學3-1.境外學生(港澳生)人數-以「系(所)」統計 |
| StatStudentChina | 學3-2.境外學生(陸生)人數-以「系(所)」統計 |
| SirdProlongedStudyStudent | 學4.延長修業學生人數 |
| SirdStudySituationInterscholastic | 學5-1.跨校修讀輔系、雙主修、學分學程人數 |
| SirdContinuingEducationAndExchangeStudent108 | 學5-2.推廣教育及交換生人數 |
| SirdStudySituationMinor | 學5-3.學生修讀輔系人數 |
| SirdStudySituationDoubleMajor | 學5-4.學生修讀雙主修人數 |
| StatDepartmentRegistrationRate | 學6-1.新生註冊率-以「系(所)」統計 |
| StatSystemRegistrationRate | 學6-2.新生註冊率-以「學制」統計 |
| StatUniversityRegistrationRate | 學6-3.新生註冊率-以「校」統計 |
| StatDropOutStudent | 學7-1.退學學生人數-以「系(所)」統計 |
| StatSuspendStudent | 學7-2.休學學生人數-以「系(所)」統計 |
| StatUniversityDropOutStudent | 學7-3.退學學生人數-以「校(含學制班別)」統計 |
| StatUniversitySuspendStudent | 學7-4.休學學生人數-以「校(含學制班別)」統計 |
| SirdUniversityParticipation | 學8.學生參與學校事務與公共事務 |
| StudbUniversityStudentSchoolAttendanceRate | 學9.學生出席率統計 |
| SirdCollegeGrandPeople | 學10.經濟弱勢學生人數 |
| StatForeignStudentGroupByIdentity | 學11-1.境外學生人數-以「系(所)」統計 |
| StatOutlandStudent | 學11-2.境外學生人數-以「校」統計 |
| StatForeignStudent | 學11-3.境外學生(外籍生)人數-以「系(所)」統計 |
| StatForeignGraduateStudent108 | 學11-4.境外學生(外籍生)畢業人數-以「系(所)」統計 |
| StatUniversityForeignGraduateStudent108 | 學11-5.境外學生(外籍生)畢業人數-以「校」統計 |
| SirdJointDualDegreeStudent108 | 學12-1.雙聯學制學生人數 |
| SirdJointDualTransnationalDegree108 | 學12-2.境外專班學生人數 |
| SirdJointDualDegreeCase108 | 學12-3.雙聯學制合作案件數 |
| SirdGraudatedMasterAndDoctorateThesis | 學13-1.博碩士學位論文-以「系(所)」統計 |
| SirdUniversityGraudatedMasterAndDoctorateThesis | 學13-2.博碩士學位論文-以「校」統計 |
| SirdUniversityAdjunctAssistant | 學14-1.兼任助理人數 |
| SirdUniversityPartTimeStipendSituation | 學14-2.兼任助理時薪及平均工作時數 |
| SirdUniversityAdjunctAssistantPaymentAmount | 學14-3.兼任助理年度支領金額 |
| SirdInternshipSituation | 學15-1.學生校外實習情形 |
| SirdInternshipRightsProtection | 學15-2.學生校外實習權益保障 |
| StatSuspendStudent_New | 學16-1.休學學生人數(新)-以「系(所)」統計 |
| StatUniversitySuspendStudent_New | 學16-2.休學學生人數(新)-以「校(含學制班別)」統計 |
| StatDropOutStudent_New | 學17-1.退學學生人數(新)-以「系(所)」統計 |
| StatUniversityDropOutStudent_New | 學17-2.退學學生人數(新)-以「校(含學制班別)」統計 |

## 注意事項

1. **路徑設定**：請確保 `EXPORT_BASE_PATH` 指向的網路路徑可以存取
2. **資料庫連線**：需要正確的資料庫連線設定才能查詢資料
3. **JSON 統計說明**：如果對應的 JSON 檔案不存在，會使用預設的統計說明
4. **檔案權限**：確保對輸出目錄有寫入權限
5. **資料量控制**：建議使用 limit 參數控制每個報表的資料筆數，避免檔案過大
6. **欄位對應**：系統會自動從資料庫 `SBR_REPORT_DISPLAY_FORM` 表載入表頭定義
7. **智能欄位過濾**：
   - 只匯出資料庫表頭定義中存在的欄位
   - 按照資料庫 `SHEET_SEQ` 定義的順序排列欄位
   - 如果資料有18個欄位，但資料庫只定義11個，則只匯出這11個欄位
   - 確保表頭和資料完全對應，不會出現欄位錯位問題

## 常見問題

### Q: 如何只匯出特定學校的報表？
A: 使用 `python student_university.py university <university_id> [limit]` 命令，例如 `python student_university.py university 0001 100`

### Q: 如何修改表頭定義？
A: 表頭定義儲存在 IP 資料庫的 `SBR_REPORT_DISPLAY_FORM` 表中，可以透過修改該表來調整表頭。修改 `SHEET_COLUMN`（欄位名稱）、`SHEET_HEADER`（中文表頭）、`SHEET_SEQ`（順序）。

### Q: 為什麼匯出的欄位比資料庫查詢的少？
A: 這是正常的！系統會根據 `SBR_REPORT_DISPLAY_FORM` 的定義，只匯出需要的欄位。例如：
- 資料庫視圖有 18 個欄位
- 表頭定義只設定 11 個欄位
- 最終只匯出這 11 個欄位

這樣可以確保：
1. 表頭和資料完全對應
2. 不會匯出不需要的欄位
3. 欄位順序符合業務需求

### Q: 檔案名稱為什麼是中文？
A: 為了讓檔案名稱更直觀易讀，系統使用中文報表名稱作為檔案名稱。特殊字符會被自動清理。

### Q: 如何查看有哪些學校可以匯出？
A: 使用 `python student_university.py list_universities` 命令查看所有可用的學校清單。

## 技術細節

- **資料來源**：HEIP 資料庫的學生相關視圖（`OPENDATA_STAT_*_REPORT_VIEW` 或 `OPENDATA_S_*_REPORT_VIEW` 等）
- **表頭定義**：IP 資料庫的 `SBR_REPORT_DISPLAY_FORM` 表
- **學校清單**：HEIP 資料庫的 `OPENDATA_B_SBRD_UNIVERSITY_MTL` 表（處理改名/重組學校）
- **統計說明**：JSON 格式的統計說明檔案（位於 `slnOpenInfo/Static/udata/json/114/學生類/`）
- **輸出格式**：Excel (.xlsx) 格式，包含資料工作表和統計說明工作表

### 欄位處理邏輯

1. **查詢資料**：從 HEIP 視圖查詢完整資料（例如：18個欄位）
2. **載入表頭定義**：從 `SBR_REPORT_DISPLAY_FORM` 查詢欄位定義（例如：11個欄位）
3. **欄位對應**：
   ```
   資料庫定義: [YEAR, BUILD_TYPE_NAME, UNIVERSITY_TYPE_NAME, UNIVERSITY_ID, ...]
   實際資料:   [YEAR, BUILD_TYPE_NAME, UNIVERSITY_TYPE_NAME, UNIVERSITY_ID, ..., 其他7個欄位]
   
   匯出結果:   只包含資料庫定義的11個欄位，按照 SHEET_SEQ 順序排列
   ```
4. **表頭對應**：每個欄位使用資料庫定義的 `SHEET_HEADER`（中文表頭）
5. **缺失處理**：如果資料庫定義的欄位在實際資料中不存在，會顯示警告並跳過該欄位

## 與 C# 版本的對應關係

本 Python 工具參考了 C# 版本的 `Student.cs` 實作：
- 支援所有 `Student.cs` 中定義的 39 個報表
- 保持相同的報表 ID 和命名規則
- 使用相同的資料庫視圖和表頭定義機制
- 匯出格式和結構與 C# 版本一致
