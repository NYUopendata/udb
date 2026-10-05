# 研3 provenance amendment 複審

2026-10-05，root 判定 1.0.1 amendment PASS，准於原隔離庫空表／SEQ0 狀態繼續驗收，不重新 bootstrap。

root 自行以 ZIP/XML 讀取兩個 original 與 normalized，合計1375格座標及 raw 完全一致；只有高教434格 numeric→inlineString。SameRawCells 僅允許此單向承載，原文字轉 numeric 仍拒絕；Rules 保持使用原始型別與 raw。合法 numeric 1.0 承載可通過，原始微小小數承載仍回 InvalidCount 與原始座標，不存在把錯誤值轉零的放寬。

新增3例有效 RED（89 pass／3 fail）後92全 GREEN。root 核對 Expected JSON 只有 contractVersion／contractSha256 兩欄變動，types／bindings／edges 均不變，沒有以實作改寫預期架構。歷史 baseline 已保留。

Contract SHA `32b6382b5434f7bf65d6e3feae734f0e26936d8232cb6bf28b9248dbca53b657`；Expected SHA `f0730bee7914bae41c22b1c779459eef814811ef3961373d17877cbc2125bd81`。Fresh `observed-graph-amended2.json`：31 types／7 bindings／326 calls／0 semantic／0 drift。前次 amended graph 的4個semantic errors與編譯失敗紀錄保留為失敗證據，不算通過。

需以新執行目錄完成兩輪不重設、負向、rollback／retry及本次修改後完整 GREEN，才可結案。
