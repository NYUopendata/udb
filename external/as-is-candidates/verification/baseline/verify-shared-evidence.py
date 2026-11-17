"""Verify static evidence only; performs no DB or application operations."""
import hashlib
import json
from pathlib import Path
import re
import subprocess
import xml.etree.ElementTree as ET

ROOT = Path(__file__).resolve().parents[4]
BASE = Path(__file__).resolve().parent
data = json.loads((BASE / "shared-write-paths.json").read_text())

sources = {item["path"]: item for item in data["sources"]}
anchors = 0
for item in sources.values():
    raw = (ROOT / item["path"]).read_bytes()
    assert hashlib.sha256(raw).hexdigest() == item["sha256"], item["path"]
    committed = subprocess.check_output(
        ["git", "show", data["source_revision"] + ":" + item["path"]], cwd=ROOT
    )
    assert raw == committed, "Source differs from recorded Git revision: " + item["path"]
    lines = raw.decode("utf-8-sig").splitlines()
    for anchor in item["anchors"]:
        assert lines[anchor["line"] - 1].strip() == anchor["text"], anchor
        anchors += 1

assert len(data["chains"]) == 9
assert len({chain["id"] for chain in data["chains"]}) == 9
for chain in data["chains"]:
    controller = (ROOT / chain["controller"]).read_text(encoding="utf-8-sig")
    service = (ROOT / chain["service"]).read_text(encoding="utf-8-sig")
    repository = (ROOT / chain["repository"]).read_text(encoding="utf-8-sig")
    assert chain["controller_parent"] + "<" in controller
    assert chain["object"] in controller
    assert chain["object"] in service and chain["audit_object"] in service
    assert "RepositoryBase<" + chain["object"] + ">" in repository
    assert "RepositoryBase<" + chain["audit_object"] + ">" in repository

model = ROOT / data["model_source"]["path"]
assert hashlib.sha256(model.read_bytes()).hexdigest() == data["model_source"]["sha256"]
ns = "{http://schemas.microsoft.com/ado/2009/11/edm/ssdl}"
entities = {e.attrib["Name"]: e for e in ET.parse(model).iter(ns + "EntityType")}
previous = json.loads((BASE / "repo-references.json").read_text())
assert set(previous["objects"]).isdisjoint(data["additional_objects"])
assert len(set(previous["objects"]) | set(data["additional_objects"])) == 30
for name, item in data["additional_objects"].items():
    entity = entities[name]
    assert item["columns"] == [p.attrib for p in entity.findall(ns + "Property")]
    key = entity.find(ns + "Key")
    assert item["pk_in_ssdl"] == ([p.attrib["Name"] for p in key] if key is not None else [])

document = BASE / "shared-dependencies.md"
links = re.findall(r"\[[^\]]+\]\(([^)]+)\)", document.read_text())
for link in links:
    assert (document.parent / link).resolve().exists(), link
assert data["acceptance"]["all_writers_complete"] is False
assert data["acceptance"]["live_database"] == "NOT_RUN"
assert data["acceptance"]["independent_review"] == "NOT_RUN"
print(json.dumps({"status": "PASS", "scope": "static evidence only",
                  "sources": len(sources), "anchors": anchors, "chains": 9,
                  "additional_model_objects": 9, "known_object_union": 30,
                  "local_links": len(links), "WI-01": "PARTIAL"}))
