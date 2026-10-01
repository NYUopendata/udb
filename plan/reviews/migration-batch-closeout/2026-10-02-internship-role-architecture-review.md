# Internship：獨立 implementation architecture gate

日期：2026-10-02。範圍：Institution／Situation runtime、contracts 與 fresh Roslyn reachable calls／construction。依 shared SOP／migration-batch-closeout 僅審查；未修改 runtime、未 mutation／reset DB。

## Findings／verdict

**PASS：無阻擋 architecture finding，可續完整 green 與 after acceptance。** 此為填充後架構 gate，不是本批 final closeout。Formal reference NOT_RUN。

## 職責與能力核對

兩報表仍由既有泛型 Seed 七階段及既有 interface 統一編排，沒有 importer 自行執行替代流程、新 engine 或 public business helper。Apply 保留來源列粒度，以具名 metrics 與原來源 context 建立 RuledRow；未建 target parent／child。School／education lookup 是 Effect 能力。Institution 原 institution count → insurance／salary counts 次序不變；Situation 原十 counts → 五 hours 次序不變。ReadRaw required-cell、lookup、numeric、Id 的優先次序及 row／field error mapping 受原設計約束。

Deterministic Id 屬已批准的來源業務識別：原 trimmed source name 參與 SHA，並在全部 numeric 成功後建立；不是 DB key／placeholder。Shape Institution 建一 parent＋八 source-major equity rows；Situation 建一 parent＋十 gender stats＋五 hours，原 tokens／順序／zero 保留。Flat children 以 ParentIndex 建立關聯。Institution 唯一 DepartmentName FormKC 在 Shape；RuledRow／Id hash input 不 normalize，Situation 與其他字串不 normalize。

Prepare 只將已展平的 parent／children 轉成 technical write plan，按 ParentIndex 取得 business parent Id，配置本次 RptSeq／audit defaults；無 SelectMany 展列、numeric parse 或 query。Trace Apply output／Shape input 為 source grain；Shape output／Prepare input 為所有 target collections，屬明載 trace 變更。

Numeric parser 方法已收進各 Apply private，原五來源辨識 regex／trim／stable-token 能力不變。共用 HeaderMap 有 reader 結構辨識與 Validate 兩 consumers，純 header mapping 保留有必要性，不是 numeric／query 旁路。Hours 仍 Number＋comma removal、nonnegative、round2 AwayFromZero；只有已批准的 round 後 decimal(10,2) 容量 guard，以原 row／field InvalidTotalHour 回報。

## Query／persistence 邊界

既有 IEduSystemResolver 的兩報表 consumer 保留。新 report-owned readonly Query DTO 隔離 Queries 對 Student ResolvedEduSystem 的反向依賴；resolver trim DTO 並映射 structured lookup issues。已對照 HEAD 的 original literal：SYSDET name-only TOP1、aliases、ORDER BY SYSTEM_DET_KEY、無 ACTIVE、原 Name parameter Trim 均保持；沒有 code fallback、額外排序／filter／connection 策略。Situation 捕捉既有 Institution resolver exception 並轉自己 issue，保留 OOM 不吞與原失敗語意。

五個 RptSeq offset 僅加 checked，原 MAX SQL、Bulk 順序與共同 transaction／Commit 保持。Institution 兩 DataTable、Situation 三 DataTable 全部完成 materialization 後才執行第一個 Bulk，避免 deferred 後 collection 的 overflow 在已發出 Bulk 後才發現。未引入 SEQ_RPT，SYS_SEQ 不新增使用。DataTables／五 DDL／model 與 Seed engine 未改。

## 證據

實讀 `/tmp/student-internship-role-20261002/{before,after}-execution.json` 及 role-facts：三 compilations 0 errors、26 pipelines／182 bindings；wrapper 6→4、Pure Rules query 0、Shape value-parser call 0。After raw SHA256：`2d5a10f4ece2ca50df24e2267af47ef3816697394b1784e80748ba50f135ce67`，與 facts pin 一致。兩 Apply reachable construction 是 RuledRow／business result／issue，兩 Shape construction 是 target parent／flat children，兩 Prepare construction 是 technical plan；Shape／Prepare 無 query capability。限定 accounting control 的 types／methods／calls／bindings 排序後 before／after 相同，且 runtime diff 未涉及 accounting／reader／engine。

正式 compiled red 96 件（25 assertion failures／71 controls）及 focused unit84／functional12、必要 root build0 warning／error 為此 gate 的測試證據；不以工具編譯失敗充作 red。独立九 Python adversarial cases及新版完整 before oracle PASS另記 oracle review。

## 尚待完成

本輪沒有簽 full CLI／full Python／after two-round DB 或負向驗收。續依 SOP 完成全綠、四 profile before／after source-derived whole-plan（唯一明示 NFKC 例外）、五表兩輪全欄／schema／Id／parent links、actual second／third Bulk joint rollback、missing school／system fail-stop、完整 snapshot／SYS_SEQ unchanged 與 reference restore，再交 staged independent final review。正式 reference 缺漏不可用 source-derived fixture 升格。
