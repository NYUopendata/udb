# 校4 0.1.1 診斷修訂

root於2026-10-05核准以本slice optional Issues欄傳遞warning，Graph types/bindings不變，Expected僅更新contractVersion/contractSha256。原0.1.0契約與Expected封存在`warnings-red/`。

`WarningSchoolNameMismatch`依legacy `UniversityMtlService.GetCurrentUniversityList`，從SBRD_UNIVERSITY_MTL取active Y、state Current（忽略大小寫、不得Trim）、UNIVERSITY_TYPE精確Reg/Rel/Tech的首筆matching ID名稱。不用shared key lookup名稱取代。`WarningMixedPeriod`診斷多報期，但全部targets仍使用第一保留列報期。兩warning均不改Success、不排除資料。

新增4個assertion RED經root核對build0、discovery、TRX及snapshot SHA後才fill。後續exact-ID校正新增3個assertion RED亦由root核准；SQL以BIN2+Unicode長度確保C# ordinal ID、不誤收大小寫／全形／尾空白差異，current-state用完整.NET whitespace表Trim。join自身維持原資料庫collation、IS_OLD遵循legacy SQL CASE比對語意。現有query字串assert更新為含BIN2的較強predicate，未降低期待。

SQL實作與真SQL驗收限定MSSQL2022；正式資料庫能力與schema尚未查驗。名稱診斷不Trim；只有current eligibility STATE使用Trim，兩authority不同。

真SQL的U202F案例先失敗，root核准TRIM輸入明加BIN2再修正；失敗probe、rawhex、舊runtime SHA与同庫修正後17case結果保留，沒有重置references或target。
