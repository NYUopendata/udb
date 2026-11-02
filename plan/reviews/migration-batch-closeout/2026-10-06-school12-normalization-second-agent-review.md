校12覆核：PASS。

Root獨立讀取原始Excel及OOXML，與fill前原件快照一致；144／146原列各展開720／730筆，全部原格1305／1617與來源列、五筆target ordinal逐一相符。兩JSON全部12欄、六成功SQL批次全部13欄（含batch-local RPT_SEQ、配置key與逐列clock）一致。兩次第二學期真CHECK失敗前後完整資料與SEQ相同；重試成功。原4351筆composite keys及逐欄值保留，final8701／SEQ8701；schema、PK、synthetic references均不變，receipt全部evidence SHA核對通過。

24個新assertion RED原測試未改且全部GREEN；root核28原碼快照與證據雜湊。完整.NET3285 PASS加1既有NotExecuted；Python655加28subtests；fresh graph30 types／7bindings／512 calls、errors=[]，build/test/scan exits0。Root於驗收後重新執行runtime/assembly SHA及架構verify-only通過，未再執行SQL。原件格式責任已移至shared Python/JSON，CLI只收固定12欄及追溯契約。

歷史4351 baseline另由root從既有封存讀取，與本次唯讀snapshot逐位元相同。初次baseline helper選錯歷史資料夾、symlink fixture目錄缺漏等失敗保留，修正後通過；root原列對帳初稿誤認sourceValues為物件，修正為實際陣列後通過，未修改runtime或資料。

限制：只驗指定113兩學期兩來源；隔離nonidentity overlay與synthetic references，正式schema/reference未驗、正式DB零連線，無push或部署。
