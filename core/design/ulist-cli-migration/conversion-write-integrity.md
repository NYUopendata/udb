# 一覽表轉換寫入與讀取契約

2026-11-03使用高教114/1/SECOND與115/1/FIRST的來源及正式資料交叉盤點；正式資料不是正確答案。115用批次ROW_MAP定位來源，114用學校、路徑、單位及人員外部識別碼唯一配對，無法唯一定位者另列。個人明細只保留在外部plan-work。

## 聘書職級

一覽表RANK保存中文來源標籤。UDB的教師查詢SQL以RANK連接SSYS_COMBOBOX_LIST.DATA_NAME取得排序碼；ulist API StaffSql直接選取t.rank，教師查詢也直接輸出rank，不會把Prof等內部代碼翻回中文。

115正常教師56,252列中，55,796列存了英文內部代碼，192列原文軍護教師變成空字串，264列原文NULL也變成空字串。正式字典包含軍護教師，其來源資訊不能丟失。114有210列軍護教師存成無、256列來源NULL存成無，因此不能以114之無回填115。

修正：正常及WRONG表共用來源中文標籤，缺值存SQL NULL並保留來源provenance，不將無法對應內部英文代碼的文字清空。內部ContractRank.Id不再作為一覽表RANK的儲存內容。這是明確修正legacy差異；Oracle來源本身不修改，另由ProjectionCompatibility揭露已指定的寫入差異。

## 職稱與角色

依使用者最後更正：Type=Teacher的JOB_TITLE固定字串教師；Manager使用來源職稱且必填，空白、NULL、-拒絕，不猜測職稱。President與V_President依校長及副校長職稱分類，保留完整來源職稱。115原有51,499列一般教師空職稱因此列修復候選。兩年來源主管未發現空職稱，但程式已加必填檢查防止新增缺漏。

## 其他欄位

- STATUS：原始與正式的唯一配對結果未發現反轉。ulist API EducationSystemSql及StaffSql只採STATUS=Y的招生學制，舊Stop命名不是反轉旗標的依據。
- 專兼任：專任→Full、兼任→Part；兩年正常唯一配對一致，API也以Full/Part為篩選值。
- 角色、任職狀態、借調：本次唯一配對一致，未依年度筆數增減認定錯誤。
- 性別及是否代理：115各17筆來源NULL正規化為-，屬來源缺值，不推測補值。
- 最高學歷學位：114正式51,015列皆為空，但來源有值；115的51,499列與來源一致。舊GetCellValue找不到表頭即回空字串，來源表頭與舊讀取器預期不同可造成此現象，但缺少當時中介檔與部署版本，不能斷言唯一根因或認定人工修改。

## API缺值缺口

查證ulist repo HEAD 9c9fcb4c7347366595790378aac1ec2e06d698ff。EducationSystemSql直接讀nullable SQL值，但EducationSystemDto三項數值為decimal=0；以其Dapper 2.0.123及原DTO重現DBNull→0，Divisions.ToString後為字串0。匯入端可正確儲存NULL不等於API已可保留NULL。後續依使用者同意，API DTO已改為decimal?；既有字串輸出將缺值呈現空字串，真0仍為字串0。尚未正式部署。

數值欄位、精度與修復方案另見[numeric-write-integrity.md](numeric-write-integrity.md)。本次程式修正並未修復正式庫；所有正式修復需逐列可追溯，不能直接拿114值覆蓋115。

## 修正後離線回放

以同批115標準化資料與既有reference/campus快照重新執行候選規劃，不連線HTTP或DB。正常教師候選56,252列，聘書職級為中文或缺值標記：教授18,158、副教授12,044、助理教授15,394、講師10,075、86年03月21日前之助教94、軍護教師192、運動教練31、缺值264（SQL NULL）；一般教師51,499列職稱全部為教師。WRONG候選217列同樣保留中文職級，153列一般教師職稱皆為教師。這是修正後候選驗證，並非正式庫已修復。

## 校長與副校長特殊分類及缺值確認

2026-11-03使用者同意修正並指定缺值為DB NULL。聘書職級來源空白、NULL（不分大小寫）、-均寫SQL NULL；文字無仍為來源明確值，不擅自改成NULL。正常及WRONG表相同，不能以空字串或字面NULL代替。

舊FrmRptQueryImport.AddTeacherRow先判斷職稱包含校長設President，再判斷副校長覆寫V_President；新TeacherRoleClassifier先判副校長，否則校長，結果等價。JOB_TITLE保留完整職稱，RANK為另外的中文聘書職級，IS_AGENT獨立判斷代理。API以President排序0、V_President排序1；並以這兩種角色納入行政人員查詢，不依單位是否恰為admin排除校長。

本批115來源76校長及170副校長全有SYS_B_TEACHER正常對應，正式TEACHER_TYPE全符合規則；114為76及153。這兩種角色不需資料修正。WRONG流程沿用原始Teacher/Manager待處理角色，並未套正常入庫分類；本批校長及副校長沒有落入WRONG的列。不擴大或變更既有包含文字判斷規則。

本次為程式及離線／隔離資料庫驗證；正式資料尚未回寫、未部署。API實作與基線測試另見ulist同日期候選證據。
