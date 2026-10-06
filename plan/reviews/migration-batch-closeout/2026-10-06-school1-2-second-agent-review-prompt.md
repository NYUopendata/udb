# 校1-2 shared unpivot 獨立審查

Writer：school_normalization；reviewer：root。範圍限 school worktree 的校1-2、必要共用 Python/JSON schema、對應測試及驗收文件。

審查來源：原件 source-facts.json 的兩個核定 SHA；contract 0.2；既有 Legacy 對應與分類規則；新增 unpivot、固定五欄 reader；未修改業務分類、lookup、Shape 與 SQL writer。

檢查：RED 為 assertion 而非編譯/環境失敗；原件 physical cells 與 missing/blank 保留；manifest/config/source/output hash；每原件列及所有實體格完整分配；CLI 無原始表格數值格式/blank-tail 相容；lookup 前拒絕不合格式；原件獨立預讀 expected 對照兩 JSON、兩輪 SQL、兩 failure/retry；既存資料無變更；全套測試與 fresh Roslyn；封存無憑證。

Root 使用獨立 openpyxl reader，不引用 normalizer 或 writer 的原件 oracle。精確程式變更與文件清單由 scoped staged diff 確認。正式 schema/reference 未驗證；合成參照與 identity overlay 僅限既存隔離庫。保留原有來源字串 trim/NBSP 語意及真實筆數配置 SEQ 的既定偏差。
