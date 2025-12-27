# DefinitionCollection JSON 檔案生成進度

## 專案狀態總覽

**最後更新時間**: 2025-11-24

### 整體進度
- **總計需要**: 133 個 JSON 檔案
- **已完成**: 94 個 (71%)
- **剩餘**: 38 個 (29%)
- **分支**: feat/defintion_collection_read_json

## 各類別完成狀況

### ✅ 已完成 (100%)
- **教職類**: 37/37 ✓
- **財務類**: 17/17 ✓
- **研究類**: 7/7 ✓

### ⚠️ 進行中
- **學生類**: 27/52 (52%) - **缺 25 個**
- **校務類**: 7/19 (37%) - **缺 12 個**

---

## 待處理清單 (38 個檔案)

### 學生類 (25 個)

1. ✅ ~~SirdCollegeGrandPeople~~ (subagent 已處理)
2. SirdContinuingEducationAndExchangeStudent
3. SirdContinuingEducationAndExchangeStudent108
4. SirdGraduateEarn
5. SirdGraudatedMasterAndDoctorateThesis
6. SirdInternshipRightsProtection
7. SirdInternshipSituation
8. SirdJointDualDegreeStudent
9. SirdJointDualTransnationalDegree
10. SirdJointDualTransnationalDegree108
11. SirdParticipation
12. SirdProlongedStudyStudent
13. SirdRequiredElectiveSubjectEarn
14. SirdStudentOutsideSchoolTraining
15. SirdStudySituationDoubleMajor
16. SirdStudySituationInterscholastic
17. SirdStudySituationMinor
18. SirdUniversityStudentOutsideSchoolTraining
19. StatDropOutStudent_New
20. StatForeignStudentGroupByIdentity
21. StatSuspendStudent_New
22. StatUniversityDropOutStudent
23. StatUniversityDropOutStudent_New
24. StatUniversitySuspendStudent
25. StatUniversitySuspendStudent_New

### 校務類 (13 個)

1. ✅ ~~SirdAssistancesForStudent~~ (已手動創建)
2. ✅ ~~SirdAssistancesForStudentResource~~ (subagent 已處理)
3. ✅ ~~MoeTuitionsFeesWavier~~ (subagent 已處理)
4. SirdCoursesAndRatio
5. SirdDirectorAndSupervisorList
6. SirdMemberOfTheBoardRelativesByBlood
7. SirdSchoolEstablishForeighnLanguageTeaching
8. SirdSchoolFeesChargesStandards
9. SirdTuitionTollCollege
10. SirdTuitionTollCollege_New
11. SirdUniversityAdjunctAssistant
12. SirdUniversityAdjunctAssistantPaymentAmount
13. SirdUniversityPartTimeStipendSituation
14. StatLibaryBookInforMationFunding
15. StatSystemRegistrationRate
16. StatUniversityRegistrationRate
17. StudbUniversityStudentSchoolAttendanceRate

---

## 技術規格

### JSON 檔案結構
```json
{
  "version": "Current",
  "definitions": [
    {
      "seq": 數字,
      "nodeType": "Root" | "Sub" | "SelectedSub",
      "title": "標題",
      "content": "內容",
      "children": [...],  // 可選，用於巢狀結構
      "selected": "鍵"   // 僅 SelectedSub 需要
    }
  ]
}
```

### C# 到 JSON 映射規則
- `BuildRootNode(seq, nodeType, title, content)` → Root 節點
- `AddSubDefinition(seq, nodeType, title)` → Sub 子節點 (children)
- `AddSelectedSubDefinition(selected, seq, nodeType, title)` → SelectedSub 節點

### 檔案路徑規則
```
c:\code\udb\slnOpenInfo\Static\udata\json\113\{類別}\{檔案名稱}.json
```

類別對應：
- 學生類 → IP_Web.Domain.Student
- 教職類 → IP_Web.Domain.Teacher
- 校務類 → IP_Web.Domain.School
- 研究類 → IP_Web.Domain.Research
- 財務類 → IP_Web.Domain.Finance

### C# 原始檔路徑
```
c:\code\udb\Service\{Domain}\IP_Web.Domain.{Domain}\ServiceLayer\StatDefinition\{Name}DefinitionCollection.cs
或
c:\code\udb\IP_Web.Domain.{Domain}\ServiceLayer\StatDefinition\{Name}DefinitionCollection.cs
```

---

## 可用工具

### 已創建的生成腳本
存放位置：`c:\code\udb\Docs\統計說明\轉換程式\`

1. **generate_all_json_batch1.py** - 第一批生成腳本
2. **generate_json_batch2.py** - 第二批（研究類+財務類）
3. **generate_finance_all.py** - 完整財務類生成
4. **generate_json_files.py** - 通用生成工具
5. **generate_missing_json_files.py** - 缺失檔案生成
6. **generate_all_json_definitions.ps1** - PowerShell 批次腳本
7. **temp_generate_json.ps1** - 臨時測試腳本

### 手動處理步驟
1. 用 `file_search` 找到 C# 檔案位置
2. 用 `read_file` 讀取 LoadDefaultDefinitions() 方法（通常 55-200 行）
3. 手動轉換定義結構到 JSON
4. 用 `create_file` 創建 JSON 檔案（UTF-8 編碼）

---

## 後續工作計劃

### 階段 1: 完成校務類 (12 個檔案)
優先處理校務類剩餘的 12 個檔案，因為數量較少且結構相對簡單。

**預計時間**: 2-3 小時

### 階段 2: 完成學生類 (24 個檔案)
處理學生類剩餘的 24 個檔案。

**預計時間**: 4-5 小時

### 階段 3: 驗證與測試
1. 確認所有 133 個 JSON 檔案存在
2. 驗證 JSON 格式正確性
3. 測試 C# 程式能正確載入 JSON
4. 檢查 UTF-8 編碼

**預計時間**: 1-2 小時

---

## 注意事項

### 編碼要求
- **必須使用 UTF-8 編碼**（無 BOM）
- 保留所有中文字符
- 保留特殊符號（如 ‰、％等）

### 特殊結構處理
- **巢狀 children**: 使用 `children` 陣列
- **SelectedSub 節點**: 需要 `selected` 屬性指定父節點鍵
- **AttachedLink**: 某些節點包含附件連結

### 已知問題
- Subagent 批次生成可能失敗（token 限制）
- 部分檔案有複雜的多層巢狀結構
- 需要手動處理 OpenDataShardDefinition 的常數替換

---

## 完成標準

### 最終目標
- [x] 所有 133 個 C# DefinitionCollection 檔案已轉換
- [ ] 所有 133 個 JSON 檔案已創建（目前 94/133）
- [ ] 所有 JSON 檔案使用 UTF-8 編碼
- [ ] 所有 C# 程式能成功載入對應 JSON
- [ ] 通過所有單元測試

### 驗證命令
```powershell
# 確認 JSON 檔案數量
Get-ChildItem -Path "c:\code\udb\slnOpenInfo\Static\udata\json\113" -Recurse -File -Filter "*.json" | Measure-Object

# 確認 C# 檔案數量
Get-ChildItem -Path "c:\code\udb" -Recurse -Filter "*DefinitionCollection.cs" | Where-Object { $_.FullName -like "*ServiceLayer\StatDefinition*" } | Measure-Object

# 找出缺失的檔案
$csFiles = Get-ChildItem -Path "c:\code\udb" -Recurse -Filter "*DefinitionCollection.cs" | Where-Object { $_.FullName -like "*ServiceLayer\StatDefinition*" } | ForEach-Object { $_.Name -replace 'DefinitionCollection\.cs$', '' } | Sort-Object
$jsonFiles = Get-ChildItem -Path "c:\code\udb\slnOpenInfo\Static\udata\json\113" -Recurse -File -Filter "*.json" | ForEach-Object { $_.BaseName } | Sort-Object
$missing = $csFiles | Where-Object { $jsonFiles -notcontains $_ }
Write-Output "缺少 $($missing.Count) 個檔案:"
$missing
```

---

## 聯絡資訊

**專案分支**: feat/defintion_collection_read_json  
**參考文件**: 
- `Docs/DefinitionCollectionConversionGuide.md`
- `Docs/DefinitionCollection_JSON_Usage.md`

**範例檔案**:
- `Docs/sample-definition.json`
- `Docs/sample-definition-with-nested-children.json`

---

*最後更新: 2025-11-24 下班前*
