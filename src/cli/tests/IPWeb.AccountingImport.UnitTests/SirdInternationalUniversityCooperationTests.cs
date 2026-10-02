using System.Data;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class SirdInternationalUniversityCooperationTests
{
    /// <summary>
    /// 測試目標：header map 可接受 `學校代碼(統計處)` 與 HEDB/TVEDB cooperation aliases。
    /// </summary>
    [Fact]
    public void Header_map_accepts_tvedb_aliases_and_canonicalized_count_headers()
    {
        string[] headers =
        [
            "學年度",
            "學校代碼(統計處)",
            "學校名稱",
            "合作國別(地區)代碼",
            "合作國別(地區)",
            "與國外及兩岸大學建立姊妹校數",
            "建立跨國學位合作(雙聯學制)學校數",
            "交流計畫件數",
            "交流計畫金額",
        ];

        var map = SirdInternationalUniversityCooperationHeaderMapBuilder.Build(headers);

        Assert.Equal(0, map[SirdInternationalUniversityCooperationField.Year]);
        Assert.Equal(1, map[SirdInternationalUniversityCooperationField.UniversityId]);
        Assert.Equal(3, map[SirdInternationalUniversityCooperationField.NationId]);
        Assert.Equal(5, map[SirdInternationalUniversityCooperationField.PartnerCount]);
        Assert.Equal(8, map[SirdInternationalUniversityCooperationField.ExchangeProgrammeAmount]);
    }

    /// <summary>
    /// 測試目標：TVEDB string-typed decimal amount 會被正規化成整數 count。
    /// </summary>
    [Theory]
    [InlineData("2940000.000", 2940000)]
    [InlineData("42.9", 42)]
    [InlineData("17", 17)]
    public void Parse_count_accepts_whole_number_like_decimal_strings(string rawValue, int expected)
        => Assert.Equal(expected, ParseAmountViaRules(rawValue));

    /// <summary>
    /// 測試目標：ShapeTarget 會把單筆來源列展開成四種 ITEM_TYPE target rows。
    /// </summary>
    [Fact]
    public void Apply_business_rules_expands_one_source_row_into_four_item_rows()
    {
        var source = new SirdInternationalUniversityCooperationSourceWorkbook(
            "/mnt/openinfo/114/技專/學生類.xlsx",
            "學11",
            [
                "學年度",
                "學校代碼(統計處)",
                "學校名稱",
                "合作國別(地區)代碼",
                "合作國別(地區)",
                "與國外及兩岸大學建立姊妹校數",
                "建立跨國學位合作(雙聯學制)學校數",
                "交流計畫件數",
                "交流計畫金額",
            ],
            [
                new SirdInternationalUniversityCooperationWorksheetRow(
                    2,
                    [
                        "113",
                        "0022",
                        "國立臺灣科技大學",
                        "009",
                        "印度尼西亞共和國",
                        "7",
                        "6",
                        "17",
                        "12503226.000",
                    ]),
            ],
            "importexcel_flat_headers");

        var validated = new SirdInternationalUniversityCooperationValidateStage().Execute(source);
        var business = new SirdInternationalUniversityCooperationApplyBusinessRulesStage(
            new StubUniversityResolver(new Dictionary<string, string> { ["0022"] = "UNI-0022" })).Execute(validated);

        Assert.Single(business.Rows);
        var shaped = new SirdInternationalUniversityCooperationShapeTargetStage().Execute(business);
        Assert.Equal(
            [
                ("Partner", 7, "TVEDB", "UNI-0022", "009"),
                ("DualDegree", 6, "TVEDB", "UNI-0022", "009"),
                ("ExchangeProgrammeCount", 17, "TVEDB", "UNI-0022", "009"),
                ("ExchangeProgrammeAmount", 12503226, "TVEDB", "UNI-0022", "009"),
            ],
            shaped.Rows.Select(static row => (row.ItemType, row.Count, row.DataSource, row.UniversityKey, row.NationId)).ToArray());
    }

    /// <summary>
    /// 測試目標：data model ctor 參數名稱與 target raw table 欄位一致。
    /// </summary>
    [Fact]
    public void Data_model_member_names_match_table_columns()
    {
        var parameters = typeof(SirdInternationalUniversityCooperationDataModel)
            .GetConstructors()
            .Single()
            .GetParameters()
            .Select(static parameter => parameter.Name!)
            .ToArray();

        Assert.Equal(
        [
            "RPT_SEQ",
            "COOPERATION_KEY",
            "COOPERATION_SERIAL_KEY",
            "YEAR",
            "DATA_SOURCE",
            "UNIVERSITY_KEY",
            "NATION_ID",
            "COUNT",
            "HAVE_DATA",
            "ACTIVE",
            "TRX_DATE",
            "TRX_USER_KEY",
            "TRX_USER_SERIAL_KEY",
            "ITEM_TYPE",
        ], parameters);
    }

    /// <summary>
    /// 測試目標：DataTable schema 對齊 target table 欄位型別與長度。
    /// </summary>
    [Fact]
    public void Data_table_uses_target_table_column_shape()
    {
        var table = SirdInternationalUniversityCooperationDataTable.Create(
        [
            new SirdInternationalUniversityCooperationDataModel(
                RPT_SEQ: 0,
                COOPERATION_KEY: "000000000001",
                COOPERATION_SERIAL_KEY: 1,
                YEAR: 113,
                DATA_SOURCE: "HEDB",
                UNIVERSITY_KEY: "UNI-0001",
                NATION_ID: "101",
                COUNT: 11,
                HAVE_DATA: "Y",
                ACTIVE: "N",
                TRX_DATE: "2026/05/28 10:00:00",
                TRX_USER_KEY: "Robot",
                TRX_USER_SERIAL_KEY: 1,
                ITEM_TYPE: "Partner"),
        ]);

        Assert.Equal("dbo.SIRD_INTERNATIONAL_UNIVERSITY_COOPERATION", table.TableName);
        Assert.Equal(
        [
            "RPT_SEQ",
            "COOPERATION_KEY",
            "COOPERATION_SERIAL_KEY",
            "YEAR",
            "DATA_SOURCE",
            "UNIVERSITY_KEY",
            "NATION_ID",
            "COUNT",
            "HAVE_DATA",
            "ACTIVE",
            "TRX_DATE",
            "TRX_USER_KEY",
            "TRX_USER_SERIAL_KEY",
            "ITEM_TYPE",
        ], table.Columns.Cast<DataColumn>().Select(static column => column.ColumnName).ToArray());
        Assert.Equal(12, table.Columns["COOPERATION_KEY"].MaxLength);
        Assert.Equal(50, table.Columns["ITEM_TYPE"].MaxLength);
    }

    private static int ParseAmountViaRules(string raw) {
        var s=ParsingSource("/tmp/高教/input.xlsx");var c=s.Rows[0].Cells.ToArray();c[6]=raw;
        return new SirdInternationalUniversityCooperationShapeTargetStage().Execute(ParsingRules(s with {Rows=[new(9,c)]})).Rows[3].Count;
    }
    private static SirdInternationalUniversityCooperationSourceWorkbook ParsingSource(string path, string status="在學學生")=>new(path,"Sheet1",["學年度","學校代碼","國別代碼","姊妹校數","雙聯學制學校數","交流計畫件數","交流計畫金額"],[new(9,["113","0001","009","0","17","42","99.9"])],"importexcel_flat_headers");
    private static SirdInternationalUniversityCooperationBusinessRulesResult ParsingRules(SirdInternationalUniversityCooperationSourceWorkbook s)=>new SirdInternationalUniversityCooperationApplyBusinessRulesStage(new StubUniversityResolver(new Dictionary<string,string>{["0001"]="UNI-0001"})).Execute(new SirdInternationalUniversityCooperationValidateStage().Execute(s));
    private sealed class StubUniversityResolver(IReadOnlyDictionary<string, string> keys) : IUniversityKeyResolver
    {
        public string Mode => "Legacy";

        public string Resolve(string universityId, int sourceRowNumber) => keys.GetValueOrDefault(universityId, string.Empty);
    }
}
