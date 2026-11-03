# 教職類交接入口

進度權威：[inventory.json](inventory.json)；可讀順序：[teacher-migration-checklist.md](teacher-migration-checklist.md)。

**最新收尾（2026-11-02）：教20-1已依「保持原字」完成Unicode raw隔離驗收。** 25,953原列→四助教完整排除／56,804候選，空庫兩輪與正式快照保全56,792＋72新增通過；原字8與舊字8並存不改寫、負例／真SQL rollback/retry通過。本批實作與證據一併提交，識別見git log及最終回報。[教20-1交接](teacher-actual-more-than-basic-hours/handoff.md)為接續入口。

教21實作 `a64157369` 與交接 `ce81035ad` 已透過 `e72108e3d` 合併至教師分支，保留教20／教21兩個入口與各自盤點。最新主線整合與回歸結果見[整合驗證紀錄](integration-20261102.md)。教20／教21正式Unicode schema、既存字形策略、完整衍生view、正式匯入及發布仍另案；教20-2及教21-2共用各自raw，不另造importer。

教1-5已依使用者「以整合數據為基準」裁定，完成114來源範圍的正式參照快照驗收並提交 `4b06983a5`。[教1-5交接](teacher-prepared-degree/handoff.md)、[驗收紀錄](teacher-prepared-degree/formal-acceptance-2026-10-07.json)。

教1-2、教1-3、教1-4的既有隔離驗收與提交分別為 `3c7c305ffa`／`43f889baf4`／`14933cc53b`；[教1-2驗證進度](teacher-integration/verification-progress.json)、[教1-3驗收](teacher-prepared-total/isolated-acceptance.json)、[教1-4驗收](teacher-prepared-age/isolated-acceptance.json)。

其餘表冊進度按逐項清單及各自驗收判定，不以本入口較早段落當作最新完成數。正式資料庫僅唯讀擷取及比對，未執行正式匯入或發布。共源表冊不另造重複raw importer。
