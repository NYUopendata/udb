# 行為證據與歷史缺口

historical_sequence_gap保留：舊squash的27 RED／9 controls僅summary/TRX SHA，原stub snapshot/raw logs缺失，不能證明原test-first完整鏈。

本輪remediation_red_green：隔離copy建立可編譯常數boundary stub，原4測試檔期望不改。build/discovery exit0、test exit1，70/70 assertion RED、0skip；15file snapshot/SHA及TRX逐case留存。這是本輪重建補救，不是歷史實作或原27 RED。回到現行boundary同70tests全GREEN，root親核。

新增SQLguard另有效20/20 assertion RED，build/discovery0/test1，2file snapshot/SHA。初次有5例InlineData int→long? reflection error，不算有效RED；改literal為long後完整重跑並保留失敗記錄。root核可後fill，90cases GREEN；既有RoleTests只接schema/readiness mock，原assertions不改。

C：完整.NET 2173pass／1既有skip（5unique TRX）；Python414pass；runner加入後layout4pass。真Roslyn34types/7bindings/345calls/0errors。原allocator獨立recording ADO probe三例證末key與terminal NOW，沒有修改sameDB验收鏈。
