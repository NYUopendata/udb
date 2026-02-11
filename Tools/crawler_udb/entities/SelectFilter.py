"""
下拉選單篩選器類別
"""


class SelectFilter:
    """篩選器實體（符合 ARCHITECTURE.md 規格）"""
    def __init__(self, name: str, chtName: str, options: list, chtOptions: list):
        self.name = name              # 篩選器 ID（如 ddlYearList）
        self.chtName = chtName        # 中文名稱（如 學年度）
        self.options = options        # value 列表（如 ['113', '112', '111']）
        self.chtOptions = chtOptions  # 顯示文字列表（如 ['113', '112', '111']）
    
    def __repr__(self) -> str:
        return f"SelectFilter(name='{self.name}', label='{self.chtName}', options={len(self.options)})"
