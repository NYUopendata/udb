# 校2 共用 physicalProjection 與固定 CLI

契約 0.2.0，核定範圍為11410第三次提供的113年度兩份原始Excel：高教11496列、技專7061列。正式schema、identity及reference未驗；本輪使用既有隔離SQL與模擬參照，不延伸為正式環境已驗收。

```sh
python3 src/cli/tools/excel/normalize_excel.py --source '<原始.xlsx>' --config src/cli/config/school-normalization.headers.json --out '<新目錄>'
dotnet run --project src/cli/src/IPWeb.AccountingImport.Cli -- compulsory-course-credits import --file '<normalized.xlsx>' --manifest '<manifest.json>' --target json --output '<新結果.json>'
```

JSON模式仍需唯讀學校、學制與報表主檔參照。憑證不放命令列或封存。舊byte-copy工具僅供歷史重現，其manifest不再受目前CLI接受。

共用Python依JSON sourceColumn投影成13欄：原始列號、11個原值欄及存在欄位順序(JSON array)。Python保留缺席／明確空白差異與原物理順序，不補學分0、不轉資料庫代碼。CLI驗固定文字欄、config/mapping/source/output雜湊、完整原列原格ledger及presence順序後，才查參照及套用原業務規則：缺學分0、明空錯誤、學制名稱／代碼依存在順序最後勝出、查無學校ISCED為「-」、NVARCHAR及decimal(10,2)。

原列每個實體格恰有output或明示omission。非空但沒有選取欄位的原列仍保留；原件首個全實體空白列之後停止輸出，但該列與後續原列完整記錄於excludedRows與報告。CLI SourceRowCount計完整inventory，與匯入列數分開。既有blank-tail與numeric display已移至Python宣告policy，CLI不再解析原件幾何或格式。

30個有效assertion RED經root gate後fill（18 CLI＋10 Python；excluded count及presence原序各追加1）；另3個原件oracle控制測試拒絕少列、重複列及總和不變的兩筆數值互換。後者驗既有oracle能力，不冒充新增行為RED。舊unit測試以semantic欄位契約更新，原始geometry的blank-tail規則改由Python測試。

[Expected Graph](expected-graph.json)維持原七角色與DTO基準，只綁核准0.2契約；[Observed](observed-graph.json)由fresh Roslyn掃描。[驗收runner](reproduce/run_acceptance.py)從原始OOXML獨立建立expected，並直接讀原XML核對每原格raw值與ledger，不使用受驗mapping或normalized組expected。

預順序guard驗收保存在封存內`local/acceptance/`，55,672→111,343列；其成功僅屬當時程式，不作最終碼證據。最終碼使用獨立`local/acceptance-final/`，保留既存資料後再執行JSON、兩輪SQL及兩來源真CHECK回滾／重試，無reset/reseed。完成數據、測試與雜湊見[completion receipt](completion-receipt.json)、[持久封存索引](evidence-archive.json)。

最終驗收：111,343→167,014列，新增55,671，SEQ同數；18557原列每筆18 target欄核對通過。Root以轉換前獨立openpyxl原件預讀再次比對15業務欄及順序，2 JSON、4 SQL、2 retry全PASS；兩次回滾與既存列不變。全solution build/test 3033 PASS、1既有NotExecuted；Python560 PASS＋28 subtests。Fresh Roslyn 27 types、7 bindings、445 calls、零差異，僅限宣告靜態邊界。

Root review已通過，本批已提交 `ac0a9cdf137ac886920ac47ef246c91dd24781ee`；下一張校3，正式匯入仍依原裁定維持舊程式及Issue #327追蹤。

completion-receipt 的檔案 hash 對應本批實作提交前封存快照。
