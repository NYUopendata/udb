# 校13董事／監察人隔離驗收

指定114第三次兩個flat來源：高教623→623、技專727→689；100校union，職稱董事長／董事／監察人／公益監察人按原source順序保留。技專秘書32／其他3／顧問3共38列，仍逐列lookup、日期轉換與year validation後才filter。不按姓名去重或跨source合併。第一實體sheet bytecopy不改cell；真NPOI2.7.0 zh-TW對13520cells與openpyxl全符，兩選定來源numeric0、所有資料cell文字@。[來源](source-facts-2026-10-06.json)。

CURRENT lookup保legacy ACTIVE joined snapshot、C#exact Pad4 ID／State.ToUpper.Trim／not old、first duplicate與rawkey。日期原regex、五位OADate、ROC硬Substring及非全錨定怪異結果／throw由linked原legacy probe固定，不改成寬鬆修復。Year沿Int32與anchor，target轉canonical nvarchar字串；14個技專任期診斷含filtered列不阻擋，無日期或role資料修正。

新loopback14377／IPWEB_SCHOOL13_20261006。18欄、15NVARCHAR UTF16 metadata、NAME唯一nullable、單PK RPT_SEQ、nonidentity為明示離線overlay；SQL RPT_SEQ=hexkey−1是技術差異，不能冒稱legacy batch auto-increment等價或正式identity已驗。100 CURRENT synthetic refs；sharedrenderer要求的114/1=UNUSED1141支持period/master未由本CLI查詢，不能當來源新增學期。正式schema/reference未驗。

2正常JSON逐17plan欄，雙輪正常SQL各623+689不清庫，NOW1→1313→2625。各profile以真CHECK拒最後retained新row，整批rows與SEQ不變，移除測試constraint後各retry成功。6成功SQL批次全部18欄、role/gender counts、globalkey與RptSeq、每batch單clock及window吻合。最終3937列含sentinel0/key1／NOW3937；Unicode、schema／PK、CURRENT/ref/combo/unusedmaster、所有舊列及原件SHA保全。

另synthetic一列秘書、空法人／gender，使用同100校ref之一。第3JSON為0row；真shared SqlAccountingDbContext／SqlBulkCopy空DataTable成功，prepared0／committed0，all-filtered-sql-before/after全部rows與SEQ完全相等，不造key／row。兩非blocking diagnostics原stdout保留。此為技術probe，不算原件列數。

Root獨立openpyxl oracle不引用worker投影，覆核623/727來源、623/689retained、38filtered、JSON17／SQL18六批逐欄、role/gender、14diagnostics含filtered、2真rollback、emptySQL及2diagnostics、CURRENTrefs/schema/PK/pins/sentinel／單clock，全PASS。

143.NET+9Python有效assertionRED先root核再fill，無historicalremediation。完整.NET2450pass／1既有skip，Python444主tests+28subtests=472JUnit全綠；新增runner後layout4pass。真Roslyn32types／7bindings／321calls／0errors對lockedExpected。GREEN Python錯venv invocation failure分列留存，修正runner後只續跑Python，不算業務RED。

[Receipt](acceptance-receipt.json)、[root獨立覆核](root-independent-review.json)、[RED](behavior-red.md)、[封存](evidence/manifest.json)。未正式連線、不push；其他批次或異常名單未驗收。
