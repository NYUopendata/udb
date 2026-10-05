# 校12學雜費減免人數隔離驗收

核准原件為教育部高教司工作表2的144列、技職司工作表1的146列，皆含113兩學期；各source row依實體欄順序展開五類，HEDB720／TVEDB730。完整original path含高教或技專決定DataSource；教育部只對應legacy未使用YearType，不覆寫為MOE。來源bytecopy不改任何cell；第二張gender／money sheet與merged／formula presentation來源不進runtime。[來源事實](source-facts-2026-10-06.json)、[核准範圍](gate-a-proposal-2026-10-06.md)。

保signedInt32嚴格解析、negative保留、缺類拒絕；raw period distinct及SQL implicit integer lookup、不轉上／下、不補正年度；學校原始字串trim不pad、查詢不加ACTIVE/IS_OLD/CURRENT篩選。刻意差異為完整五類profile、先結構再整本count才readonly lookup、按實際plan配置keys與SEQ+bulk同交易，均於契約先核可。

隔離容器udb-acceptance-school12-20261006／127.0.0.1:14376／IPWEB_SCHOOL12_20261006。146school union、113/1及113/2 master為synthetic；13欄、COUNT唯一nullable、nonidentity、CP950及三欄PK為離線schema，正式metadata／identity／references未驗。

2JSON逐12欄且DB與SEQ不變。兩輪各720+730不清庫，NOW1→1451→2901；各來源以真CHECK拒第二學期，每個整本交易包含兩期，失敗時全部既存列與SEQ不變，移除測試constraint後retry整本成功。6成功SQL批次逐13欄、20個period/kind totals、每輸出row日期clockwindow、batch-local RPT_SEQ0..N−1及global business key連續一致。最終4351列含sentinel／NOW4351。

Sentinel RPT_SEQ999999、key1保留，驗證不以RPT_SEQ做allocator readiness或snapshot集合。before／after schema、三欄PK、CP950、references、全部舊列及原件SHA全保留。Root独立openpyxl oracle未引用worker投影，重驗原件→bytecopy、JSON12／SQL13全部欄、period-kind sums、6批、2真回滾、clock/key、pins及sentinel全部PASS。

新slice有效RED112.NET＋9Python後root准fill；全.NET2307pass／1既有skip，Python435主tests＋28subtests（JUnit463、0failure/error/skip）。初Python exact-tool-inventory fail保留，只追加normalizer清單再GREEN。真Roslyn30types／7bindings／288calls／0errors對lockedExpected。新slice無historical remediation。

[Receipt](acceptance-receipt.json)、[root獨立覆核](root-independent-review.json)、[RED證據](behavior-red.md)、[封存](evidence/manifest.json)。不代表正式匯入、正式reference、其他profile、部署或發布完成。
