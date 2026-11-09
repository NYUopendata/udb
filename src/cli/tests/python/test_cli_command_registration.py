"""Merge regression: Program must reach every public command handler, including explicit sub-dispatch."""
from pathlib import Path
import re


def test_program_registers_all_domain_commands_once():
    cli = Path(__file__).resolve().parents[2] / "src/IPWeb.ReportImport.Cli"
    registered = re.findall(r"(\w+Command)\.Run\(", (cli / "Program.cs").read_text())
    declared = set()
    calls = {}
    for source in (cli / "CommandLine").glob("*Command.cs"):
        text = source.read_text()
        classes = re.findall(r"public static class (\w+Command)\b", text)
        declared.update(classes)
        for name in classes:
            calls[name] = set(re.findall(r"(\w+Command)\.Run\(", text))
    assert "InstitutionalEvaluationCommand" in declared
    assert "StudbDropoutCommand" in declared
    assert "TeacherTeachingRatioCommand" in declared
    assert len(registered) == len(set(registered))
    reached = set(registered)
    pending = list(registered)
    while pending:
        for target in calls.get(pending.pop(), set()) - reached:
            reached.add(target)
            pending.append(target)
    assert reached == declared
