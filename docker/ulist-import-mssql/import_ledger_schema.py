"""Load the canonical three-table installer and unchanged container trace schema."""
from pathlib import Path
import pymssql

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[1]
CORE_PATH = ROOT / 'core/operations/database/ulist/001-create-import-batch-core.sql'


def load():
    core = CORE_PATH.read_text()
    definitions = core.split('-- BEGIN CORE TABLE DEFINITIONS\n', 1)[1].split('-- END CORE TABLE DEFINITIONS', 1)[0].strip()
    compatibility = (HERE / '02-import-ledger.sql').read_text().split('\n', 1)[1]
    previous, suffix = compatibility.split('CREATE TABLE dbo.ULIST_IMPORT_SOURCE_RESULT', 1)
    if definitions != previous.strip():
        raise ValueError('CoreSchemaCompatibilityDrift')
    return core, 'CREATE TABLE dbo.ULIST_IMPORT_SOURCE_RESULT' + suffix + '\n' + (ROOT / 'core/operations/database/ulist/002-create-batch-operation.sql').read_text()


def verify_installation_failures(connection, core):
    """Called only after runner proves fresh loopback container identity and marker."""
    with connection.cursor() as cursor:
        cursor.execute("SELECT DB_NAME(),CONVERT(nvarchar(50),value) FROM sys.extended_properties WHERE class=0 AND name=N'UlistAcceptancePurpose'")
        if cursor.fetchall() != [('UlistSchemaAcceptance', 'schema-write')]:
            raise ValueError('ContainerMarkerRequired')
        def count():
            cursor.execute("SELECT COUNT(*) FROM sys.objects WHERE schema_id=SCHEMA_ID('dbo') AND name IN ('ULIST_IMPORT_BATCH','ULIST_IMPORT_SELECTION','ULIST_IMPORT_ROW_MAP')")
            return cursor.fetchone()[0]
        if count() != 0:
            raise ValueError('FreshCoreSchemaRequired')
        # Runtime failure after the first CREATE must roll back that persistent table.
        fault = core.replace('CREATE TABLE dbo.ULIST_IMPORT_SELECTION',
                             "THROW 51042, 'SyntheticCoreInstallFailure', 1;\nCREATE TABLE dbo.ULIST_IMPORT_SELECTION", 1)
        try:
            cursor.execute(fault)
        except pymssql.Error as error:
            assert error.args[0] == 51042, 'UnexpectedInstallerFault'
        else:
            raise AssertionError('InstallerFaultNotRaised')
        assert count() == 0, 'PartialCoreSchemaSurvivedFailure'
        cursor.execute('SELECT @@TRANCOUNT')
        assert cursor.fetchone()[0] == 0, 'InstallerTransactionLeaked'
        # Even a conflicting non-table object must be preserved and rejected.
        cursor.execute('CREATE VIEW dbo.ULIST_IMPORT_ROW_MAP AS SELECT 1 AS SyntheticMarker')
        try:
            try:
                cursor.execute(core)
            except pymssql.Error as error:
                assert error.args[0] == 51041, 'UnexpectedExistingObjectError'
            else:
                raise AssertionError('ExistingObjectWasNotRejected')
            assert count() == 1, 'InstallerChangedPartialExistingSchema'
            cursor.execute('SELECT SyntheticMarker FROM dbo.ULIST_IMPORT_ROW_MAP')
            assert cursor.fetchone()[0] == 1
        finally:
            cursor.execute('DROP VIEW dbo.ULIST_IMPORT_ROW_MAP')
    return dict(mid_install_failure_rolled_back=True, conflicting_object_preserved=True)
