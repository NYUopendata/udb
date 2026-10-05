# 校7 Gate A 契約草案

本輪限定114學年度統計處大專校院校舍及校地面積原件，來源SHA與完整facts見source-facts.json。第一sheet217列、13欄、147不同學校、22縣市，完整6項展開1302列。1860個numeric皆General整數，NPOI 2.7 zh-TW逐格顯示比對零差異；無formula/merge/missing/blank。其他年份與綜合workbook排除。

Legacy權威FrmStatUniversityAreaOfLand.cs及Public.cs；六header依實體順序映射A/E/F/G/H/I，小計忽略；相同學校跨縣市及完全重複列均保留、不current filter。年度每列Int32；學校Trim.PadLeft4不截長碼，沿用校5query的unfiltered首筆Trim／缺空。縣市先Regex [\d-]全域移除再Trim（含Unicode Nd），沿用IStatAccommodationStatusReferenceQueryService.GetCountyId：CITY+name、TOP1無ORDER/active、返回不Trim，null轉空；不呼叫reportmaster。多筆reference只assert allowed set。

面積保留Int32 Parse四旗標AllowParentheses/AllowThousands/AllowDecimalPoint/AllowLeadingSign、zh-TW：.0可、.5不可、負數保留；另明示schema DECIMAL(10,2) guard限制整數絕對值<=99999999，超出於sequence前structured error，不改decimal解析。來源numeric限已驗General整數；字串則依上述legacy parse。

profile明示每列年度/學校碼/縣市及完整六項physical cell，headers unique、無缺項，不補零；empty或異質缺格於配置前拒絕。這是技術fail-closed差異，不宣稱legacy異質成功或例外副作用等價。完整profile首列6×217=1302配置SEQ_RPT；每次SQL append，不dedup。每item分別clock，來源fullpath高教→技專→統計處最後命中覆蓋、缺空。

七stage沿校5TrackedPipeline：ReadSource驗manifest/bytecopy及physical cells、兩query／每item clock；Validate/Rules/Shape/Prepare/ProjectResult pure；Commit effect。資料模型於source/business/target/plan保CountyId，Area為int但DataTable與SQL decimal精度10,2。14欄RPT_SEQ/LAND_KEY/LAND_SERIAL_KEY/YEAR/DATA_SOURCE/UNIVERSITY_KEY/COUNTY_ID/ARCHITECTRUE_TYPE/AREA/HAVE_DATA/ACTIVE/TRX_DATE/TRX_USER_KEY/TRX_USER_SERIAL_KEY。defaults=1/Y/N/每item日期/Robot/1。保留legacy ARCHITECTRUE 拼字。

歷史ERD 2026-02-12：AREA nullable decimal10,2、其餘notnull，PK RPT_SEQ，varchar長度依ERD；formal identity未知，僅DB-owned identity離線overlay。guard欄型/長度/nullability/PK/identity；SEQ與bulk同transaction，hex12 key，rollback SEQ與rows、允許identitygap。JSON14欄、0起placeholder/空LAND_KEY，不配SEQ不寫DB。

Gate B完整behavior assertion RED/stub與test SHA snapshot/build/discovery/log/exit/逐case TRX核可才fill；C真Roslyn對locked Expected及fullsuite；D另呈新loopback DB/bootstrap含明示synthetic refs；E真原件JSON/DB14欄及六sum、連續雙輪noreset、真CHECKrollback/retry與root獨立oracle。
