using IPWeb.Ulist.Domain.Campuses;
using IPWeb.Ulist.Domain.Rules;

namespace IPWeb.Ulist.Application;

public sealed class ImportCandidatePlanner(IImportStorageContract storage)
{
    public ImportCandidatePlan Build(VerifiedImportPackage package, ImportReferenceSnapshot references,
        CampusComparison campuses, DateTimeOffset now, ImportUrlInspection? urlInspection = null)
    {
        if (string.IsNullOrWhiteSpace(references.PeriodKey)) throw new InvalidOperationException("ImportPeriodMissing");
        var rows = package.Tables.SelectMany(t => t.Rows).ToArray();
        var byId = rows.ToDictionary(r => r.SourceRowId, StringComparer.Ordinal);
        var campusResults = campuses.Rows.ToDictionary(r => r.Input.SourceRowId, StringComparer.Ordinal);
        if (!campusResults.Keys.ToHashSet().SetEquals(rows.Where(r => r.Schema.Name == "校區").Select(r => r.SourceRowId)))
            throw new InvalidOperationException("CampusComparisonCoverageMismatch");
        foreach (var row in rows.Where(r => r.Schema.Name == "校區"))
        {
            var input = campusResults[row.SourceRowId].Input;
            if (input.Provider != row.Provider || input.SchoolId != row.Text("校庫學校唯一識別碼") || input.Name != row["校區名稱"] || input.Address != row["地址"] || input.DeliveryFlag != row["公函發送地"])
                throw new InvalidOperationException("CampusComparisonInputMismatch");
        }
        var approvedSkips = campuses.SkippedSchools.ToHashSet();
        if (campuses.Rows.Any(r => (r.Status == "SkippedDataIssue") != approvedSkips.Contains(new(r.Input.Provider, r.Input.SchoolId))))
            throw new InvalidOperationException("CampusSkipScopeMismatch");
        var projector = new ImportRowProjector(package.Scope, references, now);
        var issues = new List<CandidateIssue>();
        foreach (var campus in campuses.Rows.Where(r => r.Status == "SkippedDataIssue"))
            issues.Add(new(campus.Input.SourceRowId, "UserApprovedCampusDataIssue", "公函發送地", "依核定範圍跳過自動補值，保留原值", "SkippedEnrichment"));
        var fields = new Dictionary<string, Dictionary<string, object?>>(StringComparer.Ordinal);
        var rejected = new HashSet<string>(StringComparer.Ordinal);
        foreach (var row in rows)
        {
            // Inspect every source cell before conversion, parent reuse or WRONG
            // projection can hide it. Keep all offending columns, once per cell.
            for (var column = 0; column < row.Schema.Headers.Count; column++)
                foreach (var issue in HtmlEncodingMustBeAbsent.Apply(row.Values[column]).Issues)
                {
                    rejected.Add(row.SourceRowId);
                    issues.Add(new(row.SourceRowId, issue.RuleId, row.Schema.Headers[column], issue.Message,
                        "Rejected", LegacyKind: issue.ErrorKind, CheckId: issue.CheckId));
                }
            if (rejected.Contains(row.SourceRowId)) continue;
            try { fields.Add(row.SourceRowId, ImportRowProjector.Fields(row, references)); }
            catch (ImportFieldException e)
            {
                rejected.Add(row.SourceRowId);
                issues.Add(new(row.SourceRowId, e.Code, e.Column, e.Message, "Rejected"));
            }
        }
        foreach (var row in rows.Where(r => r.Schema.Name == "學制"))
        {
            var matches = references.SchoolSystemMatches(row.Provider, ImportRowProjector.Text(row, "學制代碼"));
            if (matches.Count > 1) issues.Add(new(row.SourceRowId, "Reference.MultipleFirstMatch", "學制代碼",
                $"學制碼命中{matches.Count}筆；依舊查詢首筆選用{matches[0]}，候選鍵為{string.Join(',', matches)}", "ReferenceDiagnostic"));
        }
        // Compare the complete projected field set before choosing any row. A missing
        // numeric value is not an instruction to merge with a second source record.
        var programGroups = rows.Where(r => r.Schema.Name == "學制" && fields.ContainsKey(r.SourceRowId))
            .GroupBy(r => (r.Provider, School: r.Text("校庫學校唯一識別碼"), College: r.Text("校庫學院唯一識別碼"),
                Department: r.Text("校庫學系唯一識別碼"), System: fields[r.SourceRowId]["DEP_DET_ID"], Class: r.Text("班別名稱")));
        foreach (var group in programGroups)
        {
            var first = fields[group.First().SourceRowId];
            if (!group.Skip(1).Any(row => fields[row.SourceRowId].Any(pair => !Equals(first.GetValueOrDefault(pair.Key), pair.Value)))) continue;
            foreach (var row in group)
            {
                rejected.Add(row.SourceRowId);
                issues.Add(new(row.SourceRowId, "Program.ConflictingValues", "學制代碼、班別名稱",
                    "同一學校、學院、學系、學制、班別有不同欄位值；整組待確認，不自行挑值、合併或覆寫", "Rejected"));
            }
        }
        var relations = new ImportSourceRelationService().Build(package.Tables, rejected);
        var relationById = relations.Rows.ToDictionary(r => r.Source.SourceRowId, StringComparer.Ordinal);
        var candidates = new List<DatabaseCandidate>();
        var reused = new Dictionary<string, string>(StringComparer.Ordinal);
        var firstAdditionalParents = new Dictionary<(string School, string Sheet, string External), string>();
        var wrongSources = new HashSet<string>();
        bool Fits(DatabaseCandidate c)
        {
            var failures = storage.Validate(c);
            foreach (var failure in failures) issues.Add(new(c.SourceRowId, failure.Code, failure.Column, failure.Message, "Rejected"));
            return failures.Count == 0;
        }
        foreach (var college in relations.Colleges)
        {
            var candidate = projector.College(byId[college.RepresentativeSourceRowId], college);
            if (Fits(candidate)) candidates.Add(candidate);
        }
        foreach (var relation in relations.Rows)
        {
            var row = relation.Source;
            if (rejected.Contains(row.SourceRowId)) continue;
            if (!relation.IsResolved)
            {
                rejected.Add(row.SourceRowId); wrongSources.Add(row.SourceRowId);
                issues.Add(new(row.SourceRowId, relation.IssueCode!, "", "找不到來源父資料", "Rejected"));
                continue;
            }
            if (relation.ReusesExistingParent)
            {
                reused[row.SourceRowId] = row.Schema.Name == "學校" ? relation.SchoolSourceRowId! : relation.DepartmentSourceRowId!;
                continue;
            }
            // Original AddUnit retains the first external unit ID, never teacher IDs.
            // U24: 「校庫校區唯一識別碼」不是校區身分。技專各校填的是校區分類代碼（0／1／2），
            // 同校多個本部必然同碼；依原碼取首筆會併掉高科大等校的校區。校區身分改為
            // 學校＋校區名稱＋地址，只有整列相同的重複校區才沿用首筆並揭露。
            if (row.Schema.Name is "校區" or "行政單位")
            {
                var external = row.Schema.Name == "校區"
                    ? row.Text("校區名稱") + "\u001f" + row.Text("地址")
                    : row.Text("校庫單位唯一識別碼");
                var identity = (relation.SchoolSourceRowId!, row.Schema.Name, external);
                if (firstAdditionalParents.TryGetValue(identity, out var representative))
                { reused[row.SourceRowId] = representative; continue; }
                firstAdditionalParents.Add(identity, row.SourceRowId);
            }
            CampusDeliveryResult? campus = null;
            if (row.Schema.Name == "校區")
            {
                campus = campusResults[row.SourceRowId];
                if (campus.Status == "Unresolved")
                {
                    rejected.Add(row.SourceRowId);
                    issues.Add(new(row.SourceRowId, campus.IssueCode ?? "CampusUnresolved", "公函發送地", "無法確認公函發送地", "Rejected"));
                    continue;
                }
            }
            var projected = projector.Normal(relation, fields[row.SourceRowId], campus?.DeliveryFlag);
            if (projected.Select(Fits).ToArray().All(x => x)) candidates.AddRange(projected);
            else rejected.Add(row.SourceRowId);
        }
        // Reject dependent records as a unit; retain independent derived college records.
        while (true)
        {
            var keys = candidates.Select(c => c.Key).ToHashSet();
            var failed = candidates.Where(c => c.Values.Values.OfType<CandidateKey>().Any(k => !keys.Contains(k))).Select(c => c.SourceRowId).ToHashSet();
            if (failed.Count == 0) break;
            foreach (var id in failed)
            {
                rejected.Add(id); wrongSources.Add(id);
                issues.Add(new(id, "ParentRejected", "", "父資料無法投影至正常資料表", "Rejected"));
            }
            candidates.RemoveAll(c => failed.Contains(c.SourceRowId));
        }
        // Parent reuse and storage rejection can remove the previously confirmed Y.
        // Recheck the actual candidate set; never choose a replacement Y or mark it successful.
        var campusSourcesBySchool = rows.Where(r => r.Schema.Name == "校區")
            .ToLookup(r => new CampusSchoolKey(r.Provider, r.Text("校庫學校唯一識別碼")));
        var invalidCampusSchools = candidates.Where(c => c.Table == "SYS_B_UNIVERSITY_AREA")
            .GroupBy(c => new CampusSchoolKey(byId[c.SourceRowId].Provider, byId[c.SourceRowId].Text("校庫學校唯一識別碼")))
            .Where(g => !approvedSkips.Contains(g.Key) && !ProjectedCampusMustKeepSingleDelivery.Apply(g.Select(c => c.Values["COL_OF_LEETER"] as string)))
            .Select(g => g.Key).ToHashSet();
        foreach (var school in invalidCampusSchools)
            foreach (var row in campusSourcesBySchool[school])
            {
                rejected.Add(row.SourceRowId);
                issues.Add(new(row.SourceRowId, "CampusProjectionDeliveryInvariant", "公函發送地", "父識別碼重用或欄位拒絕後，候選校區不再符合每校一筆Y；整校校區待修正", "Rejected"));
            }
        candidates.RemoveAll(c => c.Table == "SYS_B_UNIVERSITY_AREA" && invalidCampusSchools.Contains(new(byId[c.SourceRowId].Provider, byId[c.SourceRowId].Text("校庫學校唯一識別碼"))));
        var normalSourceIds = candidates.Where(c => c.Table != "SYS_B_COLLEGE").Select(c => c.SourceRowId).ToHashSet();
        foreach (var (id, representative) in reused)
            if (!normalSourceIds.Contains(representative))
            {
                rejected.Add(id);
                issues.Add(new(id, "ParentRejected", "", "首筆代表資料遭拒絕", "Rejected"));
            }
        foreach (var id in wrongSources)
        {
            var wrong = projector.Wrong(byId[id], fields[id]);
            // A rejected source can be represented by more than one legacy WRONG table.
            foreach (var candidate in wrong) if (Fits(candidate)) candidates.Add(candidate);
        }
        var normal = candidates.Where(c => !c.Table.EndsWith("_WRONG", StringComparison.Ordinal)).ToArray();
        var quality = ImportCandidateQuality.Apply(normal, byId, relationById).ToList();
        if (urlInspection is not null)
        {
            var urlTables = InspectImportUrls.Fields.Select(f => f.Table).ToHashSet(StringComparer.Ordinal);
            var urlTargets = normal.Where(c => urlTables.Contains(c.Table)).ToLookup(c => (c.SourceRowId, c.Table));
            var expectedFields = InspectImportUrls.Fields.SelectMany(f => package.Tables.Single(t => t.Schema.Name == f.Sheet).Rows
                .Select(r => (r.SourceRowId, f.Column))).ToHashSet();
            if (urlInspection.Rows.Count != expectedFields.Count || !expectedFields.SetEquals(urlInspection.Rows.Select(r => (r.SourceRowId, r.Column))))
                throw new InvalidOperationException("UrlInspectionCoverageMismatch");
            foreach (var check in urlInspection.Rows)
            {
                var source = byId[check.SourceRowId];
                if (check.OriginalValue != source[check.Column]) throw new InvalidOperationException("UrlInspectionSourceMismatch");
                var field = InspectImportUrls.Fields.Single(f => f.Sheet == source.Schema.Name && f.Column == check.Column);
                var target = urlTargets[(source.SourceRowId, field.Table)].SingleOrDefault();
                foreach (var issue in UrlMustBeReachable.Apply(check.Result.Status).Issues)
                {
                    var detail = new CandidateIssue(source.SourceRowId, issue.RuleId, field.Column, issue.Message,
                        "Quality", field.Table, field.Form, issue.ErrorKind, issue.CheckId);
                    if (target is null) issues.Add(detail);
                    else quality.Add(new(detail, field.Sheet == "學校" ? null : target.Key));
                }
            }
        }
        issues.AddRange(quality.Select(q => q.Issue));
        foreach (var item in quality)
        {
            var source = byId[item.Issue.SourceRowId];
            var values = new Dictionary<string, object?>
            {
                ["UNIVERSITY_KEY"] = ImportRowProjector.Key(relationById[source.SourceRowId].SchoolSourceRowId!, "school"),
                ["DATA_KEY"] = item.DataKey ?? (object)"", ["TABLE_NAME"] = item.Issue.LegacyTable!,
                ["ERROR_DATA_FORM"] = item.Issue.LegacyForm!, ["ERROR_DATA_KIND"] = item.Issue.LegacyKind!, ["COMMENT"] = item.Issue.Message
            };
            var candidate = projector.Candidate(source, "SBR_IMPORT_ERROR", "IMPORT_ERROR_KEY", "issue-" + candidates.Count.ToString(System.Globalization.CultureInfo.InvariantCulture), values);
            if (!Fits(candidate)) throw new InvalidOperationException("ImportIssueStorageContractMismatch");
            candidates.Add(candidate);
        }
        foreach (var candidate in candidates)
            foreach (var adjustment in storage.DescribeAdjustments(candidate))
                issues.Add(new(candidate.SourceRowId, adjustment.Code, adjustment.Column, adjustment.Message, "StorageAdjustment"));
        var dispositions = new List<CandidateDisposition>();
        foreach (var origin in package.Origins.Values)
        {
            if (origin.Disposition != "emitted")
            {
                dispositions.Add(new(origin.SourceRowId, origin.Disposition == "rejected" ? "RejectedNormalization" : origin.Disposition));
                foreach (var issue in origin.Issues) issues.Add(new(origin.SourceRowId, issue.Code, issue.Target ?? "", "來源資料無法表示於標準Excel；原文保留於provenance", "RejectedNormalization"));
            }
            else if (rejected.Contains(origin.SourceRowId)) dispositions.Add(new(origin.SourceRowId, "Rejected"));
            else if (reused.TryGetValue(origin.SourceRowId, out var representative)) dispositions.Add(new(origin.SourceRowId, "AcceptedExistingParent", representative));
            else dispositions.Add(new(origin.SourceRowId, "Accepted"));
        }
        return new(package.Scope, references.PeriodKey, candidates.AsReadOnly(), dispositions.AsReadOnly(), issues.AsReadOnly());
    }
}
