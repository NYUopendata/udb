# 共用來源學校查詢

2026-10-05核准：匯入保存來源master學校key，SBRD舊新校關聯只屬呈現端。共用契約3.0只移除CURRENT依賴，保留ACTIVE=Y、IS_OLD非Y/null及DISTINCT key/name唯一候選；不同候選拒絕，不取第一筆。

GetUniversityKey保留原SQL四碼匹配（不是統一改exact-ID）；GetUniversityKeyByNormalizedId及既有校務評鑑／研5行為不變。型別、stage職責、pipeline definition/executor與寫入架構不變。常數及active oracle名稱改Source僅為避免誤解，歷史圖與證據不改寫。

37個Command透過LegacyUniversityKeyResolver，另研1／研4直接呼叫：39個已提交入口。學術交流已排除於研究類遷移範圍，其未提交的 AcademicExchange 入口已移除；不計入現行呼叫端。

缺校不是本次統一政策：resolver回空字串，會計交原有row流程；STAT學生與校17多為skip；SIRD/MOE/STUDB多為錯誤；研1/研4保留“-”；研5維持定位錯誤整批零寫入。不同策略全部保留。取消CURRENT只令原先被錯誤排除的有效來源master可解析。

## BDD／驗證範圍

- Given有效非舊master而呈現狀態為Reorganized、Closed或無SBRD，When查來源學校，Then回來源master key，不映到新校。
- Given同碼old及非old兩key，When查詢，Then選非old；Given兩個有效不同候選，Then拒絕。
- Giveninactive或old-only來源，When查詢，Then無結果，交各報表既有missing策略。
- Given短碼、四碼或英數碼，When沿原入口查詢，Then與舊匹配方式相同；exact-ID入口仍不padding。
- Given同資料的獨立oracle，When查詢master，Then與runtime候選一致，SBRD不參與。

Baseline：現行.NET lookup8PASS／Python oracle7PASS。根因是共享查詢與長期oracle將呈現狀態當匯入資格。RED必須在修改runtime前證明取消狀態限制會失敗；SQL fixture再測真Dapper與參數／歧義，正式DB零連線。Lookup-only批次不更動Excel、numeric或target schema；header/totals/derived guardrails為skip，identifier與隔離config guardrails為apply。

## Snapshot oracle 候選比較修正（2026-10-06）

使用者核准 PR #325 剩餘 review 的修正：Python snapshot oracle 對已投影的學校代碼、key、名稱先去除頭尾空白，再以不區分大小寫的比較鍵分組與去重。輸出代碼使用去空白後的大寫值；輸出 key 使用首個等價候選的原始大小寫並去除頭尾空白。不改資料中的內部空白，NULL 與空字串在候選比較時仍不同。只有正規化後完全等價的 key/name 才合併；真正不同的候選仍拒絕，並非衝突時任取第一筆。

本次限定 `acceptance_db/current_university.py`，ACTIVE／IS_OLD 資格、runtime SQL、四碼投影與 exact-ID 方法保持不變。原始 snapshot 保留所有原值。頭尾空白正規化是此次明示的 oracle 規則，不宣稱 SQL Server 原始字串比較本來就忽略前導空白，也不宣稱 Python 大寫轉換涵蓋 SQL collation 的所有 Unicode／重音規則。

測試計畫：先在既有 `test_current_university_reference.py` 重現大小寫、頭尾空白導致假歧義及 key 未 trim，再驗證 code 合併、key/name 等價、回傳原大小寫、真正異鍵／異名拒絕、內部空白與 NULL 不被合併，以及 snapshot 原值不變；既有 inactive／old 與四碼／英數案例繼續通過。
