# 研7 Contract 與 QA 獨立審查

日期：2026-10-05。審查者：root；執行者：research7_migration。

候選1.0.0 SHA-256：`98776e4ff27b6f6c0340454174f40d9411f1122655d8f49c8a8732d43baff9c5`。判定：PASS_WITH_DISCLOSED_LIMITS。可鎖版並建立骨架、有效 RED 及 Expected Graph；填充須待第二關審查。

root 直接核對 Legacy Form、command handler、主 entity、repository、Currency、現有共享 reader/importer/stages、兩表 ERD。另獨立重讀 inventory 的14份原Excel：320列、九欄、111–113年、所有SHA與inventory相同，逐檔六個數值欄合計保存於 `/tmp/research7-root-source-audit.json`。這是來源查核，尚非資料庫驗收。

接受 category2、investment0、識別碼保留 r6 尾2、來源grain與重複、固定113補零、Legacy校群及FirstOrDefault語意。七角色採共享ReadSource/Commit/ProjectResult與研7獨立中間四階段；同表共用既有port、adapter及14/9欄模型，來源、業務與持久化模型保持分離。Expected須納入實際definition、泛型接線與共享節點。

首輪發現已修正：sheet規則改為預設第一張；明示sheet須原檔與正規化同名及九欄驗證。14個鎖定profile只驗首張，不能把此驗收範圍誤稱runtime硬限制。JSON既有spin-out schema字串明示為共用持久化格式版本，並非研6command身份。

本輪自主migration授權下，接受有明示範圍的保護：缺校整批提前拒絕、金額不隱含捨入、非零第三小數位或超decimal(15,2)拒絕、含衍生企業檔名拒絕混合分類、非Int32計數歸零與負值保留並產生定位警告。這些限制須有測試，不能宣稱所有可能Legacy輸入完全等價。

ERD的trx_user=Robot為離線目標；identity不同起點/增量與CP950仍是明示overlay。正式schema為NOT_VERIFIED，正式reference為NOT_RUN；不得以離線鎖版消除這些限制。

後續必要證據：新骨架可建置且行為assertion有效RED；研6控制組GREEN與雙向profile拒絕；Expected先鎖再填充；fresh semantic Observed與差異審查；14來源不重設兩輪逐欄/筆數/合計；既有category1與reference/SYS_SEQ不變；真實從表失敗引發兩表rollback並可retry；warning跨晚期失敗保留。
