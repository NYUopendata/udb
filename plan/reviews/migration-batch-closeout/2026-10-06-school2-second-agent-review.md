# 校2 獨立審查結果

PASS。school_normalization 實作；root 獨立審查。

- 18 C#＋10 Python 原始RED為實際assertion失敗，build/discovery成功；完整source/evidence SHA核實。追加excluded count RED（expected1/actual0）與原順序RED（Assert.False actualTrue）均在fill前核定。Draft排除統計fixture不當RED證據。
- CLI只接受固定13文字欄，presence為明示語意欄名順序；檢查來源/mapping/產物hash及complete/disjoint原格ledger後才lookup。學制順序保留，明空學分報錯，缺席學分0、旧系碼NULL、missing university強制ISCED '-'、NVARCHAR不轉碼。Python格式邏輯無表名分支。
- Root另以openpyxl獨立重讀原始Excel，與實作前鎖定18,557列一致；兩JSON、四SQL、兩retry的15業務欄及順序逐一相等，四项decimal合計一致。未引用normalizer或writeroracle推導Expected。
- 最終碼驗收111,343→167,014列，新增55,671；兩次真SQL failure完整before/after與SEQ相同；既存列未變；全部receipt檔案SHA核實。預修正輪次55,672→111,343另保留，不作最終碼證據。
- 全套TRX直接解析3,033 Passed＋1既有NotExecuted；Python XML 588 testcase（560＋28 subtests）零失敗；build/test/scan exit0。Fresh Roslyn27 types、7 bindings、445 calls，零差異/錯誤。

限定113第三次兩核定原件及既有隔離synthetic references。正式schema/reference未驗證，未連正式DB、未修改原件、未push。其他表尚未因此完成。
