# 校7 Behavior RED

Root核准初次74.NET＋6Python assertion RED；build/discovery exit0，test exit1；全部實際執行，零pass/skip/abort，未使用NotImplementedException。11個stub/test檔SHA及實體snapshot、逐case IDs/messages、完整logs/exits/TRX/JUnit見封存 `red-review.json`、`red-snapshot/`、`red-commands.txt`、`red/`、`python-red.xml`。root逐case核對與snapshot/current SHA一致後授權fill。

.NET規則對照：Every_item_mapping六項與Physical_item_order；Duplicate_school_rows_each_year及Same_school_different_county無合併；Source_path最後命中；Int32_bounds/Invalid_count實際驗AREA括號/千分位/.0/符號/decimal10,2邊界；Year_uses_integer獨立YEAR語意；Missing/Heterogeneous/Empty/Header/Blank_tail完整profile與physical終止；Subtotal_not_required忽略小計；Read_PadLeft/County_unicode驗兩query呼叫、Unicode Nd、noTrim/null/no reportmaster；First_sheet/Per_item/Named_sheet/Invalid_source/Numeric驗來源與clock；Shape/Prepare/Table/Schema/Sql/Commit/Importer驗14欄、nullable/precision、atomic writer與七stage。

normalizer六case驗bytecopy、manifest及拒絕覆寫/symlink。既有query本身重用未修改，不宣稱新query RED；真query於D/E重新驗。

獨立oracle另增量18Python assertion RED，discovery0/test1，0error/skip；2檔實體snapshot與SHA見oracle-red-snapshot／oracle-red-sha.json，逐case oracle-red.xml。Root核准後才填充。涵physical/Unicode county、六mapping順序、Int32四styles、YEAR拒decimal/thousands、county missing/noTrim及欄值比對。

GREEN：74.NET、24Python(slice normalizer+oracle)全部pass。C排版token等價後完整solution2153pass/1既有skip，5份獨立TRX。Python全suite初413pass/1新tool layout白名單失敗，補清單後該檔4/4 pass；完整集合414 cases已通過，保留首次失敗，未宣稱第二次fullsuite。真Roslyn slice30types/7bindings/288calls/0error，不修改Expected消除偏移。
