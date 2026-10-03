# 研1 架構符合性審查

Contract v1.2.0；狀態：ROOT_REVIEW_PASS_WITH_CONDITIONS。Root 已實讀 command、importer、七階段、contracts、providers 與七個 bindings，允許完整 green；rename 後重新產生 Roslyn。實際證據見 [architecture-facts.json](architecture-facts.json)。後續隔離來源驗收另見 research-1-acceptance.md，不以圖或 build 替代；正式參照尚未驗證。

## 核准預期

```text
Command → Importer → Seed Definition / Executor
  ReadSource [Effect: manifest/source/output hash + readonly query snapshot]
    → Validate [Pure: sixteen-column structure]
    → ApplyBusinessRules [Pure: source grain, signed decimal, readonly snapshot]
    → ShapeTarget [Pure: 1×12 buckets, target amount capacity]
    → PrepareWrite [Effect: clock; full 15-column technical projection]
    → Commit [Effect: report port → JSON / MSSQL]
    → ProjectResult [Pure: outcome and trace projection]
```

## 實際對照

| 項目 | 實際節點與判定 |
| --- | --- |
| Entry | Program→IndustryResearchCommand→IndustryResearchImporter→IndustryResearchSeedPipeline；無替代executor |
| Definition | 七個IndustryResearch stage及相鄰泛型input/output吻合；Seed Execute使用同一Definition |
| Read/query | 唯一GetUniversityKey呼叫在ReadSource；唯讀FrozenDictionary回傳，未用institutional evaluation API |
| Rules | 每來源一business row、12具名metrics；無query、JSON、SQL dependency |
| Shape | 十二桶唯一展開處，含T/N；decimal12容量驗證 |
| Prepare | Contracts內獨立IndustryResearchDataModel，15個欄位名與DB一致；固定audit值及clock一次決定 |
| Provider | 同一write plan；JSON完整序列化、MSSQL只替換SEQ_RPT business key，RPT_SEQ placeholder原樣；context同transaction |
| Output safety | ReadSource拒既有file/dir/link；JSON用CreateNew原子建立，未允許overwrite舊JSON |
| 共用擴充 | normalizer僅增加RESEARCH_PROFILE schema dispatch metadata，演算法與單一入口不變 |

Fresh Roslyn：3 projects、0 semantic errors、1,743 types、4,726 methods、16,816 calls、273 bindings；本slice新增7個bindings。Build skill targeted CLI成功，0 diagnostics。既有其他表册狀態不由這次圖重新簽核。

## 明列差異與限制

- Root核准1.1把query提前ReadSource，lookup錯誤優先於numeric error可能改變；不宣稱legacy異常順序等價。
- Root核准1.2 manifest完整原始path分類及hash前置；source不可讀fail，不fallback。
- Root核准新JSON不可覆蓋既有路徑；原始／normalized／manifest受同一政策保護。
- ERD 缺 identity metadata；明示離線 overlay(101,3) 已建立並驗證，formal metadata/reference 仍 NOT_VERIFIED/NOT_RUN。
- ReadSource必要header防護重覆Validate結構檢查是為阻止無效header触發lookup，不承擔business解析。

## Red 與完整 Green

v1.0 stub red27；v1.1 red26；ReadSource5；persistence4；manifest4fail+5controls；output guard4fail另露出3個InvalidDataException mapping錯誤已修；JSON CreateNew1fail+4controls；normalization schema1fail+1control。

完整 .NET：1,597 passed、1 skipped，TRX 位於 `/tmp/research-1-fullgreen/trx`。略過 `CurrentUniversityLookupSqlTests.Formal_key_and_current_school_boundaries_hold_in_a_rolled_back_transaction`，因未提供 `IPWEB_UNIVERSITY_TEST_CONNECTION`；不計為正式參照驗收。Python 最終 245 passed，事件位於 `/tmp/research-1-inline-blank-fullgreen`。Build 0 diagnostics：`/tmp/build-diagnostics-gjy4u3st.json`。

Root 附條件之驗收證據：已實查 CP950／中文 collation 與全欄中文值；三來源無公式／首 physical-blank 前無 text-only-blank，全部原檔 SHA 與 15 欄值通過比對。SQL 雙輪／rollback／retry PASS。仍不宣稱 normalizer text-blank 與 legacy physical-blank 通用等價；正式 metadata/reference NOT_RUN，最終獨立 review 已 PASS_WITH_DISCLOSED_LIMITS。
