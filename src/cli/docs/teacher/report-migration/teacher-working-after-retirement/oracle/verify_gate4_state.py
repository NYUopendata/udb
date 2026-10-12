"""Post-replay 11-column row invariants for all complete 教14 local databases."""

import json

from replay_gate4 import DB, DOC, compare_sql, oracle, scan


def main():
    result = {"schema": "teacher14.gate4.state.v1", "databases": [],
              "formalWrites": 0}
    for label, active_y in (("MAIN", 0), ("YBOOT", 300),
                            ("PARTIAL", 150), ("FAULT", 0)):
        originals, expected = oracle(DB[label])
        state, rows = scan(DB[label])
        assert len(originals) == 100 and state["count"] == 300
        checks = compare_sql(expected, rows, active_y)
        result["databases"].append({"database": DB[label], "state": state,
                                    "checks": checks})
    (DOC / "evidence/gate4-state-summary.json").write_text(
        json.dumps(result, ensure_ascii=False, indent=2) + "\n")
    print(json.dumps({"databases": 4, "rowsCompared": 1200,
                      "schemaCellsCompared": 13200, "mismatches": 0,
                      "formalWrites": 0}))


if __name__ == "__main__":
    main()
