# Thesis：獨立 contract／QA design review

日期：2026-10-02。範圍：student-sird-graudated-master-and-doctorate-thesis.contract.yaml 1.1.0、narrative、thesis/contract-qa.md／README／source-manifests、現有 stages／parser／resolver／SQL adapter、legacy Form 與 16／7 欄 DDL。只 review，不改 runtime／tests、不執行 DB mutation。

## Verdict

**PASS — contract／QA design gate，可進正式成功編譯 red，再填充實作。** 補充 controls、兩表 materialization boundary 及 subtotal 非 blocking 說明已落契約／narrative／QA；沒有未解決的設計 blocker。本結果不是 architecture 或 final acceptance PASS。

## 初次 review 要求（已補充）

最小型別演化與職責修正方案合理；下列正式 red 前明確 QA／technical materialization guard 已補充到 packet。

- 兩個不同 school／department、13 metrics 各不同且含零，逐項核 source-major DataType／DataItem／Value／ParentIndex，Prepare 兩集合相同 cardinality，SQL 原 master→13details interleaved keys 及父子 links exact。不能只驗 count 或單一 parent。Trace 應明示 Apply source count、Shape／Prepare master+detail count。
- 三個 percentage 欄各驗 fraction、含 `%`、scientific、blank0、>100 合法；非百分比同樣保持 decimal 而非 Int32。SQL10,3 原 round3 後 Max=9999999.999，9999999.9994 合法、.9995 跨界；decimal percent 乘100溢位需晚列／第13欄 original row／field InvalidMetricValue、零 Prepare／Commit。負值／bad token 與既有 school／system／required／numeric 優先順序 controls。
- 原 name-first SQL 與同 connection 必須保留：name 成功時 contradictory code 不生效、blank name key 才 fallback、blank code略過、缺 name/code NotFound、name SQL error 不改成 code fallback、Unavailable／OOM 原行為。不要沿上批 code-first 政策。
- Master／detail 各 late offset overflow 零 Bulk／Commit，以及合法 Int32Max。Technical detail DataTable 可能因 metadata 長度／null 在首 master Bulk 後才 materialization fail；兩 DataTables 應先 Create 完再任何 Bulk，補晚 detail technical invalid 反例，保原 transaction／allocation／SQL。這是已有 persistence guard，不需要新 engine。
- Legacy A1+A2+A3／C1+C2+C3 不等 A 只 Console.WriteLine，仍 Execute；不能新增 subtotal 不等就拒絕匯入的業務政策。

## 已核合理的設計

Rules 每來源一 immutable typed RuledRow、13 named decimal metrics，無 Details／DataType／DataItem target分類；Shape 形成一個 master target（原 Row 移除 Details）與十三 flat detail targets，ParentIndex 是同批 master 零基索引；Batch 兩集合為現有 stage 泛型組合空間。Prepare 只配置各自 local indexes、placeholder／serial／audit並取已存在 master placeholder，不能 SelectMany 再展 business detail。不存在必要的新 framework／public helper。

Report-only parser 收 Apply-private，percentage conversion／round3 沿原規則，只補兩個明示 structured failures：乘100 decimal overflow、round後超 DECIMAL(10,3)。報表 owned readonly QueryDTO → resolver trim／issues，Queries 不引用既有 Student ResolvedEduSystem；原 name-first/code-fallback SQL aliases／filters／ORDER／connection lifetime 保留。HeaderMapBuilder 在 Reader／Validate 共享 structural mapping 有必要性。

Master CollegeName／DepartmentId／DepartmentName／Grouping 為 NVARCHAR，不沿上批 VARCHAR text loss 擴大 NFKC；兩表全 NOT NULL，沒有 nullable model amendment。原 MAX offsets、SEQ_RPT allocation及主明細同 transaction 保留，不能改成不同 slice 的 allocated-key→RptSeq 政策。

獨立重新計算兩 raw／兩 normalized workbook SHA，全部與 manifests 一致。Current HEDB3667／TVEDB949，23／21欄，TVEDB normalized tail blank grouping 為既有宣告 synthetic header；source data 不改。Historical source hash分級保留、正式 reference NOT_RUN 合理。主 agent 保存 before JSON／DB master4616、detail60008／SEQ64624，此處未重播或簽 final acceptance。

## 後續 gates

Focused 複審已核 packet 新增：13互異＋zero／兩 parent exact keys、B/D/H 各格式／>100／round crossing／DecimalMax晚H field error、lookup priority及兩 offset Max／overflow。Contract `materialization_boundary: both_DataTables_complete_before_either_bulk` 與 narrative／QA 一致，detail DataItem 超長反例零 Bulk，加 actual 第二 Bulk CHECK failure 覆核 joint rollback，區分 technical fail-before-write 與真實 transaction rollback。Name missing／blank key 應 fallback code；只有 name SQL error 不 fallback，兩 lookup 皆 missing 才 NotFound，依已核原 SQL 語意。

補充 QA → 正式成功編譯 assertion red（不能拿缺新型別 compile failure 作 red）→ fill → fresh Roslyn／獨立架構 gate → full green／build → 獨立 raw／normalized／wholeplan／schema16/7／兩輪 master9232/detail120016/SEQ129248 與 original parent links → actual 第二 Bulk failure joint rollback／reference missing fail-stop → staged final review。Formal reference 維持 NOT_RUN，正式 SQL 到位後新庫同 source replay。其餘 16 pipeline 並未因設計 review 完成而閉合。
