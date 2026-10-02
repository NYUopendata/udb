# Registration3：獨立 oracle tool gate

日期：2026-10-02。**PASS；無阻擋工具 finding。** 審查範圍是 readonly `verify-acceptance.py`、source pins、12個 actual .NET decoder probes、8個 Python adversarial tests，以及獨立 before 重播。尚無 after／negative final signoff，未操作 DB。

獨立執行 `python3 -m unittest discover -s src/cli/tests/python -p test_registration_role_acceptance_oracle.py`：8／8 PASS。再執行 `verify-acceptance.py --workdir /tmp/student-registration-role-20261002 --before-only` exit0：系所8023→8005、學制720→720、學校146→146；source lexical、whole plans、DB allFields、before PASS，after NOT_RUN，formalReferences NOT_RUN。

工具從 OpenXML 原始 cell tokens 讀 source／normalized，逐格核 lexical matrix 與 SHA／canonical repository manifest pin；除可搬移 path／生成時間外所有 manifest 欄位必須 exact，不能 self-rehash 改契約。原 published filter、school／period reference、原 2／4 round／nullable blanks，source-derived ordered targets及所有 JSON plan metadata一起核對。Period 依 SQL INT conversion 比 year／semester，沒有額外 ACTIVE filter、first-selection 或排序；duplicate／blank key 拒絕。

兩個 design 階段疑點已關閉：count leading sign 後空白 `+ 1` 拒絕、尾 sign 與原 decimal whole forms 保留；numeric entity decoder 改明確 integer/scalar 規則，NUL／C1 不依 Python HTML5 寬容 replacement，surrogate/out-of-range保持 literal，supplementary支援。12個 .NET WebUtility／HttpUtility actual probes一致，8 tests包含普通／特殊 entity、raw與converted UTF-16 FEATURES容量、round carry、missing/duplicate period、fieldset／value錯誤、pin drift與每phase三 mandatory probes缺任一失敗。

All DB rows 要求 exact column set＋每欄 expected，不用存在才比、總筆數／sum shortcut或 text tolerance；TRX_DATE只允格式與其 audit時間差。Source-derived ordered businesskeys／local JSON index／after RPT_SEQ=global allocatedkey−1 分開；兩round依原 profile order建全 expected，SEQ_RPT值 exact。Actual schema 對 production DDL SQLtype／bytes／precision／scale／null／column order，再對 model／DataTable CLR與nullable及字串length；三 probes mandatory。Before唯一 System model foreigncount nonnullable 已知缺陷明確驗 false 後以預期DDL補正比較；after沒有此豁免。

限制：這次 before-only PASS 不驗 after資料或 actual rollback；完整 source沒 numeric entity（因此特殊decode由 synthetic tests/probe支撐），真實5相容字形無損所以不NFKC。Formal references未提供。後續 final須 live／saved三表三schema完整sequence snapshots、actual Bulk／duplicate period negative與reference restore；不能只依本工具 NOW_VALUE assertion宣稱完整 sequence inventory rollback。
