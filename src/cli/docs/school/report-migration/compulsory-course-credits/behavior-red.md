# 校2 行為測試證據

原始 test-first 範圍：32 個 .NET cases。可編譯骨架沒有 NotImplementedException；同一快照 build exit 0、discovery exit 0、全部32個實際執行、assertion failed，無pass/skip/abort。root於2026-10-05核對current source與8檔SHA、TRX逐case後才批准fill。最早錯用sln路徑及missing namespace的compile failure保留為歷史log，不計RED。

獨立原件XML oracle另有2個Python cases：py_compile exit0、discovery2、兩assertion failed，root審查後fill再GREEN。

其餘12個.NET guard cases及normalizer 6個Python cases為填充後regression，不冒充原先test-first證據。32個原始.NET assertions維持原義；格式整理不改語意。

完整stub、tests、SHA、commands、原始stdout/stderr、TRX/JUnit見 evidence封存檔的 red/、oracle-red/、regression-green/ 與 python-final.xml。
