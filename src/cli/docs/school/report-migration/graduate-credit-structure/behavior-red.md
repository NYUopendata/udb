# 校3 有效RED

填充前建立可編譯DTO/boundary骨架，無NotImplementedException。49個.NET cases全部實際執行且因Assert行為失敗，build exit0、discovery exit0、test exit1，無pass/skip/abort。另normalizer6與獨立原件oracle2個Python cases：py_compile成功、discovery8、8個assertion failures、0error。root核對12份current source SHA及逐case結果後核准fill。

涵蓋十分類、實際NoCenter篩選、一般Total0保留、duplicate保留、YEAR字串、空缺值、AREA配額/filtered ordinal/同列群組、SQL兩段sequence順序、YEAR overlay/schema guard、manifest/source/JSON防護。全數GREEN。

證據封存red/保留原始build/discovery/test stdout/stderr、exit、TRX、stub與test snapshot/SHA及精確命令；python-red/保留compile/discovery/pytest與JUnit。Expected未由Observed反寫。

## 0.2.0 增量 RED

原件高教 J1356 尾數差異保留失敗證據。root 先核定契約修訂，再執行8個新 cases：3個儲存尾數顯示案例與5個超精度／範圍拒絕案例；build exit0、discovery8、TRX8個 assertion Failed，0 error/skip。review.json 四份 current SHA 與 snapshot 經 root 核對後才填充。原49個 .NET assertion 未回寫；GREEN 合計57。全 solution 1761 passed／1 skipped，Python350 passed；新版 Roslyn 28types／7bindings／301calls／0errors。
