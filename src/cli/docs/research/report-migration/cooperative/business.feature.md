# 研7行為驗收

Scenario: 保留合作企業來源資料
Given 有完整九欄且學校可查得的研7資料
When 匯入該資料
Then 每列產生category2、investment0、年度與校碼組成且r6尾2的主資料，及四種固定順序員工資料，零值與重複列不省略。

Scenario: 補足同來源校群
Given 原始路徑辨識資料來源且唯讀校群含未出現學校
When 完成來源資料處理
Then 依原query順序補113年零列；HEDB採非技專含null，其餘採技專；舊校與非CURRENT仍參與；已存在任何年度同校不重補。

Scenario: 以可定位警告保留舊數值語意
Given 次數含非Int32值或負值、金額含負值
When 匯入
Then 非Int32次數為0且負值不改，每個異常cell有row/year/school/field/raw warning；即使後續失敗仍保留。

Scenario: 拒絕無法精確寫入的資料
Given 無學校參照、非法年度/金額、超decimal15_2或無法表示的文字
When 匯入
Then 整批在提交前失敗，既有資料保持不變。

Scenario: 來源可追溯且不混淆研6
Given 原Excel與正規化manifest hash及逐格相符的九欄來源
When 由研7command匯入
Then 支援text及numeric原值且學校前導零不丟失；研6十欄及含衍生企業檔名被拒絕；研6command拒絕研7九欄。

Scenario: 來源證據或格式不合
Given manifest/hash不符或含公式/error/boolean/date/merged/自訂numeric格式
When 匯入
Then 不進行查校或寫入；header/row寬不符則物化snapshot後於驗證失敗。

Scenario: JSON與兩次資料庫匯入
Given 同一實際Excel、模擬參照、既有category1及其他資料
When 寫新JSON artifact及兩輪不重設資料庫匯入
Then JSON不寫DB；每輪追加正確主從資料與唯一identity，所有舊列及SYS_SEQ不變；逐欄、筆數、數值合計與原Excel oracle相同。

Scenario: 從表寫入失敗
Given 主表bulk可成功而從表被真實CHECK拒絕
When 提交
Then 同交易回滾兩表、舊資料與reference不變、保留warnings與失敗trace；解除故障後重試成功。

Scenario: 安全輸出
Given dry-run與MSSQL同時指定或JSON輸出已存在／等於任一輸入
When 執行
Then 在查校前拒絕，不覆寫原檔；同一次import只有一個批次audit時間。
