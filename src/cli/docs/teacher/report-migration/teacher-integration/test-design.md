# 教職整合明細 QA 與預期架構

狀態：正式 contract v1.0.5，root最終PASS_WITH_DISCLOSED_LIMITS，本地commit `3c7c305ffa`。CLI_DONE（隔離），formal reference未驗；10例歷史RED stub缺口及已審補救見red-remediation-evidence.json，不追認原test-first時序。

## 預期結構

```text
CLI command → Importer → Seed definition / executor
  shared ImportRequest / AccountingSeedPipelineContext / AccountingSeedStageExecution / AccountingSeedErrorMapper
  ReadSource(effect): manifest absolute-path 三方 hash → 新 output 路徑檢查 → report-specific OpenXML reader → workbook readonly DTO + query snapshots
  Validate(pure): normalized 17-column structural checks
  Rules(pure): source-detail business payload + legacy mappings + approved ranks
  Shape(pure): 1:1 SQL business projection
  Prepare(pure): placeholders / audit defaults / provider plan
  Commit(effect): persistence port → JSON | MSSQL transaction + SEQ_RPT + bulk
  Project(pure): outcome / traces
```

無shared engine修改、無public business helper，QueryService/Dapper不進Rules。Source DTO、business payload、SQL model分開；Shape保留合法1:1投影，不能為製造展開而增加列。

## Business GWT／observable cases

| ID | Given / When | Then |
| --- | --- | --- |
| T01 | 有效來源17欄匯入 | 單列22欄完整mapping，來源順序保留，ACTIVE=N |
| T02 | 副教授／助理教授／講師來源 | 新列rank分別AP／Asst Prof／Instructor |
| T03 | unknown中文或英文rank | 保持legacy空字串，不新增alias |
| T04 | COUNT=-1、+2、空白、文字、Int32上下界及溢位 | signed valid保持；parse failure及溢位0 |
| T05 | 已知10種age及unknown | exactdictionary／0 |
| T06 | 5種education及unknown | D/M/B/B1/O／empty |
| T07 | 5種teacher kind及unknown | Normal/Technical/TechnicalTeacher/Project/Other／empty |
| T08 | 任別、性別、編制已知與unknown | legacy mapping／passthrough／None，不擅加skip |
| T09 | Year非digits／超Int32／0 | 前二失敗，0有效；Period使用原year文字與semester1 |
| T10 | school非current或is_old=Y但ACTIVE=Y參照 | 共用Current query不回傳；記錄與legacy current:false不同 |
| T11a | 同碼school query多筆不同key | 共用QuerySingleOrDefault失敗，不能改first |
| T11b | 重複year/semester period參照 | 保留PERIOD_KEY排序後first，不新增唯一性限制 |
| T12 | 缺school／period | business保留null；不得skip或伪造key，MSSQL boundary整批失敗 |
| T13 | first physical Blank source row後還有資料 | 依legacy停止；explicit empty string、whitespace、formula-empty與metadata-prefix文字不得當作Blank吞掉 |
| T14 | DepartmentId空白／四碼不足或1R字母school | N/A／PadLeft保持字母，不數字化或截斷 |
| T15 | 已核對manifest sourcePath混合tokens／無token／僅parent含統計處 | 原last-match precedence／空DATA_SOURCE／STAT；normalized basename與目錄不能改結果 |
| T16 | manifest缺失／原source缺失／source hash錯／output hash錯 | 在reference IO之前失敗，無寫入，不允許任意metadata路徑替代 |
| T17 | JSON output為既有file、directory、link／commit前被他人建立 | ReadSource拒絕既有路徑；provider CreateNew原子拒絕競態，原內容不變，不cleanup別人檔案 |
| T18 | manifest sourcePath為可讀relative path | provenance fail，不使用cwd推定來源authority |
| T19 | normalized row超過17欄 | reader保留尾欄，Validate InvalidRowWidth；缺欄pad，不能裁切 |
| T20 | current culture使用非西曆／不同日期分隔符 | JSON/MSSQL TRX_DATE都使用InvariantCulture的19字ASCII年月日時分秒 |
| T21 | SYS_B_PERIOD YEAR／SEMESTER原INT欄 | query明確轉varchar(11)，Dapper可建string record，negative／Int32上界字串亦不裁切；排序及first不變 |

## 技術守則

- canonicalization單元分別覆蓋三項approved English code；不宣稱來源reader接受它們。
- ReadSource snapshot提前，lookup IO／malformedheader同時存在時優先序與legacy不同，以contract明示assert；不是捏造完全等價。
- Normalization exact17表頭，全部資料cells保持；source檔案不可改寫。
- JSON default須output；dry-run+MSSQL在source/DB讀取前拒絕。單provider只commit一次。
- Schema type/length/nullability/order22欄；NULL不可藉JSON忽略規則掩蓋SQL限制。
- Identity用不同seed/increment，businessSEQ另起點；不reset第二輪，舊列exact，failedbulk rows+SEQrollback，identitygap不判失敗。
- View固定Full filter與既有group semantics，canonicalrank進入正確男女桶，既有rows仍不變；不做ACTIVE發布。
- Roslyn semantic graph檢驗七stage實際definition接線及呼叫、Rules pure不含IO、Commit是唯一writer。

## Guardrails

| Guardrail | 決定與理由 |
| --- | --- |
| materialized header | flat整合來源skip；PART1四層表頭oracle apply，不能以肉眼空白推測 |
| totals/subtotals | apply；教1-2summary只驗算，不另落pseudo rows |
| companion summary | apply；由同批整合raw table view推導，不第二importer |
| identifier/text | apply；字母校碼、四碼PadLeft、varchar中文CP950可表示性逐欄驗 |
| bootstrap precedence | apply；獨立teacher DB／run-dir override，正式DB禁止 |

## Baseline / root cause matrix

| 缺口 | Contract action | Test action |
| --- | --- | --- |
| 無teacher整合CLI | 七stage與22欄mapping | T01與command red |
| importer職級與view不同 | user核准本batch canonicalization | T02/T03及view bucket parity |
| 共用Current query不同legacy | 採使用者統一服務決定，明示差異、不建歷史旁路 | T10/T11a/T11b/T12 |
| 過時identity推導 | DBidentity與業務SEQ獨立 | 兩輪／failedbulk rollback |

首次baseline需以新CLI不支援command的實際結果保存；red必須是compiled behavior assertion failure，不把missing type compiler error當正式red。review核准後才能以最小骨架提供public seam，再對未實作behavior跑red。

## 已執行 compiled red

- Rules：45 cases，stub empty result → `Assert.Single` failures。
- Provenance：4 cases，stub `NotImplementedException` 與預期來源錯誤不符。
- Output guard：1 case，output已存在仍讀取非xlsx來源 → 錯誤型別不符。
- JSON provider：1 case，stub `NotImplementedException` 與 CreateNew 預期 IOException 不符。
- Physical blank reader：5 cases，stub `NotImplementedException`。
- 紅燈共56 cases；一次IPAC013 compiler failure已排除，不算behavior red。
- 以上為首輪最小紅燈證據，不代表T01–T17所有變體或長期驗收已完備。
