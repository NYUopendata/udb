using System;
using System.Collections.Generic;
using System.Linq;

namespace IPWeb.Ulist.LegacyOracle
{
    public sealed record ProjectionExpectation(IReadOnlyDictionary<string,object> Values, IReadOnlyList<string> CompatibilityDifferences);

    /// <summary>Only documented migration differences; never accepts an arbitrary field mismatch.</summary>
    public static class ProjectionCompatibility
    {
        public static ProjectionExpectation ExpectedBusinessValues(string table, IReadOnlyDictionary<string,string> source,
            IReadOnlyDictionary<string,object> original, bool approvedCampusSkipKeepsNull = false)
        {
            var values = original.Where(x => IsBusinessColumn(x.Key)).ToDictionary(x=>x.Key,x=>x.Value);
            var differences = new List<string>();
            if (approvedCampusSkipKeepsNull)
            {
                if (table != "SYS_B_UNIVERSITY_AREA" || !Equals(values["COL_OF_LEETER"],""))
                    throw new InvalidOperationException("InvalidApprovedCampusNullException");
                values["COL_OF_LEETER"] = null;
                differences.Add("ApprovedCampusSkipKeepsNull:COL_OF_LEETER");
            }
            foreach (var key in values.Keys.ToArray())
                if (values[key] is string text && text.Contains("''",StringComparison.Ordinal))
                {
                    // N09: SqlBulkCopy takes data, not SQL literals. Keep the original apostrophe count.
                    values[key] = text.Replace("''","'",StringComparison.Ordinal);
                    differences.Add("SqlLiteralEscapingRemoved:"+key);
                }
            if (table is "SYS_B_TEACHER" or "SYS_B_TEACHER_WRONG" &&
                string.IsNullOrWhiteSpace(source.TryGetValue("校庫人員唯一識別碼",out var external) ? external : "") &&
                values.TryGetValue("CUSTOMIEZ_TEACHER_ID",out var value) && value is string id && Guid.TryParse(id,out _))
            {
                // code-priority-decisions.md: generated internal keys remain independent; raw external ID stays empty.
                values["CUSTOMIEZ_TEACHER_ID"] = "";
                differences.Add("ExternalIdNotInvented:CUSTOMIEZ_TEACHER_ID");
            }
            if (table == "SYS_B_DEP_DET")
            {
                // U25: 技專 source status words become Y/N and a missing 單位類別 becomes 一般系所 at import,
                // replacing last year's hand-edited integration file and in-database fix.
                var status = source.TryGetValue("學制狀態", out var rawStatus) ? rawStatus.Trim() : "";
                if (status is "正常" or "已停招") { values["STATUS"] = status == "正常" ? "Y" : "N"; differences.Add("ProgramStatusWordMapped:STATUS"); }
                if (string.IsNullOrWhiteSpace(source.TryGetValue("單位類別", out var systemType) ? systemType : "") && Equals(values.GetValueOrDefault("SchoolSystemType"), "")
                    && source.TryGetValue("來源單位", out var provider) && provider == "TVEDB")
                { values["SchoolSystemType"] = "一般系所"; differences.Add("TvedbSystemTypeDefaultsToGeneral:SchoolSystemType"); }
            }
            if (table is "SYS_B_TEACHER" or "SYS_B_TEACHER_WRONG")
            {
                // conversion-write-integrity.md: Ulist reads Chinese labels through DATA_NAME.
                var rank = source.TryGetValue("聘書職級", out var rawRank) ? rawRank.Trim() : "";
                // U25: a blank rank is stored as 「無」 like every published period.
                values["RANK"] = rank.Length == 0 || rank == "-" || rank.Equals("NULL", StringComparison.OrdinalIgnoreCase) ? "無" : rank;
                differences.Add("UlistRankUsesSourceLabel:RANK");
                if (Equals(values.GetValueOrDefault("TEACHER_TYPE"), "Teacher"))
                {
                    // User-confirmed constant for teacher source sheets.
                    values["JOB_TITLE"] = "教師";
                    differences.Add("TeacherSourceHasTeacherTitle:JOB_TITLE");
                }
            }
            return new(values,differences);
        }
        public static bool IsBusinessColumn(string key) => key != "RPT_SEQ" &&
            (!key.EndsWith("_KEY",StringComparison.Ordinal) || key.EndsWith("_SERIAL_KEY",StringComparison.Ordinal) || key is "RPT_MST_KEY" or "TRX_USER_KEY");
    }
}
