"""
表冊元資料類別
"""


class TableData:
    def __init__(self, name: str, url: str):
        self.name = name
        self.url = url
        self.filterUrl = url.replace('Index', 'Filter')
    
    def __repr__(self) -> str:
        return f"TableData(name='{self.name}', url='{self.url}')"
