# WI-07 可信目錄與設定建立交易

本輪完成 Application 建立用例及實際隔離 SQL Repository。這是設定建立的持久化子成果，WI-07-0006另接上[HTTP Create](create-report-config-api.md)；正式目錄、初始期程建立與學校適用集合交易仍待完成；不把沒有學校任務當成已完成。現有 Get／Close 已能呈現新建立列的已知排序與建立時間。

## 來源與授權

CreateReportConfig 需要精確 `verificationPeriods/{period}` 的建立能力；不是某一設定的讀權或Close權，也不從角色名稱自動取得。School分類拒絕；其他分類仍需完整有效grant。先驗權再查receipt與目錄，錯誤parent、表冊參照、ID、階段或requestId不觸發業務寫入。

IConfigurationCatalog是伺服器可信介面，依期別name與 `reports/{id}` 查詢同一份具revision的選項，明確回傳期別啟用、表冊可選與允許階段。回應須精確綁定請求的期別／表冊；錯綁、缺版本或未知階段當來源異常，查無與不適用另有明確結果。不能由客戶端提交此snapshot、以任意reportId取代查核，或把legacy ACTIVE／Current／Test原樣升成新政策。

正式adapter還須保存舊鍵到新name映射及可追溯版本、定義來源新鮮度與變動一致性。此輪只有介面、失敗關閉的Unconfigured實作及合成測試source；沒有將fixture接成可用的正式目錄。已取得的revision會保存於設定與稽核。外部目錄讀取與SQL commit不構成分散式原子交易，正式一致性承諾仍待來源接合驗證。

## 建立與重送

輸入為parent、可選reportConfigId、report、section、displayOrder與可選UUIDv4 requestId。First／Second固定；排序為int32，不自行限制業務排序範圍。沒有給ID時由服務產生；同requestId採穩定伺服器ID以支援重送。report／stage建立後不可交換；同一期同階段同表冊唯一，同一期設定ID唯一，兩階段可使用同一報表。

每次先驗當前權限，再查保存內的成功receipt。已有相同請求時回原設定快照，不要求已改變或暫時不可用的目錄重新批准歷史成功；同ID換目標／payload拒絕。無receipt的新請求才查目錄並建立。SQL交易內再查receipt以處理並行。scope為issuer＋subject＋操作＋parent＋requestId，不因換configId就繞過重用偵測。期限由明確配置傳入，過期仍受設定唯一性限制。

SQL以期別專用transaction applock序列化設定建立，再鎖定既有stage；不自行創造期程。缺階段拒絕，截止時刻含其後拒絕；開始前可以設定，開始後也可建立設定。截止判定在必要鎖取得後使用SQL UTC時間。存在相同ID／同階段報表時拒絕，不覆蓋、重開或搬移既有設定。

First若已有該期該報表的無設定ReportCheck，回UnboundChecks；不能利用建立設定把孤兒檢核悄悄接成可寫作業。Second與學校檢核分開。建立設定只新增ReportConfig、實際actor稽核與成功receipt，三者同交易，不新增學校完成、核章、解鎖或發布。

建立後的學校適用集合仍須按[使用者裁定](../../../external/as-is-candidates/verification/review/decisions-applicability-changes.md)另外實作：新增未開始、其他完成保留、移除保留歷史且退出目前分母、舊核章失效、管理者確認並一併解鎖受影響校。此輪沒有將Create設定成功宣稱為這些後續效果均已完成。

## Schema v3 與相容性

新增DisplayOrder、CreatedAtUtc、CatalogRevision及完整性約束。新建列三欄均保存真值；既有v1／v2列全部保留未知，不回填假時間、假排序或假目錄版本。001／002原始script不變，003向前套用並另記hash。DDL及migration記錄同交易，故障後保留原版本可重試；非空rollback仍拒絕。

ReportConfigSnapshot加可選建立metadata，舊已保存receipt仍可讀。Get／Close回已知displayOrder、createTime；updateTime在CLOSED取ClosedAt，在新OPEN取CreateTime，舊未知OPEN省略。Close保留原建立metadata，不使重送的Create快照變成目前CLOSED狀態。

## 驗證與剩餘工作

Application案例涵蓋兩階段、拒絕先於來源、錯綁／缺版本／來源故障、不適用、非法輸入、歷史receipt先於目錄及穩定伺服器ID。SQL案例使用實際Application→Repository、管理actor、metadata、跨階段唯一性、並行重送、末段receipt故障回滾、過期receipt、跨主體隔離、Close後歷史重播及Get目前狀態。另測v2帶OPEN／CLOSED設定升級，含DDL故障後重試與未知歷史保留。

第一次RED因unused primary-constructor參數造成編譯失敗，不算有效RED；修正可編譯stub後22案實際NotImplemented失敗，再實作。第一次SQL跑81失敗／7通過，原因為同批新增欄位後編譯constraint找不到欄位；拆成固定DDL的延後編譯後重跑，不能將該次部分通過算驗收。最終結果與來源hash見本輪evidence。

正式Identity／授權與目錄接合、初始期程配置、List／全校進度、完整適用集合及核章／解鎖交易、獨立複核仍未完成，WI-07維持PARTIAL。沒有現行資料庫寫入、正式發布或push。

WI-07-0006依AIP-133補強重複存在性保護：Repository回傳實際衝突設定供Application內部驗讀權，沒有該資源讀權回PERMISSION_DENIED；只有可讀時才回ALREADY_EXISTS。此變更不將建立權推導為讀取權，詳見HTTP契約。
