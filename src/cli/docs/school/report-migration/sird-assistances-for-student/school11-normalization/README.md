# 校11 原件前處理與固定格式驗收

核准範圍為113/1的higher-non-a與technical-non-a，共7703原列。四profile的CLI均只接受共用Python固定14文字欄、必填profile／manifest與完整source/config/output追溯；v2／generic原表reader路徑已移除。校10原A profiles保留回歸。

| 來源 | 原列 | CLI業務去向 | 目標 |
| --- | ---: | --- | ---: |
| 高教資料庫，工作表1 | 374 | 按學校／period／sector／canonical kind聚合374組 | 748 |
| 技專資料庫，工作表2 | 7329 | 排除1876 A；5453明細聚合336組 | 672 |

原件SHA與固定欄名見上層source-facts；expected直接獨立讀原Excel，無normalized-output反推。`source-reconciliation.json`逐原列保完整原值、排除原因或target group及男女輸出ordinal；系所／學制／經費總和在physical ledger保全且明示not-selected-column。Python不做業務alias、filter或加總，學期1以JSON constant及逐列derived原因記錄。

現行前處理使用統一校務設定；下例為技專 non-A，高教可省略 mapping ID 或指定 `school-sird-assistances-higher-non-a-113-1`：

```sh
python3 src/cli/tools/excel/normalize_excel.py --source '<原始Excel>' --config src/cli/config/school-normalization.headers.json --mapping-id school-sird-assistances-technical-non-a-113-1 --out '<新產物目錄>'
```

歷史驗收時，兩技職來源檔名相同而工作表不同，因此校10保原school config，校11獨立JSON config；不猜表、不忽略SheetNotFound。初次合併config所致batch exit3及原產物完整保留於normalization-preliminary，config-relocation.json綁調整雜湊。新增config最初誤放reportName至mapping頂層被schema測試拒絕，修為既有output.reportName後通過；失敗log保留。舊專用normalize_sird_assistances_for_student.py僅供歷史證據，新CLI不接受其v2manifest。

28個新C#實際assertion RED、2既有profile guard控制PASS，root gate後fill；原School11測試未修改，30案全GREEN。Python無新增runtime能力，13既有constant案例為控制。全solution build/test：3261 PASS＋1既有NotExecuted；Python652 PASS＋28subtests，含3原件loss控制與獨立config schema。fresh Roslyn33 types／7bindings／763 calls／errors=[]；runtime與assembly SHA fail-fast在SQL之前執行。

隔離庫沿用127.0.0.1:14382的IPWEB_SCHOOL1011_SCHOOL10_FIXED_20261006，保留校10的281列／SEQ281／identity707，未reset。僅按原件校碼差集新增6個缺少reference，SQL及完整baseline由root先審；一般大學／公立為synthetic fixture屬性，非正式校屬性。每profile JSON全state前後相等；真CHECK rollback→retry成功→duplicate整批拒絕，另mixed新舊key rollback及A-only non-A空選擇no-op。最終1701列／SEQ1701／identity4263，舊A列完整不變。

另一歷史correction庫維持1701列／SEQ1701／identity4911，一次readonly完整state比較相等；不重設、不作無關reference查詢。正式DB零連線；schema僅與既有唯讀正式快照比對，reference仍是模擬。其他年度未驗。

證據包括acceptance-receipt.json、completion-receipt.json、expected/observed graph與evidence-archive.json。封存保RED source快照、完整log/TRX/XML、兩原件manifest/report、JSON/SQL全state、原列對帳、DB seed核准與root獨立原件review；不含settings／憑證。reproduce/run_after_gate.py先核architecture及runtime/assembly SHA，再啟動驗收。正式部署不在本批範圍。

實作已提交 `a32c46fe35c1699d58560752e47ee3cee25cb32b`。completion receipt 與封存雜湊代表實作提交前的驗收快照；本次僅回填實際 commit，未改動驗收程式與結果。
