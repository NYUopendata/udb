# 在學生 reverse與條件守則

完整閱讀FrmStudbStudentStatistics、Create／Batch handlers、domain及shared ExcelToCommandParserService與13欄ERD。固定八code（非模擬），每school八details，零也產生；資料來源固定STUDB。YEAR在來源未獨立列，採literal114在學生明示metadata114、不改12data cells。

Numeric忠實使用TypeDescriptor Int32Converter：raw Trim雙引號再Trim空白，blank/missingcolumn/missingcell預設0；signed、converter支援hex；invalid／overflow全批停止附row/field。不能copy休退學strictblankfail規則。學校existingquery／無degree query。Shape展列school-major、不聚合、不parse。HaveDataY、ActiveN、Robot1、date19；businesshexkeys既有SEQ_RPT生成，每批autoRptSeq0與nonidentityPK衝突，事前明示沿既有sequence做continuity，無自製allocator。

apply：run-dir override／identifierexact／source-preservation／source-order／eightbucket／zero-rowcoverage／JSON noDB／rollback／schema13／fixedcodepoint-by-point。skip：mergedheaders（單頭）、degree simulation（無lookup）、subtotalrewrite（無來源subtotal）、multi-source／master／summary。Universityreference以真实來源school-list／actual DB keys驗收，不拿UNI-prefix當唯一oracle。

QA補明：唯一header rename學校統計處代碼→學校代碼，12data cells原值不改；兩不同school-key逐列八code/count驗證school-major；quote trim次序兩反例，內部space quote成功、外部space quote失敗。
