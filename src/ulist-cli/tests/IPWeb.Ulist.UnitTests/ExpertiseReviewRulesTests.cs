using System.Text.Json.Nodes;
using IPWeb.Ulist.Domain.ExpertiseReview;

namespace IPWeb.Ulist.UnitTests;

public sealed class ExpertiseReviewRulesTests
{
    private static JsonObject Oracle => JsonNode.Parse(File.ReadAllText(
        Path.Combine(AppContext.BaseDirectory, "Fixtures", "expertise-review-oracle.json")))!.AsObject();

    public static IEnumerable<object[]> Cases()
    {
        foreach (var item in Oracle["cases"]!.AsArray())
        {
            var group = item!["group"]!.GetValue<string>();
            if (group is "length" or "merge" || group == "predicate" && item["expected"]!["value"] is not null
                || group == "threshold" && item["name"]!.GetValue<string>() != "True")
                yield return [group, item["name"]!.GetValue<string>(), item.ToJsonString()];
        }
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void FrozenPythonResultsArePreserved(string group, string name, string json)
    {
        _ = name;
        var item = JsonNode.Parse(json)!;
        var input = item["input"]!;
        var expected = item["expected"]!["value"];
        if (group == "length")
        {
            AssertLength(expected!, ExpertiseReviewRules.CheckLength(input["text"]?.GetValue<string>()));
            return;
        }
        if (group == "threshold")
        {
            var threshold = input["threshold"]!.GetValue<double>();
            if (expected is null) Assert.Throws<ArgumentOutOfRangeException>(() => ExpertiseReviewRules.ValidateThreshold(threshold));
            else ExpertiseReviewRules.ValidateThreshold(threshold);
            return;
        }
        Classification actual;
        if (group == "merge")
        {
            var original = ReadClassification(input["result"]!);
            actual = ExpertiseReviewRules.MergeLength(original, input["text"]?.GetValue<string>());
            AssertLength(expected!["length_check"]!, actual.LengthCheck!);
            Assert.Equal(expected["classification_source"]!.GetValue<string>(), actual.ClassificationSource);
            if (actual.LengthCheck!.Exceeded)
            {
                Assert.Equal(original.Status, actual.ModelResult!.Status);
                Assert.Equal(original.Codes, actual.ModelResult.Codes);
                Assert.Equal(original.Probabilities, actual.ModelResult.Probabilities);
                Assert.Equal(original.Note, actual.ModelResult.Note);
                foreach (var code in actual.Codes)
                    Assert.Equal(expected["code_sources"]![code]!.GetValue<string>(), actual.CodeSources![code]);
            }
        }
        else
        {
            var standards = Oracle["standards"]!.AsObject().ToDictionary(x => x.Key, x => x.Value!.GetValue<string>());
            var answers = input["raw"]!["answers"]!.AsArray().Select(x => new PredicateAnswer(
                x!["name"]!.GetValue<string>().Split("__")[^1], x["probability"]?.GetValue<double>(),
                x["type"]!.GetValue<string>() == "refusal")).ToArray();
            actual = ExpertiseReviewRules.EvaluatePredicates(answers, input["threshold"]!.GetValue<double>(), standards);
        }
        AssertClassification(expected!, actual);
    }

    private static Classification ReadClassification(JsonNode node)
    {
        var codes = node["codes"] is JsonArray array ? array.Select(x => x!.GetValue<string>()).ToArray()
            : string.IsNullOrEmpty(node["code"]?.GetValue<string>()) ? [] : new[] { node["code"]!.GetValue<string>() };
        var probabilities = node["probabilities"]?.AsObject().ToDictionary(x => x.Key, x => x.Value!.GetValue<double>()) ?? [];
        return new(node["status"]!.GetValue<string>(), codes, probabilities, node["probability"]?.GetValue<double>(),
            node["confidence"]?.GetValue<double>(), node["note"]?.GetValue<string>() ?? "",
            node["needs_review"]?.GetValue<bool>() ?? false,
            Strings(node["review_reasons"]), Strings(node["refused_codes"]));
    }
    private static string[] Strings(JsonNode? node) => node?.AsArray().Select(x => x!.GetValue<string>()).ToArray() ?? [];
    private static void AssertLength(JsonNode expected, LengthCheck actual)
    {
        Assert.Equal(expected["version"]!.GetValue<int>(), actual.Version);
        Assert.Equal(expected["reporting_length"]!.GetValue<double>(), actual.ReportingLength);
        Assert.Equal(expected["limit"]!.GetValue<int>(), actual.Limit);
        Assert.Equal(expected["exceeded"]!.GetValue<bool>(), actual.Exceeded);
    }
    private static void AssertClassification(JsonNode expected, Classification actual)
    {
        var value = ReadClassification(expected);
        Assert.Equal(value.Status, actual.Status);
        Assert.Equal(value.Codes, actual.Codes);
        Assert.Equal(value.Probabilities.OrderBy(x => x.Key), actual.Probabilities.OrderBy(x => x.Key));
        Assert.Equal(value.Probability, actual.Probability);
        Assert.Equal(value.Confidence, actual.Confidence);
        Assert.Equal(value.Note, actual.Note);
        Assert.Equal(value.NeedsReview, actual.NeedsReview);
        Assert.Equal(value.ReviewReasons, actual.ReviewReasons ?? []);
        Assert.Equal(value.RefusedCodes, actual.RefusedCodes ?? []);
    }
}
