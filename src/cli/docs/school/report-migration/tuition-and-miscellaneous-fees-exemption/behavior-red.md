# 校12 test-first 證據

新 slice，沒有 historical remediation。Root Gate A 核可後鎖定契約0.1及Expected，才加入可編譯stub與測試。

- Contract SHA `56aab1961a837d32c04cd53e7195db9030ba36b4664869d9163c45ea6edb6809`。
- Expected SHA `29f6b9679293a92092c40682afb1e04415496d9fe1e4fe2b0e5b54e8084a6f3a`，30types／7bindings。
- RED build0、discovery0、test1；112案例全部失敗：99unit、8functional、5integration；111 xUnit assertions及1 NSubstitute Received assertion，無探索或host錯誤。
- Python discovery0、test1，9case assertion failure、0error／skip。
- `red-snapshot/`16個stub／test原檔，`red-sha.json`逐檔SHA；`gate-b-report.json`完整testId、executionId、案例名稱、failure message、TRX SHA及Python IDs。Root親核snapshot與執行時current全符後放行fill。
- GREEN112 .NET＋9Python全過；原RED保留，不覆寫；只對C#做排版，未修改assertion語意。

案例涵蓋5kind physical順序、signedInt32負值保留及decimal/overflow/blank拒絕、整本count先驗後lookup、raw distinct period/no上下載換/no positiveyear、unfiltered rawschool query、原件path分類、manifest及physical shape、12欄JSON、13欄SQL三PK及CP950、business-key readiness而非MAX(RPT_SEQ)、persisted／allocated invalid hex、末合法allocator key及全materialize才bulk。

完整.NET2307pass／1既有skip。Python初跑既有exact工具inventory缺新normalizer一項：434pass＋28subtests／1fail；只同步`test_tools_layout.py`的工具清單，再跑435主tests＋28subtests（JUnit463、0failure/error/skip）。此inventory修正與原121 RED assertions分開，原失敗log保留。真Roslyn30types／7bindings／288scoped calls／0errors對lockedExpected。

全部原命令、cwd、退出碼、logs、5project獨立TRX及snapshots納入[evidence manifest](evidence/manifest.json)。SQLacceptance與root獨立source oracle另見驗收文件，不能由unit或graph通過替代。
