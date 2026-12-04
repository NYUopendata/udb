using System.Globalization;
using IPWeb.Ulist.Domain.ExpertiseReview;
namespace IPWeb.Ulist.Application.ExpertiseReview;
public sealed record ReviewReportSource(string CaseId,int Year,string? UniversityName,string? UniversityCode,string? UnitName,string? TeacherName,string PreviousText,string CurrentText);
public sealed record ReviewReportRow(IReadOnlyList<string> Values,bool NeedsReview)
{
    public static readonly IReadOnlyList<string> Headers=Array.AsReadOnly(new[]{"案例","年度","學校","學校代碼","單位","教師姓名","去年學術專長","今年學術專長",
        "AI分類","選項機率","AI備註","備註引用原文","備註支持分類","AI需人工確認","AI處理狀態","人工分類","人工備註","需複核","複核原因"});
    public static ReviewReportRow Create(FrozenReviewCase item,string? unit,string? universityCode,Classification? classification,RemarkAggregate? remark,IReadOnlyDictionary<string,string> options)
        =>Create(new ReviewReportSource(item.CaseId,item.Source.Year,item.Source.UniversityName,universityCode,unit,item.Source.TeacherName,
            item.Source.PreviousText,item.Source.CurrentText),classification,remark,options);
    public static ReviewReportRow Create(ReviewReportSource source,Classification? classification,RemarkAggregate? remark,IReadOnlyDictionary<string,string> options)
    {
        var status=classification?.Status??"pending";var remarkStatus=remark?.Status??(status=="ok"?"pending":"skipped");
        var codes=classification?.Codes??[];var reasons=new List<string>();
        string State(string s)=>s switch{"error"=>"失敗","refusal"=>"拒答","pending"=>"未完成","skipped"=>"未執行",_=>s};
        string YesNo(bool? b)=>b is true?"是":b is false?"否":"未判定";
        if(status!="ok")reasons.Add("AI分類"+State(status));
        if(codes.Contains("REVIEW"))reasons.Add("AI分類待人工確認");
        if(codes.Contains("K"))reasons.Add("Python字數檢核超過35字，請複核");
        if(remarkStatus!="ok")reasons.Add("AI備註"+State(remarkStatus));
        if(remark?.CategorySupported is false)reasons.Add("AI備註不支持分類");
        if(remark?.NeedsReview is true)reasons.Add("AI備註要求人工確認");
        var category=codes.Count==0?"未取得分類":string.Join("、",codes)+"｜"+string.Join("；",codes.Select(c=>options.GetValueOrDefault(c,"待人工確認")));
        if(classification?.LengthCheck is {Exceeded:true} length)
            category+="（Python字數檢核："+length.ReportingLength.ToString("G",CultureInfo.InvariantCulture)+"中文字當量，超過35字）";
        static string Percent(double p)=>(p*100).ToString("F2",CultureInfo.InvariantCulture)+"%";
        var probabilities=string.Join("；",(classification?.Probabilities??new Dictionary<string,double>()).Select(x=>x.Key+"："+Percent(x.Value)));
        if(probabilities.Length==0&&classification?.Probability is double probability)probabilities=Percent(probability);
        var evidence=string.Join("；",(remark?.Evidence??[]).Select(e=>e.Field.Replace("previous_expertise","去年專長",StringComparison.Ordinal)
            .Replace("current_expertise","今年專長",StringComparison.Ordinal)+"：「"+e.Quote+"」"));
        return new(new[]{source.CaseId,source.Year.ToString(CultureInfo.InvariantCulture),source.UniversityName??"",source.UniversityCode??"",source.UnitName??"",source.TeacherName??"",
            source.PreviousText,source.CurrentText,category,probabilities,remark?.Note??(status=="ok"?"尚未生成備註":"未取得有效分類。"),evidence,
            YesNo(remark?.CategorySupported),YesNo(remark?.NeedsReview),"分類："+status+"；備註："+remarkStatus,"","",reasons.Count>0?"是":"否",string.Join("；",reasons)},reasons.Count>0);
    }
}
