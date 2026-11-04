"""可替換的判定方法；執行器只依賴此介面與共用分類結果。"""
from typing import Protocol

from . import decision
from .predicate import PredicateMethod
from .length_check import VERSION as LENGTH_CHECK_VERSION


class DecisionMethod(Protocol):
    name: str
    version: int
    model: str
    mock_executor: str

    def make_request(self, row, context, options, *, standards=None) -> dict: ...
    def mock_response(self, payload, row) -> dict: ...
    def post_request(self, payload, api_key) -> dict: ...
    def parse_response(self, raw, payload, *, standards=None) -> dict:
        """回傳 status、code、probability、confidence、note；失敗拋 DecisionError。

        code 為單一已知類別或 REVIEW；拒答 status=refusal。
        多標籤使用 codes 清單與 probabilities 對照表；code 僅保留單選相容。
        """
        ...


class ChoiceMethod:
    name = "choice"
    version = 1
    model = decision.MODEL
    mock_executor = "MOCK/rules-v1"

    def make_request(self, row, context, options, *, standards=None):
        return decision.make_request(row, context, options, model=self.model, standards=standards)

    def mock_response(self, payload, row):
        return decision.mock_response(payload, row)

    def post_request(self, payload, api_key):
        return decision.post_request(payload, api_key)

    def parse_response(self, raw, payload, *, standards=None):
        return decision.parse_response(raw, payload, standards=standards)


METHODS: dict[str, DecisionMethod] = {"choice": ChoiceMethod(), "predicate": PredicateMethod()}


def get_method(name: str, threshold=None) -> DecisionMethod:
    try:
        if name == "predicate" and threshold is not None:
            return PredicateMethod(threshold)
        if threshold is not None:
            raise ValueError("--predicate-threshold僅適用predicate方法。")
        return METHODS[name]
    except KeyError:
        raise ValueError(f"未知判定方法：{name}") from None


def run_configuration(prepared, mode, method):
    """方法、設定與前置規則版本共同約束續跑識別。"""
    config = dict(prepared=prepared, mode=mode, model=method.model, protocol_version=1)
    if (method.name, method.version) != ("choice", 1):
        config["method"] = dict(name=method.name, version=method.version)
    if hasattr(method, "settings"):
        config["settings"] = method.settings
    config["length_check_version"] = LENGTH_CHECK_VERSION
    return config
