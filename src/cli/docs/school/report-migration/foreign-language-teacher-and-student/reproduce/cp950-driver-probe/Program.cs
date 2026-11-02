using System.Data;
using System.Text.Json;
using Dapper;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using Legacy=System.Data.SqlClient;
using Modern=Microsoft.Data.SqlClient;
var connection=Environment.GetEnvironmentVariable("IPWEB_SCHOOL15_CP950_CONNECTION_STRING")??throw new InvalidOperationException("Pinned loopback connection required.");
var parsed=new Modern.SqlConnectionStringBuilder(connection);
if(parsed.DataSource!="127.0.0.1,14379"||parsed.InitialCatalog!="IPWEB_SCHOOL15_20261006")throw new InvalidOperationException("Probe scope mismatch.");
const string raw="\uF9E4\uF969";const string expected="\u7406\u6578";
DataTable Table(string name){var t=new DataTable(name);t.Columns.Add("VALUE",typeof(string));t.Rows.Add(raw);return t;}
var sql="CREATE TABLE #CP950Probe([VALUE] VARCHAR(8) COLLATE Chinese_Taiwan_Stroke_CI_AS NOT NULL);";
var read="SELECT [VALUE],CONVERT(varchar(16),CONVERT(varbinary(8),[VALUE]),2) Bytes FROM #CP950Probe";
string legacyText,legacyBytes,modernText,modernBytes,sharedText,sharedBytes,castText,castBytes;
using(var c=new Legacy.SqlConnection(connection))
{
 c.Open();using(var cmd=new Legacy.SqlCommand(sql,c))cmd.ExecuteNonQuery();using(var t=Table("#CP950Probe"))using(var bulk=new Legacy.SqlBulkCopy(c,Legacy.SqlBulkCopyOptions.KeepNulls,null)){bulk.DestinationTableName=t.TableName;bulk.WriteToServer(t);}
 using var q=new Legacy.SqlCommand(read,c);using var r=q.ExecuteReader();if(!r.Read())throw new InvalidOperationException("Legacy compatibility probe missing row.");legacyText=r.GetString(0);legacyBytes=r.GetString(1);
}
using(var c=new Modern.SqlConnection(connection))
{
 c.Open();c.Execute(sql);using(var t=Table("#CP950Probe"))using(var bulk=new Modern.SqlBulkCopy(c)){bulk.DestinationTableName=t.TableName;bulk.WriteToServer(t);}var row=c.QuerySingle<(string Value,string Bytes)>(read);modernText=row.Value;modernBytes=row.Bytes;
 if(c.ExecuteScalar<int>("SELECT CONVERT(int,COLLATIONPROPERTY('Chinese_Taiwan_Stroke_CI_AS','CodePage'))")!=950)throw new InvalidOperationException("Code page differs.");
 var cast=c.QuerySingle<(string Value,string Bytes)>("SELECT v,CONVERT(varchar(16),CONVERT(varbinary(8),v),2) FROM (SELECT CONVERT(varchar(8),@Raw COLLATE Chinese_Taiwan_Stroke_CI_AS) v) s",new{Raw=raw});castText=cast.Value;castBytes=cast.Bytes;
}
using(var context=new SqlAccountingDbContext(connection))
{
 context.Connection.Execute(sql,transaction:context.Transaction);using(var t=Table("#CP950Probe"))context.BulkInsert(t);var row=context.Connection.QuerySingle<(string Value,string Bytes)>(read,transaction:context.Transaction);sharedText=row.Value;sharedBytes=row.Bytes;
 // The temporary table and its synthetic data disappear; do not touch target rows or the allocator.
}
var ok=new[]{legacyText,modernText,sharedText,castText}.All(x=>x==expected)&&new[]{legacyBytes,modernBytes,sharedBytes,castBytes}.All(x=>x=="B27ABCC6");
Console.WriteLine(JsonSerializer.Serialize(new{success=ok,endpoint=parsed.DataSource,database=parsed.InitialCatalog,sourceCodepoints=new[]{"F9E4","F969"},expectedCodepoints=new[]{"7406","6578"},expectedBytes="B27ABCC6",legacyCompatibility=new{provider=typeof(Legacy.SqlConnection).Assembly.FullName,text=legacyText,bytes=legacyBytes,formalNetFrameworkRuntime="NOT_RUN"},modern=new{provider=typeof(Modern.SqlConnection).Assembly.FullName,text=modernText,bytes=modernBytes},shared=new{text=sharedText,bytes=sharedBytes,adapter="SqlAccountingDbContext.BulkInsert"},sqlCast=new{text=castText,bytes=castBytes},temporaryTablesOnly=true},new JsonSerializerOptions{WriteIndented=true}));
return ok?0:2;
