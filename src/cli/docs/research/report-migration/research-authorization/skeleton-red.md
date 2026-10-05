# 研3骨架與有效RED

2026-10-05。root Gate1准鎖candidate1.0後建立骨架；ReadSource/Validate/Rules/Shape/Prepare/Commit/Project全部stub，query/JSON/SQL/DataTable/Command亦stub。只有models、per-import diagnostic保存及Seed wiring完成。未填業務。鎖定來源與測試SHA見skeleton-lock.json。

- Build：build skill collect／execute，以/tmp/research3-build-catalog.json的research3 test project為target，status success；/tmp/research3-build-collect.json、/tmp/research3-skeleton-build.json。unused skeleton參數及nullable測試warnings如實保留，無compile error。
- 最终RED：test skill run --type dotnet --project src/cli/tests/IPWeb.ResearchImport.ResearchAuthorization.Tests/IPWeb.ResearchImport.ResearchAuthorization.Tests.csproj，state-root=/tmp/research3-red-final-state，log=/tmp/research3-red-final.log。89項實際執行，87 FAIL、2常數/Seed介面控制PASS、0skip；內部dotnet exit1/primary_verification failed（wrapper exit0不是GREEN）。
- 失敗原因：數值/lookup/shape直接遇research3 skeleton NotImplementedException；public invalid-count診斷測試預期InvalidCount與file/row/column/raw，實際為ReadSource stage stub錯誤；source安全/JSON碰撞亦以特定code斷言，不用任意失敗充當功能完成。最初85項79FAIL/6PASS包含4弱碰撞断言，已補code斷言及command guards後重跑，最終以上述89項為準。
- 數值RED包括numeric 1.0000000000000001、負尾小數、Int32兩側超界、1e±99；合法numeric1.0/1e2與文字拒絕分流；structured public JSON驗raw whitespace及一基欄序；後列拒絕整批無write與跨次錯誤隔離。
- 研7控制：test skill Cooperative.Tests，/tmp/research3-control.log，79PASS/0FAIL/0skip。研7runtime及已提交文件未改。
- Roslyn：reproduce/collect.py依三project真MSBuild Compile/ReferencePath/Analyzer/defines/lang生成/tmp/research3-skeleton-inputs；ExecutionScanner輸出/tmp/research3-skeleton-roslyn.json。architecture.py skeleton比對獨立Expected：31types/7bindings/36calls/0semantic/0drift，skeleton-graph.json保留facts。

Expected由鎖定contract產生，skeleton實際接線與唯一TrackedPipelineExecutor/Definition一致。待root Gate2審核Expected才開始填充。
