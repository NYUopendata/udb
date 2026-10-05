# 校6功能對照

| Legacy | CLI | 核對範圍 |
| --- | --- | --- |
| 第一sheet／physical cell／YEAR狀態 | ReadSource、Validate、Rules | 指定114平面來源、首blank終止、PadLeft4 |
| YEAR－2／－3／－4欄名 | Rules | 112／111／110寫CURRENT／N1／N2；未知header及missing預設0 |
| decimal與int固定styles | Rules | 7費用AwayFromZero0、3學生數 .0可，source平均不重算 |
| Public key lookup | 既有校5slice query | 無active/nonold/current，first Trim，missing空，順序未定 |
| DataTable、SEQ及bulk | Prepare/Commit | 21欄、7nullable numeric18,0、atomic SEQ＋bulk |
| audit/defaults | ReadSource/Prepare | 每校clock／Robot／Y/N／serial1 |

原例外吞掉改structured error、atomicSEQ、ReadSource materialization及identity離線overlay為核准差異。WinForms UI非CLI範圍，沒有跨表衍生/快取/分頁工作。正式schema/identity/reference、其他來源及部署不在本輪；校17新版SOP補驗留待後續。
