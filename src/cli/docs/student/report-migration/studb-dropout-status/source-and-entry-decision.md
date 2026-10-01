# 退學來源與雙入口釐清

2026-10-01；source decision pending，尚未建立退學runtime或將此scope標CLI_DONE。

真實「退學(全)」633列、13欄，113 total追蹤114第一學期；但總人數literalheader是「113學年度至學期底總休學人數」。目前只證明sheet名稱與header矛盾，沒有額外官方文字證明是否誤植；不能自行將詞改為退學就宣稱已確認來源。已詢問使用者採認sheet為退學或暫緩。原表頭/來源hash完整保存source-facts。

| 入口 | 實際行為 | 判定 |
| --- | --- | --- |
| FrmStudbFllowUpOfDropOutStudent | strict8counts、HEIP學位名稱lookup、YEAR、STUDB、production17欄 | 可承接完整source的候選canonical遷移；await來源語意确认 |
| FrmStudbChineseDegreeDropOutStatus | Initial未實作會throw且被ProcessSummary吞掉；Execute寫ACADEMIC_YEAR而DataTable只有YEAR；只有4counts但production8counts皆NOT NULL；學制代碼直取、未做HEIP name lookup | 不是可直接宣稱duplicate的UIalias；舊入口本身不可成功執行。已詢問是否由完整canonical路徑取代，或保留獨立待辦。 |

後者沒有現行來源「學制代碼」欄位，也沒有缺的四項可補值依據。保留broken output或自補0都不是忠實正確搬移；若保留獨立profile，必須先有正式來源／欄位政策／設計review。序號沿休學既有SEQ_RPTport的修正可重用，但不以同表為理由抹去兩路徑差異。

前批休學完整SOP commit d04b43c31、handoff0fbcdd5ef；本文件僅完成read-only來源與入口釐清。兩個userasync問題保持pending，不將無回覆當成採認。

## 使用者裁定已收到

2026-10-01：採認為退學、表頭誤植；以完整退學遷移承接，舊入口列被取代。source-facts保存原表頭與兩個裁定，不把來源original值改寫。Normalization只把總欄canonical名修為退學，原633×13cells保持，YEAR113metadata。FrmStudbChineseDegreeDropOutStatus列SUPERSEDED_BY_CANONICAL_DROPOUT，不複製broken4counts／ACADEMIC_YEAR／Initial。可繼續完整canonical八項SOP；前面的pending為裁定前歷史。
