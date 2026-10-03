import json
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[2] / "tools" / "excel"))
from workbook_normalization.orchestrator import profile_from_config


def test_research_profile_uses_its_own_artifact_identity(tmp_path):
    config = tmp_path / "research.json"
    config.write_text(json.dumps({"schema": "ipweb.research.normalization-config.v1"}))
    profile = profile_from_config(config)
    assert profile.manifest_schema == "ipweb.research.normalized-sheet.v1"
    assert profile.batch_schema == "ipweb.research.normalization-batch-result.v1"
    assert profile.validation_schema == "ipweb.research.normalization-validation.v1"


def test_existing_profiles_are_not_relabelled(tmp_path):
    for name, version in [("accounting", "v2"), ("student", "v1")]:
        config = tmp_path / f"{name}.json"
        config.write_text(json.dumps({"schema": f"ipweb.{name}.normalization-config.v1"}))
        assert profile_from_config(config).manifest_schema == f"ipweb.{name}.normalized-sheet.{version}"
