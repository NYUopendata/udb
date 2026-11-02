"""Technical guards for the report-specific schema gates sharing lookup policy."""
import inspect
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[2] / 'tools' / 'acceptance'))
import research_industry_acceptance as industry
import research_intellectual_property_acceptance as intellectual


def test_research_schema_gates_use_source_candidates_not_presentation_state():
    for module in (industry, intellectual):
        source = inspect.getsource(module.IsolatedSql.schema_gate)
        assert 'SBRD' not in source and 'CURRENT' not in source
        assert 'SELECT DISTINCT RIGHT' in source
        assert 'u.UNIVERSITY_NAME [name]' in source
        assert "u.ACTIVE='Y'" in source and "u.IS_OLD<>'Y'" in source
