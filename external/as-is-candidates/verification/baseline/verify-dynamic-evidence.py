"""Validate static sequence and reflection evidence without running legacy code."""
import hashlib
import json
from pathlib import Path
import re
import subprocess
import xml.etree.ElementTree as ET

ROOT = Path(__file__).resolve().parents[4]
BASE = Path(__file__).resolve().parent
data = json.loads((BASE / "dynamic-dependencies.json").read_text())
anchors = 0
for item in data["sources"] + data["definition_file_candidates"]:
    raw = (ROOT / item["path"]).read_bytes()
    assert hashlib.sha256(raw).hexdigest() == item["sha256"], item["path"]
    committed = subprocess.check_output(
        ["git", "show", data["source_revision"] + ":" + item["path"]], cwd=ROOT
    )
    assert raw == committed, item["path"]
    for anchor in item.get("anchors", []):
        assert raw.decode("utf-8-sig").splitlines()[anchor["line"] - 1].strip() == anchor["text"]
        anchors += 1

paths = sorted(p for p in subprocess.check_output(["git", "ls-files", "-z"], cwd=ROOT).decode().split("\0") if p)
assert [p for p in paths if p.endswith("DefinitionCollection.cs")] == [p["path"] for p in data["definition_file_candidates"]]
assert [p for p in paths if Path(p).stem == "_ProxyReportRead"] == data["proxy_view_tracked_paths"]

model = ROOT / data["model_source"]["path"]
assert hashlib.sha256(model.read_bytes()).hexdigest() == data["model_source"]["sha256"]
ns = "{http://schemas.microsoft.com/ado/2009/11/edm/ssdl}"
entity = next(e for e in ET.parse(model).iter(ns + "EntityType") if e.attrib["Name"] == "SYS_SEQ")
obj = data["additional_objects"]["SYS_SEQ"]
assert obj["columns"] == [p.attrib for p in entity.findall(ns + "Property")]
key = entity.find(ns + "Key")
assert obj["pk_in_ssdl"] == ([p.attrib["Name"] for p in key] if key is not None else [])
previous = json.loads((BASE / "repo-references.json").read_text())["objects"]
shared = json.loads((BASE / "shared-write-paths.json").read_text())["additional_objects"]
assert "SYS_SEQ" not in set(previous) | set(shared)
assert len(set(previous) | set(shared) | set(data["additional_objects"])) == 31
doc = BASE / "dynamic-dependencies.md"
links = re.findall(r"\[[^\]]+\]\(([^)]+)\)", doc.read_text())
for link in links:
    assert (doc.parent / link).resolve().exists(), link
assert data["acceptance"]["all_writers_complete"] is False
assert data["acceptance"]["live_database"] == "NOT_RUN"
print(json.dumps({"status": "PASS", "scope": "static evidence only", "sources": len(data["sources"]),
                  "anchors": anchors, "definition_file_candidates": len(data["definition_file_candidates"]),
                  "proxy_view_tracked_paths": data["proxy_view_tracked_paths"],
                  "known_object_union": 31, "local_links": len(links), "WI-01": "PARTIAL"}))
