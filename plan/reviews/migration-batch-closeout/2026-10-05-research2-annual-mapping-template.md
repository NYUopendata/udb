# 研2逐年度匯入範圍對照

| 項目 | Legacy／既有設計 | 本輪核對 |
| --- | --- | --- |
| 原始資料入口 | `ImportExcel/OpenData/Research/FrmSirdIndustryCooperativeResearchProject.cs` | 沿用研1 `research-industry-cooperative-research-project import`；研2不新增importer |
| 目標表 | `SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT` | 相同raw table；原始一列展開12桶，逐列15欄核對 |
| 年度與金額 | 原年度、代表單位、12個金額 | 各年度各profile獨立JSON及SQL雙輪；既定decimal/rounding規則不變 |
| 學校欄位 | 校碼查key，未找到寫入`-`；raw不存校名 | 沿用既有shared lookup；記錄缺key代碼與原始校名，不補名、不統一跨年名稱 |
| 序號與寫入 | SEQ_RPT業務key、DB identity、固定metadata | 增量、全部既有資料及reference不變、失敗rollback/retry |
| 跨表衍生 | view結合教師數與參照校名 | 本輪不作匯入完成gate；保留原contract與歷史characterization |
| 架構 | 既有七階段與persistence boundary | runtime無變更，沿用既有架構審查；本輪未重掃Roslyn，不宣稱新架構驗證 |

## 已知界線

- 正規化副本依既有strip／文字轉換比較16欄，不宣稱XLSX儲存型別或bytes相同；原件SHA保持不變。
- 最新113高教1R10在112離線名冊缺key，維持已核准`-`規則；正式reference仍NOT_RUN。
- 逐年原件匯入完成不代表正式DB資料已發布，也不代表跨表view所有年度已驗證。
- 本輪不修改runtime、SQL view、teacher或presentation；未stage、commit、push。既有dirty保留。
