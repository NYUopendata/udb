# MOE 學17／18／19 contract／QA

本批在 runtime 填充前制定三份1.1.0。只用既有七泛型Seed stages，不新增共用parser、engine、allocator或業務helper。校port保持、school not-found fail；dataSource全路徑判定優先；readers year-only carry-forward／aggregate／spacer／footer政策保持。Rule source-grain typed值，Shape所有2／5／12 target及原順序、零值／固定tokens；Prepare technical。

QA compiled red：三份 Rules 一source→一ruled、原公開parser不存在、ruled禁止target分類欄；Shape2／5／12與source順序／zero／tokens控制，typed值唯讀。學18 decimal round後NT上限9999999999、HOUR99999999.99，超界原row／field診斷；合法邊界／round／blankNULL／negative原診斷control。三SQL晚列 RPT_SEQ溢位無Bulk／Commit，既有MAX transaction與SEQ能力保留。

Architecture gate：fresh Roslyn semantic0errors、學生26/182、會計11control；Apply不建targetrow，Shape不parse／query，Prepare不expand／group／business，parser只private，既有header結構shared必要性有兩consumers。獨立gate之後才fullCLI／Python／build。

完整驗收：三actualrawSHA與舊來源分開；normalizer原cells全欄字面保持、manifest；填充前完整before雙sourceJSON／DBbaseline，填後wholeorderedplan exact、独立source每列2/5/12與count／NT／HOUR、3canonicalDDL／model／DataTable／actualDB全欄13／16／15、同DB兩輪雙來源及SEQ／keys、actualCHECKBulk失敗共同回滾／缺school failstop。fixtures來源衍生，formalNOT_RUN，正式SQL後新庫同source無runtime mock重播。本批3完成後其餘19仍逐項；當前仍22 open。

獨立review補充QA：round邊界NT9999999999.49成功／9999999999.5失敗、HOUR99999999.994成功／99999999.995失敗；late source row zeroWrite，original fields。三SQL合法Int32Max control與後列overflow對照、保留原MAX SQL及transaction。雙來源／雙校school-major全token/count mapping與零值；dataSource優先badrow、missing school優先badnumeric；carry-forward不受aggregate/spacer/footer污染。Current3raw SHA在填充前manifest facts pin，historical lineage不覆寫。

新增schema finding：學17COUNT canonicalDDL與DataTable允許NULL，DataModel原int不符；改infra nullable Int32及DBNull，business counts仍required非負int。先compiled model nullable red，再填。
