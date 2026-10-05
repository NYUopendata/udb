# 共用來源學校查詢

2026-10-05核准：匯入保存來源master學校key，SBRD舊新校關聯只屬呈現端。共用契約3.0只移除CURRENT依賴，保留ACTIVE=Y、IS_OLD非Y/null及DISTINCT key/name唯一候選；不同候選拒絕，不取第一筆。

GetUniversityKey保留原SQL四碼匹配（不是統一改exact-ID）；GetUniversityKeyByNormalizedId及既有校務評鑑／研5行為不變。型別、stage職責、pipeline definition/executor與寫入架構不變。常數及active oracle名稱改Source僅為避免誤解，歷史圖與證據不改寫。

37個Command透過LegacyUniversityKeyResolver，另研1／研4直接呼叫：39個已提交入口。AcademicExchange為第40個既有未提交使用者成果，自然使用同一服務，但不納入本批檔案或宣稱完成。

缺校不是本次統一政策：resolver回空字串，會計交原有row流程；STAT學生與校17多為skip；SIRD/MOE/STUDB多為錯誤；研1/研4保留“-”；研5維持定位錯誤整批零寫入。不同策略全部保留。取消CURRENT只令原先被錯誤排除的有效來源master可解析。

## BDD／驗證範圍

- Given有效非舊master而呈現狀態為Reorganized、Closed或無SBRD，When查來源學校，Then回來源master key，不映到新校。
- Given同碼old及非old兩key，When查詢，Then選非old；Given兩個有效不同候選，Then拒絕。
- Giveninactive或old-only來源，When查詢，Then無結果，交各報表既有missing策略。
- Given短碼、四碼或英數碼，When沿原入口查詢，Then與舊匹配方式相同；exact-ID入口仍不padding。
- Given同資料的獨立oracle，When查詢master，Then與runtime候選一致，SBRD不參與。

Baseline：現行.NET lookup8PASS／Python oracle7PASS。根因是共享查詢與長期oracle將呈現狀態當匯入資格。RED必須在修改runtime前證明取消狀態限制會失敗；SQL fixture再測真Dapper與參數／歧義，正式DB零連線。Lookup-only批次不更動Excel、numeric或target schema；header/totals/derived guardrails為skip，identifier與隔離config guardrails為apply。
