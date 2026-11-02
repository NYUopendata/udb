using System.Data;
using System.Text.Json;
using Dapper;
using Microsoft.Data.SqlClient;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
var connection=Environment.GetEnvironmentVariable("IPWEB_SCHOOL16_IDENTITY_CONNECTION_STRING")??throw new InvalidOperationException("Missing private connection");
var builder=new SqlConnectionStringBuilder(connection);
if(builder.DataSource!="127.0.0.1,14380"||builder.InitialCatalog!="IPWEB_SCHOOL16_20261006")throw new InvalidOperationException("Wrong scope");
using var context=new SqlAccountingDbContext(connection);
context.Connection.Execute("CREATE TABLE #School16IdentityProbe (rpt_seq int IDENTITY(1,1) NOT NULL PRIMARY KEY, payload int NOT NULL)",transaction:context.Transaction);
var table=new DataTable("#School16IdentityProbe");table.Columns.Add("rpt_seq",typeof(int));table.Columns.Add("payload",typeof(int));table.Rows.Add(0,10);table.Rows.Add(999,20);
context.BulkInsert(table);
var actual=context.Connection.Query<(int Id,int Payload)>("SELECT rpt_seq,payload FROM #School16IdentityProbe ORDER BY rpt_seq",transaction:context.Transaction).ToArray();
if(!actual.SequenceEqual(new[]{(1,10),(2,20)}))throw new InvalidOperationException("Shared bulk kept supplied identity values");
Console.WriteLine(JsonSerializer.Serialize(new{success=true,endpoint=builder.DataSource,database=builder.InitialCatalog,temporaryTableOnly=true,suppliedIds=new[]{0,999},generatedIds=actual.Select(x=>x.Id).ToArray(),defaultBulkWithoutKeepIdentity=true,formalMetadata="NOT_VERIFIED"}));
// Dispose rolls back the private temporary table. The report table and SEQ are never touched.
