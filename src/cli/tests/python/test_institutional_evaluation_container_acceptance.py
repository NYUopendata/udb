import argparse
import importlib.util
import json
import sys
import tempfile
import unittest
from pathlib import Path
from types import SimpleNamespace
from unittest.mock import patch


REPO_ROOT = Path(__file__).resolve().parents[4]
PROFILE_SCRIPTS = REPO_ROOT / "core" / "operations" / "institutional-evaluation-import" / "scripts"
BASELINE_SCRIPT = PROFILE_SCRIPTS / "generate_tvedb_cycle2_container_baseline.py"
VERIFIER_SCRIPT = REPO_ROOT / "src" / "cli" / "tools" / "acceptance" / "verify_institutional_evaluation_mssql_acceptance.py"
PREVIEW_SCRIPT = PROFILE_SCRIPTS / "run_tvedb_cycle2_container_replacement_preview.py"
PRODUCTION_REPLACEMENT_SCRIPT = PROFILE_SCRIPTS / "run_tvedb_cycle2_production_replacement.py"
REPLACEMENT_PROCEDURE = (
    REPO_ROOT
    / "core"
    / "operations"
    / "database"
    / "institutional-evaluation"
    / "20260831_sird_institutional_evaluation_replace_active_batch.sql"
)


def load_module(name: str, path: Path):
    if str(path.parent) not in sys.path:
        sys.path.insert(0, str(path.parent))
    spec = importlib.util.spec_from_file_location(name, path)
    module = importlib.util.module_from_spec(spec)
    sys.modules[name] = module
    spec.loader.exec_module(module)
    return module


class InstitutionalEvaluationContainerBaselineTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.generator = load_module("generate_tvedb_cycle2_container_baseline", BASELINE_SCRIPT)

    def test_gwt_baseline_renderer_emits_73_universities_and_365_active_rows(self):
        source_rows = []
        baseline_rows = []
        values = ("-", "-", "-", "-", "尚待確認")
        for index in range(73):
            code = f"{index + 1:04d}"
            source_rows.append({"code": code, "name": f"測試學校{index + 1}", "values": values})
            baseline_rows.append({"code": code, "name": f"測試學校{index + 1}", "values": values})

        sql = self.generator.render_sql(source_rows, baseline_rows)

        self.assertIn("UT-0001", sql)
        self.assertIn("UT-0073", sql)
        self.assertIn("B00000000000", sql)
        self.assertIn("B0000000016C", sql)
        self.assertIn("Expected 365 active institutional-evaluation baseline rows", sql)
        self.assertIn("UPDATE dbo.SYS_SEQ SET NOW_VALUE = 0", sql)

    def test_gwt_database_name_normalization_matches_varchar_production_representation(self):
        self.assertEqual("長庚科技大學", self.generator.normalize_database_name("⾧庚科技大學"))


class InstitutionalEvaluationContainerVerifierTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.verifier = load_module("verify_institutional_evaluation_mssql_acceptance", VERIFIER_SCRIPT)

    def test_gwt_semantic_comparison_ignores_runtime_timestamp_but_detects_value_drift(self):
        expected = [{column: "x" for column in self.verifier.OUTPUT_COLUMNS}]
        actual = [{column: "x" for column in self.verifier.OUTPUT_COLUMNS}]
        expected[0]["TRX_DATE"] = "<runtime>"
        actual[0]["TRX_DATE"] = "2026/08/31 12:34:56"

        mismatches = []
        self.verifier.compare_rows("sample", expected, actual, mismatches)
        self.assertEqual([], mismatches)

        actual[0]["VALUE"] = "different"
        self.verifier.compare_rows("sample", expected, actual, mismatches)
        self.assertEqual("VALUE", mismatches[0]["column"])

    def test_gwt_sqlcmd_uses_container_secret_without_putting_password_in_host_argv(self):
        args = argparse.Namespace(container="accounting-import-mssql", user="sa", database="IPWEB_ACCOUNTING_IT")
        completed = SimpleNamespace(returncode=0, stdout="", stderr="")

        with patch.object(self.verifier.subprocess, "run", return_value=completed) as runner:
            self.verifier.run_sqlcmd(args, "SELECT 1;")

        command = runner.call_args.args[0]
        self.assertIn('$MSSQL_SA_PASSWORD', " ".join(command))
        self.assertNotIn("host-secret-must-not-appear", command)


class InstitutionalEvaluationContainerReplacementPreviewTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.preview = load_module("run_tvedb_cycle2_container_replacement_preview", PREVIEW_SCRIPT)

    def test_gwt_sqlcmd_uses_container_secret_and_markers_have_unique_variables(self):
        args = argparse.Namespace(container="accounting-import-mssql", user="sa", database="IPWEB_ACCOUNTING_IT")
        command = self.preview.sqlcmd_base(args)

        self.assertIn('$MSSQL_SA_PASSWORD', " ".join(command))
        self.assertNotIn("host-secret-must-not-appear", command)

        inside = self.preview.marker_query("IE_PREVIEW_INSIDE")
        after = self.preview.marker_query("IE_PREVIEW_AFTER")
        self.assertIn("@ie_preview_inside_total", inside)
        self.assertIn("@ie_preview_after_total", after)
        self.assertNotIn("@ie_preview_inside_total", after)


class InstitutionalEvaluationProductionReplacementRunnerTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.runner = load_module(
            "run_tvedb_cycle2_production_replacement", PRODUCTION_REPLACEMENT_SCRIPT
        )

    def test_gwt_procedure_body_and_server_normalized_definition_have_governed_hashes(self):
        body = self.runner.procedure_body(REPLACEMENT_PROCEDURE)
        server_definition = body.replace(
            "CREATE OR ALTER PROCEDURE", "CREATE   PROCEDURE", 1
        )

        self.assertFalse(body.rstrip().endswith("GO"))
        self.assertEqual(
            "7a84a87c5f7b59e80f53a556e076b15f1b5a9905e072a387328981e58b4c7570",
            self.runner.sha256_bytes(body.encode("utf-8")),
        )
        self.assertEqual(
            self.runner.canonical_procedure_definition(body),
            self.runner.canonical_procedure_definition(server_definition),
        )

    def test_gwt_connection_parser_preserves_secret_without_printing_or_truncating_equals(self):
        parsed = self.runner.parse_connection_string(
            "Data Source=db-100;Initial Catalog=HEIP_114_PRODUCTION;"
            "User ID=operator;Password=secret=value;Encrypt=True;"
        )

        self.assertEqual("db-100", parsed["server"])
        self.assertEqual("HEIP_114_PRODUCTION", parsed["database"])
        self.assertEqual("operator", parsed["user"])
        self.assertEqual("secret=value", parsed["password"])

    def test_gwt_failed_post_commit_verification_keeps_commit_recoverable(self):
        pending = {
            "transaction_outcome": "commit",
            "post_commit_verification_status": "pending",
            "inside_transaction": {
                "target_rows_sha256": "target-inside",
                "patch_logs_sha256": "logs-inside",
                "view_sha256": "view-inside",
            },
            "persistent_production_side_effects": True,
            "success": False,
        }

        failed = self.runner.mark_post_commit_verification_failed(
            pending, RuntimeError("new connection unavailable")
        )

        self.assertEqual("commit", failed["transaction_outcome"])
        self.assertEqual("failed", failed["post_commit_verification_status"])
        self.assertTrue(failed["persistent_production_side_effects"])
        self.assertTrue(failed["requires_new_connection_state_audit"])
        self.assertFalse(failed["success"])
        self.assertEqual(
            {
                "target_rows_sha256": "target-inside",
                "patch_logs_sha256": "logs-inside",
                "view_sha256": "view-inside",
            },
            self.runner.committed_reference_hashes(failed),
        )

    def test_gwt_non_committed_receipt_cannot_drive_independent_verification(self):
        with self.assertRaisesRegex(RuntimeError, "not a committed operation"):
            self.runner.committed_reference_hashes(
                {"transaction_outcome": "not_confirmed"}
            )

    def test_gwt_failed_post_commit_verification_uses_inside_transaction_hashes(self):
        receipt = {
            "transaction_outcome": "commit",
            "post_commit_verification_status": "failed",
            "inside_transaction": {
                "target_rows_sha256": "target-inside",
                "patch_logs_sha256": "logs-inside",
                "view_sha256": "view-inside",
            },
            "after_commit_new_connection": {
                "target_rows_sha256": "target-observed-during-failure",
                "patch_logs_sha256": "logs-observed-during-failure",
                "view_sha256": "view-observed-during-failure",
            },
        }

        self.assertEqual(
            {
                "target_rows_sha256": "target-inside",
                "patch_logs_sha256": "logs-inside",
                "view_sha256": "view-inside",
            },
            self.runner.committed_reference_hashes(receipt),
        )

    def test_gwt_commit_acknowledgement_is_persisted_before_verification_and_failure_keeps_it(self):
        pending = {
            "transaction_outcome": "commit",
            "post_commit_verification_status": "pending",
            "inside_transaction": {
                "target_rows_sha256": "target-inside",
                "patch_logs_sha256": "logs-inside",
                "view_sha256": "view-inside",
            },
            "success": False,
        }
        with tempfile.TemporaryDirectory() as directory:
            path = Path(directory) / "commit.json"

            acknowledged = self.runner.persist_commit_acknowledgement(path, pending)

            persisted = json.loads(path.read_text(encoding="utf-8"))
            self.assertEqual("pending", persisted["post_commit_verification_status"])
            self.assertEqual("commit", persisted["transaction_outcome"])
            self.assertIn("committed_at", acknowledged)

            post_commit_error = self.runner.post_commit_verification_error(
                path, acknowledged, RuntimeError("new connection unavailable")
            )

            persisted = json.loads(path.read_text(encoding="utf-8"))
            self.assertIsInstance(
                post_commit_error, self.runner.PostCommitVerificationError
            )
            self.assertEqual("failed", persisted["post_commit_verification_status"])
            self.assertEqual("commit", persisted["transaction_outcome"])


if __name__ == "__main__":
    unittest.main()
