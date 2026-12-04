import contextlib
import io
from pathlib import Path
import tempfile
import unittest
from unittest.mock import patch

from test_experiment import cli, prepare, source_fixture
from expertise.dataset import digest
from expertise.methods import METHODS, ChoiceMethod


class AlternativeMethod(ChoiceMethod):
    """只供測試：不同請求格式與解析器，沿用相同執行流程。"""
    name = "test-alternative"
    mock_executor = "MOCK/test-alternative"

    def make_request(self, row, context, options, *, standards=None):
        return {"case": row["case_id"]}

    def mock_response(self, payload, row):
        return {"id": payload["case"], "classification": "B"}

    def parse_response(self, raw, payload, *, standards=None):
        return dict(status="ok", code=raw["classification"], probability=None,
                    confidence=None, note="測試替代方法")


class MethodTests(unittest.TestCase):
    def test_alternative_method_runs_remarks_export_and_resumes_in_isolation(self):
        with tempfile.TemporaryDirectory() as directory:
            path = Path(directory)
            cli.write_json(path / "prepared.json", prepare(source_fixture(), count=8))
            command = ["run", "--mode", "mock", "--output", str(path)]
            method = AlternativeMethod()
            with patch.dict(METHODS, {method.name: method}), \
                 patch("urllib.request.build_opener", side_effect=AssertionError("offline")), \
                 contextlib.redirect_stdout(io.StringIO()):
                self.assertEqual(cli.main(command), 0)
                original = (path / "mock/results.json").read_bytes()
                alternate = command + ["--method", method.name]
                self.assertEqual(cli.main(alternate), 0)
                output = path / "mock" / method.name
                self.assertTrue((output / "results.xlsx").exists())
                self.assertEqual(len(cli.read_json(output / "remarks/results.json")), 8)
                self.assertTrue(all(r["code"] == "B" for r in cli.read_json(output / "results.json")))
                with patch.object(method, "mock_response", side_effect=AssertionError("must resume")):
                    self.assertEqual(cli.main(alternate), 0)
                self.assertEqual(original, (path / "mock/results.json").read_bytes())
                with patch.object(method, "version", 2), contextlib.redirect_stderr(io.StringIO()):
                    self.assertEqual(cli.main(alternate), 1)

    def test_legacy_manifest_rejected_after_length_rule_added(self):
        with tempfile.TemporaryDirectory() as directory:
            path = Path(directory)
            prepared = prepare(source_fixture(), count=8)
            cli.write_json(path / "prepared.json", prepared)
            (path / "mock").mkdir()
            signature = digest(dict(prepared=prepared, mode="mock", model=ChoiceMethod.model, protocol_version=1))
            cli.write_json(path / "mock/run.json", dict(signature=signature))
            with contextlib.redirect_stdout(io.StringIO()), contextlib.redirect_stderr(io.StringIO()), \
                 patch("urllib.request.build_opener", side_effect=AssertionError("offline")):
                self.assertEqual(cli.main(["run", "--mode", "mock", "--output", str(path)]), 1)


if __name__ == "__main__":
    unittest.main()
