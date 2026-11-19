import sys,os,subprocess
sys.path.insert(0,'external/as-is-candidates/verification/local-db')
import manage
info=manage.guard(manage.inspect());manage.endpoint();secret=manage.credentials()
def quote(v):return '"'+v.replace('"','""')+'"'
connection='Server=127.0.0.1,14339;Database=VerificationMigration;User ID='+quote(secret['username'])+';Password='+quote(secret['password'])+';Encrypt=True;TrustServerCertificate=True;Connect Timeout=5;Application Name=VerificationSqlTests'
env=dict(os.environ,VERIFICATION_SQL_CONNECTION=connection,VERIFICATION_SQL_MACHINE=info['Config']['Hostname'])
sys.exit(subprocess.run(['dotnet','test','src/verification/tests/IP.Verification.Sql.Tests/IP.Verification.Sql.Tests.csproj','--no-build','--verbosity','quiet','--filter','FullyQualifiedName~PreUploadCheckCommandTests.Deleting_current_attachment|FullyQualifiedName~PreUploadCheckCommandTests.Failed_content_cleanup|FullyQualifiedName~PreUploadCheckCommandTests.Delete_rejects_wrong_group|FullyQualifiedName~PreUploadCheckCommandTests.Delete_attachment_http|FullyQualifiedName~PreUploadCheckCommandTests.Pending_http_delete|FullyQualifiedName~PreUploadCheckCommandTests.Signed_school_can_replace|FullyQualifiedName~PreUploadCheckCommandTests.Signature_audit_crossing_deadline|FullyQualifiedName~PreUploadCheckCommandTests.Signature_late_audit_failure|FullyQualifiedName~PreUploadCheckCommandTests.Deleted_attachment_content_cannot_be_downloaded|FullyQualifiedName~PreUploadCheckCommandTests.Signed_school_applicability_change'],env=env).returncode)
