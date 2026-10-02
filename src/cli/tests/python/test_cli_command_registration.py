"""Merge regression: Program must retain every domain's public command."""
from pathlib import Path
import re


def test_program_registers_all_domain_commands_once():
    cli = Path(__file__).resolve().parents[2] / "src/IPWeb.AccountingImport.Cli"
    registered = re.findall(r"(\w+Command)\.Run\(", (cli / "Program.cs").read_text())
    declared = set()
    for source in (cli / "CommandLine").glob("*Command.cs"):
        declared.update(re.findall(r"public static class (\w+Command)\b", source.read_text()))
    assert "InstitutionalEvaluationCommand" in declared
    assert "StudbDropoutCommand" in declared
    assert "TeacherTeachingRatioCommand" in declared
    assert len(registered) == len(set(registered))
    assert set(registered) == declared
