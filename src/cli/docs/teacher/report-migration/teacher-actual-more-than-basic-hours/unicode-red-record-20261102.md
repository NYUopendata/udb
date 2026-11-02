# 教20-1 Unicode 追加 Behavior RED

狀態：**RED 候選，等待主 agent 核對；未 fill Unicode guard。** 本次在 2026-11-02「保持原字」修訂之後新增測試，不回填 10 月原 Gate 2。契約與預期見[設計變更](unicode-design-change-20261102.md)。

## 鎖定快照與執行

可編譯 stub 只新增 metadata record、gateway 讀取邊界（回傳null）及相容判斷邊界（暫回true）；原 Commit 尚未呼叫 guard。既有資料規則及實作未改，以新增測試證明缺少的 Unicode 保護行為。

[完整機器結果與逐case](evidence/unicode-red-20261102/summary.json)、[TRX](evidence/unicode-red-20261102/unicode.trx)、[discovery](evidence/unicode-red-20261102/discovery.stdout.log)及同目錄 build/test stdout／stderr／command／exit 均保留。兩份原始 `.cs` 快照亦在同目錄；執行前後 SHA 一致。重播入口 `oracle/replay_unicode_change.py red` 使用新證據目錄且拒絕覆寫。

| 步驟 | 真實結果 |
| --- | --- |
| build | exit 0，51 warnings、0 errors；既有nullable/analyzer警告保留 |
| discovery | exit 0，精確列出20個theory cases |
| tests | process exit 1；20 executed，15 failed、5 passed，0 skipped/error/abort |

## 逐類失敗原因核對

- 5個schema負案例（varchar、縮短／放長nvarchar、錯collation、缺欄）為 `Assert.Equal` 預期false實際true。現有stub沒有防護，屬契約行為 assertion RED。
- 8個真 Commit 路徑負案例（四種錯schema × 待新增／已完整存在）為 `Assert.Throws` 預期InvalidDataException卻未拋出；兩條情境均缺guard，屬有效行為RED。GREEN時同案例還會核零bulk、零commit與dispose。
- 2個合法schema Commit路徑的順序斷言失敗：`ReadDepartmentStorage` 尚未被呼叫，NSubstitute `CallSequenceNotFoundException` 是預期的互動斷言失敗，非testhost／環境錯誤。
- 5個控制通過：合法schema判斷、原字同鍵忽略／舊字不同鍵新增各一、150單位保留／151拒絕各一。這些為預先明列控制，不冒充新功能RED或unexpected pass。

主 agent核對後才實作 metadata SQL與交易guard，並用同20案例取得GREEN；不能修改測試期望掩蓋偏移。
