"""
篩選器解析抽象類別
"""

from abc import ABC, abstractmethod
from entities import SelectFilter


class FilterParser(ABC):
    
    def __init__(self, requester, logger, setting: dict):
        self.requester = requester
        self.logger = logger
        self.setting = setting
    
    @abstractmethod
    def parse(self, soup, url: str):
        pass
