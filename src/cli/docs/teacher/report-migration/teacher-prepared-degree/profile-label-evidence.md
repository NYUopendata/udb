# STAT 學位標籤候選對照證據

狀態：使用者於2026-10-07裁定「以整合數據為基準」。只在精確STAT `1-5` 摘要驗收比較時，把「專科」對到整合明細「副學士」；未新增raw「專科」alias，亦不宣稱跨來源通用業務等價。[正式契約](../../../contracts/teacher-prepared-degree.contract.yaml)、[驗收結果](formal-acceptance-2026-10-07.json)。

## 正式資料庫與驗收資料庫

正式 HEIP 唯讀查詢確認：`SSYS_COMBOBOX_LIST` 的 `LEVEL/B1` 為啟用的「副學士」，同一正式列已進入驗收容器；`LEVEL` 沒有「專科」項目。114學年度教1-5 view 的 `DEGREE=B1` 亦顯示「副學士」，35校／37組合計54人；正式整合教師明細的 `EDUCATION=B1` 有53列合計54人。以學校代碼對照STAT摘要「專科」35列，35校總數皆相符、共54人。`SYS_SYSTEM_DET` 是學校學制參照，未找到「專科」或「副學士」名稱列，也不是本表 `EDUCATION` 的對照來源。此結果支持數值候選對照，仍未證明兩個標籤的業務定義等價。

專用驗收容器 `udb-acceptance-teacher-level-complete-20261007` 已以正式參照快照和正式教1-5 view 定義初始化；完整9筆`LEVEL`均納入，9表擷取欄位／鍵／索引及參照列值一致，view非空白行一致。[LEVEL初始化檢查SQL](verify-level-bootstrap.sql)在交易內確認B1、9筆與無「專科」別名；錯誤B1標籤的負例被拒絕且rollback後原值不變。教1-5 view以`EDUCATION`的CASE顯示學位名稱，不直接JOIN `LEVEL`。[正式對照證據](formal-degree-reference-2026-10-07.json)、[完整建庫證據](level-bootstrap-verification-2026-10-07.json)。另以同一快照建立全新14352容器，匯入114整合明細後完成STAT、技職、整合明細、view逐項驗收；保留原14351容器的既有回滾／重試資料。[驗收結果](formal-acceptance-2026-10-07.json)。

## 完整閱讀結果

- STAT sheet1-5 第1列標題「大專校院及宗教研修學院專任教師數-校別、學歷別」，第2列單位；第3至6列完整74欄表頭及merged維度已讀取。第7列以後全為114資料，沒有額外註解列；sheet對應OOXML relationship沒有comment part。未發現「專科／副學士」明示對照。
- `StatUniversityRegularTeacherPreparedByDegreeDefinitionCollection.cs` 全文已讀：學位定義列博士、碩士、學士、副學士或其他；沒有專科alias。
- 實際repo `slnOpenInfo/Static/udata/json/114/教職類/StatUniversityRegularTeacherPreparedByDegree.json` 全文已讀（version=Test，不能推定正式部署），學位定義亦只有副學士，沒有對照。
- Legacy `Education.cs`及Frm實際callsite、原view維持B1=副學士；未知rawlabel（含專科）空碼，view顯示其他。

## 一對一明細

完整readonly產物：`src/cli/.local/udb-acceptance-teacher-20261003/degree-profile-label-candidate.json`，SHA `5b053141fc9e0f8ad1b85df53c0c1bfb95861861f2ce1c5ddc72c5852b8f3977`。

包含：三層完整表頭與性別列、35個唯一year/school的summary row number、各列68格summary值及同序raw值（2380格）、49個非零bucket的year/school/degree/official/kind/rank/gender完整key、summary row/column、相同raw count及原明細row numbers。35列所有68格逐格相同，49非零桶總54；其他label差異0，raw未涵蓋0。並非只有aggregate54相符。

生成器 `.local/teacher-degree-profile-evidence.py` 只讀來源，標記CANDIDATE_NOT_BUSINESS_APPROVAL，沒有DB操作、來源寫入或長期分類變更。

## 已核准的限定比較規則

1. 必須三原檔hash及STAT精確profile/sheet1-5核對後，才容許執行已批准的比較投影；不是任意workbook文字取代。
2. 僅STAT摘要的學位欄「專科」投影為raw「副學士」，保留原label/row/column與對照值；不改source、normalized、raw DTO或degree mapper。
3. 比對35列×68全部格、49非零bucket完整keys、原始row indexes及54總量；任一key/count不符應失敗，不可用總量掩蓋。
4. 非「專科」學位label逐字保持；STAT其他436列完整68格仍比對。技職426×14不需要alias，独立保留。
5. 已交付純oracle測試明列raw「專科」/unknown/空label合併空碼，不變成B1；明確其他O與unknown空碼仍兩group。
6. 此裁定只授權STAT `1-5` 摘要驗收投影，不更動raw、CLI、正式LEVEL或其他年度／來源的對照規則。114來源範圍的逐格與view驗收結果見[正式驗收](formal-acceptance-2026-10-07.json)。
