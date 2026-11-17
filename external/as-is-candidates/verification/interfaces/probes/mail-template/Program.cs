using System.Text.Json;
using IP_Web.Domain.Common.Email;
using IP_Web.Domain.Common.Email.Interface;
using IP_Web.Domain.Common.Email.Template;

// This is a characterization of the linked legacy template, not a new API test.
// EmailService is deliberately excluded: this assembly cannot invoke its Send().
IEmailNotification notification = new OpenDataVerifyUndoNotify(new ContactInfo
{
    Name = "Synthetic school contact",
    Email = "school@example.invalid",
    Subject = "Synthetic reminder"
}) { From = "sender@example.invalid" };

var results = new List<object>();
var failures = 0;
Check("attachment_getter_throws", () => _ = notification.DownloadFile);
Check("attachment_setter_throws", () => notification.DownloadFile = "unused");
Console.WriteLine(JsonSerializer.Serialize(new
{
    evidenceLevel = "ISOLATED_LEGACY_TEMPLATE_CHARACTERIZATION",
    status = failures == 0 ? "PASS" : "FAIL",
    cases = results,
    smtpInvocations = 0,
    databaseConnections = 0,
    limitations = new[]
    {
        "Only the original template, interface and ContactInfo are compiled with a configuration stub.",
        "Does not execute EmailService.Send, ASP.NET endpoints or deployed .NET Framework behavior.",
        "A PASS confirms the legacy exception, not successful delivery or new API acceptance."
    }
}, new JsonSerializerOptions { WriteIndented = true }));
return failures == 0 ? 0 : 1;

void Check(string id, Action action)
{
    string actual;
    try
    {
        action();
        actual = "NO_EXCEPTION";
    }
    catch (Exception ex)
    {
        actual = ex.GetType().FullName;
    }
    var passed = actual == typeof(NotImplementedException).FullName;
    if (!passed) failures++;
    results.Add(new { id, expected = "System.NotImplementedException", actual, passed });
}
