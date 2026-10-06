# 校17共用前置與固定CLI驗收

核准範圍為既有七份原件各自追加；不合併為最新dataset。三個原始多層表頭profile及四個原已平面profile均經共用JSON＋Python，再由CLI讀取固定9個文字欄及必要manifest。舊bare-file、byte-copy manifest、原表猜表頭與course-network fallback已移除。

來源資料列746（raw444＋flat302），保留596；148個其他學校類別列及2個核准問題列明示排除。選定工作表共13,754個實體格完整記錄原解碼值、XML型別、cache、formula／attributes、style及format、座標與唯一去向；其他工作表明列scopeExcluded。原件與JSON不把1195換成1085，不為停辦空白或全0／#DIV0列補0。比例以原cache文字進CLI，沿用乘100後2dp AwayFromZero的業務表示轉換。

| Profile | 原資料列 | 保留主表列／每輪 | 明細列／每輪 |
| --- | ---: | ---: | ---: |
| technical_raw | 148 | 147 | 588 |
| higher_raw_113_2 | 148 | 74 | 296 |
| higher_raw_114_1 | 148 | 73 | 292 |
| technical_base | 147 | 147 | 588 |
| technical_correction | 8 | 8 | 32 |
| higher_113_2 | 74 | 74 | 296 |
| higher_114_1 | 73 | 73 | 292 |

來源、工作表及SHA沿用[source facts](../source-audit-2026-10-06.json)。正式流程為 `tools/excel/normalize_excel.py --source <原件> --config config/school-normalization.headers.json --out <輸出目錄>`，再執行 `teacher-teaching-ratio import --file <平面檔> --manifest <manifest> --target json|mssql`。完整欄位與對帳規則見[契約](contract.md)。

最終回歸：3,425項.NET通過、1項既有未執行；Python701項＋28 subtests通過，另3個原件loss controls核丟列、重列及同總和換值。新契約RED為25個CLI assertion及16個Python assertion，另1個既有投影控制通過；排除列完整原值綁定及百分比格式追溯各另補2個、3個有效RED。最終Roslyn46types／7bindings／681calls，errors=[]。SQL前以架構及runtime／assembly SHA gate阻止漂移。

原件oracle直接以獨立OOXML讀取七份原Excel，核完整原格、每原列去向及固定輸出；業務expected直接由原件9值推導JSON11／9與SQL12／10欄，沒有以轉置結果生成expected。每profile完整JSONbefore／after，兩輪雙表追加、明細表最後一列CHECK造成真正雙表回滾與重試。

隔離庫為127.0.0.1:14384／IPWEB_SCHOOL17_FLATTEN_20261006；完整歷史1,789／7,153列及SEQ0保留。identity歷史2,385／9,537與初次live3,312／10,245不同，原因UNKNOWN；保留首FAIL及全狀態，第二次只讀確認完全相同後採live基線，未reset／reseed。初baseline harness的float與Decimal表示比較誤判也保留，改用Decimal重核完整歷史列相同。

正式資料庫未連線；identity(1,1)、reference與schema限既有離線overlay。非identity目標不支援；失敗identity空號保留。校3正式相容性Issue327仍另列pending。

驗收結果：7個JSON完整before／after相同；21個成功批次及7個lateCHECK回滾均通過，既存兩表資料、reference／schema／SEQ不變。最終兩表3,577／14,305列，identity5,696／19,781。root獨立原件、全SHA及雙表逐欄核對通過。完整記錄見[完成receipt](completion-receipt.json)與[封存清單](evidence-archive.json)，本批待提交。

初Python RED未先單獨compile／discovery，已保留並另執行compile→discovery→相同測試有效RED；不冒稱初次流程完整。首次GREEN揭露schema舊欄位缺宣告、既有raw／byte-copy fixture與新契約不合、缺manifest在ReadSource前失敗無trace，皆保留首次失敗並如實適配既有測試。新26項測試未改；補充RED各自保留前實作快照。格式追溯補正前的normalize／fullsuite留在pre-format證據，最終驗收綁normalized-final與final-code。

實作已提交 `6a293d6f7d2e7c2b59e6c5be3b1aee2e25d967f7`。completion receipt 與封存雜湊代表實作提交前的驗收快照；本次僅回填實際 commit，未改動驗收程式與結果。
