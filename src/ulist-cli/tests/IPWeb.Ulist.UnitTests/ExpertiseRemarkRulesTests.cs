using System.Text.Json.Nodes;
using IPWeb.Ulist.Domain.ExpertiseReview;

namespace IPWeb.Ulist.UnitTests;

public sealed class ExpertiseRemarkRulesTests
{
    public static IEnumerable<object[]> Cases()
    {
        var root = JsonNode.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "expertise-review-oracle.json")))!;
        foreach (var item in root["cases"]!.AsArray())
        {
            var group = item!["group"]!.GetValue<string>();
            var name = item["name"]!.GetValue<string>();
            if (group is "aggregate" or "redact" || group == "remark" && name is not ("missing-field" or "refusal"))
                yield return [group, name, item.ToJsonString()];
        }
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void SyntheticPythonRemarksRemainEquivalent(string group, string name, string json)
    {
        _ = name;
        var item = JsonNode.Parse(json)!; var input = item["input"]!; var expected = item["expected"]!;
        if(group=="remark" && name is "200-codepoints" or "201-codepoints" or "200-nonbmp" or "empty-note")
            expected=JsonNode.Parse("{\"error\":\"Responses備註須為1至75字。\"}")!;
        if (group == "redact")
        {
            var row = input["row"]!;
            Assert.Equal(expected["value"]!.GetValue<string>(), ExpertiseRemarkRules.Redact(
                input["text"]!.GetValue<string>(), row["teacher_name"]?.GetValue<string>(),
                row["teacher_source_id"]?.GetValue<string>(), row["university"]?.GetValue<string>()));
        }
        else if (group == "remark")
        {
            var content = JsonNode.Parse(input["raw"]!["output"]![0]!["content"]![0]!["text"]!.GetValue<string>())!;
            var data = JsonNode.Parse(input["payload"]!["input"]![0]!["content"]!.GetValue<string>())!;
            RemarkResult Act() => ExpertiseRemarkRules.Validate(data["selected_category"]!["code"]!.GetValue<string>(),
                data["previous_expertise"]!.GetValue<string>(), data["current_expertise"]!.GetValue<string>(),
                content["remark"]!.GetValue<string>(), content["category_supported"]!.GetValue<bool>(),
                content["needs_review"]!.GetValue<bool>(), ReadEvidence(content["evidence"]!));
            if (expected["error"] is not null)
                Assert.Equal(expected["error"]!.GetValue<string>(), Assert.Throws<ArgumentException>(Act).Message);
            else AssertRemark(expected["value"]!, Act());
        }
        else
        {
            var jobs = input["jobs"]!.AsArray().Select(j => new RemarkJob(j!["job_id"]!.GetValue<string>(), j["code"]!.GetValue<string>())).ToArray();
            var results = input["results"]!.AsObject().ToDictionary(x => x.Key, x => ReadResult(x.Value!));
            var actual = ExpertiseRemarkRules.Aggregate(input["case_id"]!.GetValue<string>(), jobs, results);
            var value = expected["value"]!;
            Assert.Equal(value["case_id"]!.GetValue<string>(), actual.CaseId);
            Assert.Equal(value["status"]!.GetValue<string>(), actual.Status);
            Assert.Equal(value["note"]!.GetValue<string>(), actual.Note);
            Assert.Equal(value["category_supported"]?.GetValue<bool>(), actual.CategorySupported);
            Assert.Equal(value["needs_review"]!.GetValue<bool>(), actual.NeedsReview);
            Assert.Equal(ReadEvidence(value["evidence"]!), actual.Evidence);
            Assert.Equal(value["executor"]!.GetValue<string>(), actual.Executor);
            Assert.Equal(value["response_id"]!.GetValue<string>(), actual.ResponseId);
            Assert.Equal(value["elapsed_seconds"]!.GetValue<double>(), actual.ElapsedSeconds);
            Assert.Equal(value["timestamp"]!.GetValue<string>(), actual.Timestamp);
            Assert.Equal(value["items"]!.AsArray().Count, actual.Items.Count);
            for (var i = 0; i < actual.Items.Count; i++)
            {
                Assert.Equal(value["items"]![i]!["code"]!.GetValue<string>(), actual.Items[i].Code);
                AssertRemark(value["items"]![i]!, actual.Items[i].Result);
            }
        }
    }

    [Theory]
    [InlineData("single", "ok", "D", 1)]
    [InlineData("per-option", "ok", "D,K", 2)]
    [InlineData("per-option", "ok", "REVIEW,K", 2)]
    public void JobsPreserveSelectedOptions(string method, string status, string codes, int count)
    {
        var classification = new Classification(status, codes.Split(','), new Dictionary<string,double>(), null, null, "");
        var jobs = ExpertiseRemarkRules.Plan(method, "case-1", classification, new HashSet<string> { "A", "D", "K" });
        Assert.Equal(count, jobs.Count);
        Assert.Equal(classification.Codes, jobs.Select(x => x.Code));
        Assert.Equal(method == "single" ? "case-1" : "case-1__" + classification.Codes[0], jobs[0].JobId);
    }

    [Theory]
    [InlineData("single", "ok", "D,K")]
    [InlineData("per-option", "error", "REVIEW,K")]
    [InlineData("per-option", "refusal", "REVIEW")]
    [InlineData("per-option", "ok", "UNKNOWN")]
    public void InvalidClassificationCannotProduceJobs(string method, string status, string codes)
    {
        var classification = new Classification(status, codes.Split(','), new Dictionary<string,double>(), null, null, "");
        Assert.Throws<ArgumentException>(() => ExpertiseRemarkRules.Plan(method, "case-1", classification, new HashSet<string> { "A", "D", "K" }));
    }

    [Theory]
    [InlineData("研究領域明確，無須修正。")]
    [InlineData("含ASCII、數字123、標點（例：研究）；非BMP文字𠀀。")]
    public void GeneratedRemarkAcceptsText(string note)
        =>ExpertiseRemarkRules.ValidateGeneratedNote(note);

    [Theory]
    [InlineData("審查通過😀")]
    [InlineData("需確認✅")]
    [InlineData("內容❤️")]
    [InlineData("項目1️⃣")]
    [InlineData("提醒‼")]
    [InlineData("家庭👨‍👩‍👧")]
    public void GeneratedRemarkRejectsEmoji(string note)
        =>Assert.Equal("Responses備註不得含表情符號。",Assert.Throws<ArgumentException>(()=>ExpertiseRemarkRules.ValidateGeneratedNote(note)).Message);

    [Fact]
    public void GeneratedRemarkLimitIsSeventyFiveCodePointsAndManualCapacityIsUnchanged()
    {
        var note=string.Concat(Enumerable.Repeat("𠀀",75));
        ExpertiseRemarkRules.ValidateGeneratedNote(note);
        Assert.Equal("Responses備註須為1至75字。",Assert.Throws<ArgumentException>(()=>ExpertiseRemarkRules.ValidateGeneratedNote(note+"文")).Message);
        ExpertiseRemarkRules.ValidateManualCommentCapacity(new string('文',200));
        Assert.Throws<ArgumentException>(()=>ExpertiseRemarkRules.ValidateManualCommentCapacity(new string('文',201)));
        Assert.Throws<ArgumentException>(()=>ExpertiseRemarkRules.ValidateManualCommentCapacity(string.Concat(Enumerable.Repeat("😀",200))));
    }

    private static RemarkEvidence[] ReadEvidence(JsonNode node) => node.AsArray().Select(x => new RemarkEvidence(
        x!["field"]!.GetValue<string>(), x["quote"]!.GetValue<string>(), x["code"]?.GetValue<string>())).ToArray();
    private static RemarkResult ReadResult(JsonNode n) => new(n["status"]!.GetValue<string>(), n["note"]!.GetValue<string>(),
        n["category_supported"]?.GetValue<bool>(), n["needs_review"]?.GetValue<bool>() ?? true, ReadEvidence(n["evidence"]!));
    private static void AssertRemark(JsonNode expected, RemarkResult actual)
    {
        Assert.Equal(expected["status"]!.GetValue<string>(), actual.Status);
        Assert.Equal(expected["note"]!.GetValue<string>(), actual.Note);
        Assert.Equal(expected["category_supported"]?.GetValue<bool>(), actual.CategorySupported);
        Assert.Equal(expected["needs_review"]!.GetValue<bool>(), actual.NeedsReview);
        Assert.Equal(ReadEvidence(expected["evidence"]!), actual.Evidence);
    }
}
