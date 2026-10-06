# 校12 共用前處理與固定格式驗收

核准來源為高教司原件工作表2的144列與技職司原件工作表1的146列，各含113上下兩期，分別展開720／730筆。高教原件第二張性別明細工作表不納入匯入，不重複加總；技職既有presentation原檔未納入。各期原碼1195／1085維持原件，未統一校碼。

兩來源以school-normalization.headers.json明示source sheet／headers，經共用normalize_excel.py產出固定12文字欄（原列、ordinal、年期校碼名稱、五類人數、presence）。numeric General使用既有finite-int32-integer格式整理；全部原始physical cell/row、header及not-selected設立別／類別保留追溯。缺格不補0；五類必須完整，明確空白由CLI判InvalidInteger。blank-tail與停止空列屬Python宣告政策，停止列與其後列保全inventory。CLI只驗固定欄位、manifest/source/config/output雜湊及ledger，不再讀原表格式或byte-copy。

五類kind、原physical順序、原路徑分類last-match、raw校碼查詢、兩期查詢、Int32 fail-stop與逐輸出SQL時鐘沿既有業務。JSON12欄無SQL時鐘；SQL13欄、nonidentity composite PK與batch-local RPT_SEQ從0起不變，不能以RPT_SEQ單欄識別全庫資料。

24個新C#有效assertion RED經root gate後fill，原測試file不變而全GREEN；Python13個既有Int32 controls不冒稱RED。舊Unit／Integration fixture改固定語意輸入，數值顯示由Python controls覆蓋；symlink fixture首次未建立目錄所致test setup失敗保留TRX，補目錄後related136全PASS。首次fill的C#collection syntax編譯錯誤亦保log，非有效RED。完整solution build/test3285 PASS＋1既有NotExecuted、Python655 PASS＋28subtests，含3原件loss controls；fresh Roslyn30 types／7bindings／512calls／errors=[]，hash fail-fast在SQL前。

隔離庫127.0.0.1:14376／IPWEB_SCHOOL12_20261006沿用原container，既存4351列／SEQ4351與本slice歷史封存完整相等，未reset／seed。初次readonly helper誤取校1-2同名local目錄而assert失敗，腳本與SQL結果保留；修正歷史證據路徑後完整比對PASS，沒有DB異動。

兩來源各JSON保存完整before／after相等；兩輪append、各真第二期CHECK rollback與retry後共增4350筆，最終8701列／SEQ8701。JSON12及SQL13每欄／逐序／keys／逐列clock、全部原件列格、五類期別合計、舊composite keys與refs/schema/PK皆核對。expected由原始Excel獨立取得，不從normalized或shared mapping函式產生；source-reconciliation每原列保原值及五targetOrdinals。

正式DB零連線，nonidentity為離線overlay，正式schema／references未核實；其他來源年度未驗。舊normalize_tuition_and_miscellaneous_fees_exemption.py僅供歷史證據，新CLI拒其byte-copy manifest。使用流程：

```sh
python3 src/cli/tools/excel/normalize_excel.py --source '<原始Excel>' --config src/cli/config/school-normalization.headers.json --out '<新產物目錄>'
```

完整證據見completion-receipt.json、acceptance-receipt.json、expected/observed graph及evidence-archive.json。封存含RED source、測試／命令／SQL原log、兩manifest/report、JSON與DB完整快照、原格對帳及root獨立原件review；排除settings／憑證。reproduce/run_after_gate.py驗architecture及runtime/assembly SHA後才呼叫run_acceptance.py。

實作已提交 `b4eeb8d126cb63fbc2858f1bd892fd96b7c7dd2d`。completion receipt 與封存雜湊代表實作提交前的驗收快照；本次僅回填實際 commit，未改動驗收程式與結果。
