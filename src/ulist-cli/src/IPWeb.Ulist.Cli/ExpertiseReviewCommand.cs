using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using IPWeb.Ulist.Application.ExpertiseReview;
using IPWeb.Ulist.Infrastructure.ExpertiseReview;
namespace IPWeb.Ulist.Cli;

public static class ExpertiseReviewCommand
{
    private static readonly JsonSerializerOptions Json=new(){PropertyNamingPolicy=JsonNamingPolicy.CamelCase,UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,
        Converters={new JsonStringEnumConverter(allowIntegerValues:false)}};
    public static async Task<int> RunAsync(string[] args,TextWriter output,TextWriter error,CancellationToken ct=default)
    {
        int Write(string status,int code){output.WriteLine(JsonSerializer.Serialize(new{Status=status}));return code;}
        try
        {
            if(args.Length==0||args is ["--help"])
            {output.WriteLine("ulist expertise-review <prepare|run|status|export|import-python> --help");return 0;}
            if(args[0]=="import-python")return await LegacyPythonImportCommand.RunAsync(args[1..],output,ct);
            var action=args[0];
            var required=action switch
            {
                "prepare"=>new[]{"--year","--section","--source","--batch","--expected-count","--actor","--connection-env"},
                "run"=>["--run-key","--actor","--artifact-dir","--connection-env"],
                "status" or "export"=>["--run-key","--connection-env"],
                _=>throw new ArgumentException()
            };
            if(args is [_,"--help"])
            {
                output.WriteLine("ulist expertise-review "+action+" "+string.Join(" ",required.Select(x=>x+" <value>"))+(action=="run"?" [--retry-unknown <confirmation.json>]":action=="export"?" [--output <review.xlsx>] [--overwrite]":""));
                output.WriteLine(action=="prepare"?"分類與備註設定由部署檔載入；批次以逗號分隔，筆數必須精確符合。"
                    :action=="run"?"沿用RUN快照；原始收據寫入明示目錄，未知呼叫須以確認檔指定attempt及原因。":action=="export"?"唯讀產生內部review Excel；預設自動化學術專長審查結果.xlsx，明示覆寫才備份後替換，零HTTP。":"唯讀狀態；案例、job與逐次費用分列，未知費用不當成零。");
                return 0;
            }
            var options=new Dictionary<string,string>(StringComparer.Ordinal);
            for(var i=1;i<args.Length;i++)
            {
                var key=args[i];
                if(action=="export"&&key=="--overwrite")
                {if(!options.TryAdd(key,"true"))throw new ArgumentException();continue;}
                if(i+1>=args.Length||(!required.Contains(key)&&!(action=="run"&&key=="--retry-unknown")&&!(action=="export"&&key=="--output"))
                    ||string.IsNullOrWhiteSpace(args[i+1])||!options.TryAdd(key,args[++i]))throw new ArgumentException();
            }
            if(required.Any(x=>!options.ContainsKey(x)))throw new ArgumentException();
            ReviewScope? scope=null;
            if(action=="prepare")
            {
                var year=int.Parse(options["--year"],NumberStyles.None,CultureInfo.InvariantCulture);
                var count=int.Parse(options["--expected-count"],NumberStyles.None,CultureInfo.InvariantCulture);
                var batches=options["--batch"].Split(',');
                if(year<1||count<0||options["--section"] is not ("first" or "second" or "third")
                    ||options["--source"] is not ("HEDB" or "TVEDB" or "all")||batches.Any(x=>string.IsNullOrWhiteSpace(x)||x!=x.Trim()))throw new ArgumentException();
                scope=new(year,options["--section"],options["--source"],batches,count);
            }
            else if(options["--run-key"] is not {Length:64} key||key.Any(x=>x is not (>= '0' and <= '9' or >= 'a' and <= 'f')))throw new ArgumentException();
            if(options.TryGetValue("--actor",out var actor)&&(actor.Length>12||actor!=actor.Trim()||actor.Any(char.IsControl)))throw new ArgumentException();
            var connection=Environment.GetEnvironmentVariable(options["--connection-env"]);
            if(string.IsNullOrWhiteSpace(connection))return Write("ConfigurationUnavailable",3);
            StoredReviewRun run;
            if(action=="prepare")
            {
                ReviewSettings settings;ReviewRules rules;
                try
                {
                    settings=ReviewSettingsFile.Load(AppContext.BaseDirectory);
                    var path=Environment.GetEnvironmentVariable("ULIST_REVIEW_RULES_FILE")??Path.Combine(AppContext.BaseDirectory,"config","expertise-review-rules.json");
                    rules=Load<ReviewRules>(path);ReviewPreparation.ValidateInputs(scope!,settings,rules);
                }
                catch(Exception ex) when(ex is ArgumentException or IOException or UnauthorizedAccessException or JsonException)
                {return Write("ConfigurationUnavailable",3);}
                run=await new SqlReviewPreparationService(connection).PrepareAsync(scope!,settings,rules,actor!,ct);
            }
            else
            {
                var legacy=await new SqlLegacyPythonImportStore(connection).FindByKeyAsync(options["--run-key"],ct);
                if(legacy is not null)
                {
                    if(action=="run")return Write("LegacyRunNotExecutable",3);
                    if(action=="status")
                    {output.WriteLine(JsonSerializer.Serialize(LegacyPythonReviewPresentation.Summary(legacy)));return 0;}
                    try
                    {
                        var receipt=await new ReviewWorkbook().PublishAsync(legacy,options.GetValueOrDefault("--output","自動化學術專長審查結果.xlsx"),options.ContainsKey("--overwrite"),ct);
                        output.WriteLine(JsonSerializer.Serialize(new{Status="Exported",legacy.RunId,RunKey=legacy.Snapshot.RunKey,Receipt=receipt}));return 0;
                    }
                    catch(ReviewExportConflictException){return Write("ExportExists",6);}
                    catch(OperationCanceledException){throw;}
                    catch(Exception ex) when(ex is not OutOfMemoryException){return Write("ReportPending",5);}
                }
                run=await new SqlReviewRunStore(connection).FindByKeyAsync(options["--run-key"],ct)??throw new ArgumentException();
            }
            if(action=="export")
            {
                try
                {
                    var snapshot=await new SqlReviewExportQuery(connection).ReadAsync(run,ct);
                    var receipt=await new ReviewWorkbook().PublishAsync(snapshot,options.GetValueOrDefault("--output","自動化學術專長審查結果.xlsx"),options.ContainsKey("--overwrite"),ct);
                    output.WriteLine(JsonSerializer.Serialize(new{Status="Exported",run.RunId,RunKey=run.Snapshot.RunKey,Receipt=receipt}));return 0;
                }
                catch(ReviewExportConflictException){return Write("ExportExists",6);}
                catch(OperationCanceledException){throw;}
                catch(Exception ex) when(ex is not OutOfMemoryException){return Write("ReportPending",5);}
            }
            if(action=="run")
            {
                var confirmations=options.TryGetValue("--retry-unknown",out var path)?Load<ReviewUnknownRetry[]>(path):[];
                var apiKey=Environment.GetEnvironmentVariable("OPENAI_API_KEY");
                if(run.Status!="Completed"&&run.Results.Count>0&&(string.IsNullOrWhiteSpace(apiKey)||apiKey.Any(c=>char.IsWhiteSpace(c)||char.IsControl(c))))
                    return Write("ConfigurationUnavailable",3);
                var artifacts=new ReviewArtifactStore(options["--artifact-dir"]);
                using var transport=new DeferredTransport();
                await using var lease=await new SqlReviewRunLeaseProvider(connection).AcquireAsync(run.RunId,ct);
                var coordinator=new ReviewRunCoordinator(lease,artifacts,new SqlReviewAttemptStore(lease,artifacts),new SqlReviewResultStore(lease,artifacts),
                    new ReviewAttemptEvaluator(artifacts),transport,new ReviewRunRequests(),new SqlReviewRunStateStore(lease));
                var result=await coordinator.RunAsync(run,actor!,unknownRetries:confirmations,ct:ct);
                output.WriteLine(JsonSerializer.Serialize(new{Status=result.Status.ToString(),run.RunId,RunKey=run.Snapshot.RunKey,Result=result,
                    Settings=ReviewPreparation.ParseSettings(run.Snapshot.SettingsJson)},new JsonSerializerOptions{Converters={new JsonStringEnumConverter()}}));
                return result.Status switch{ReviewRunStatus.Completed=>0,ReviewRunStatus.Partial=>2,ReviewRunStatus.Cancelled=>130,_=>4};
            }
            output.WriteLine(JsonSerializer.Serialize(await new SqlReviewRunSummary(connection).ReadAsync(run,ct)));return 0;
        }
        catch(ReviewCommitOutcomeUnknownException ex){output.WriteLine(JsonSerializer.Serialize(new{Status="CommitOutcomeUnknown",ex.RunKey}));return 4;}
        catch(Exception ex) when(ex is ReviewAttemptCommitUnknownException or ReviewResultCommitUnknownException or ReviewRunStateCommitUnknownException)
        {return Write("CommitOutcomeUnknown",4);}
        catch(InvalidDataException ex) when(ex.Message is "ExpertiseReview.LegacyReportChanged" or "ExpertiseReview.LegacyEvidenceChanged" or "ExpertiseReview.LegacyImportConflict")
        {return Write("ReviewConflict",6);}
        catch(ReviewRunBusyException){return Write("RunBusy",6);}
        catch(ReviewRunLeaseLostException){return Write("RunLeaseLost",6);}
        catch(ReviewAttemptConflictException){return Write("ReviewConflict",6);}
        catch(OperationCanceledException){return Write("Cancelled",130);}
        catch(Exception ex) when(ex is ArgumentException or FormatException or OverflowException or JsonException)
        {return Write("InvalidArguments",3);}
        catch(Exception ex) when(ex is not OutOfMemoryException)
        {await error.WriteLineAsync("ExpertiseReview.OperationFailed");return Write("OperationFailed",4);}
    }
    private static T Load<T>(string path)
    {
        var bytes=File.ReadAllBytes(path);using var doc=JsonDocument.Parse(bytes);Check(doc.RootElement);
        return JsonSerializer.Deserialize<T>(bytes,Json)??throw new ArgumentException();
        static void Check(JsonElement element)
        {
            if(element.ValueKind==JsonValueKind.Object)
            {
                var names=new HashSet<string>(StringComparer.Ordinal);
                foreach(var p in element.EnumerateObject()){if(!names.Add(p.Name))throw new JsonException();Check(p.Value);}
            }
            else if(element.ValueKind==JsonValueKind.Array)foreach(var x in element.EnumerateArray())Check(x);
        }
    }
    private sealed class DeferredTransport : IReviewTransport,IDisposable
    {
        private ReviewHttpTransport? transport;
        public Task<ReviewHttpExchange> SendAsync(ReviewStage stage,ReadOnlyMemory<byte> body,int timeoutSeconds,CancellationToken ct=default)
        {
            lock(this)transport??=ReviewHttpTransport.Create(Environment.GetEnvironmentVariable("OPENAI_API_KEY")??throw new ArgumentException("ExpertiseReview.ApiKeyMissing"));
            return transport.SendAsync(stage,body,timeoutSeconds,ct);
        }
        public void Dispose()=>transport?.Dispose();
    }
}
