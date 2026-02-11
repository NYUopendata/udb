"""
表冊結果實體類別
定義表冊數據結構與比對邏輯
"""

from entities.ResultDetail import ResultDetail


class Result:
    def __init__(self, tableName: str) -> None:
        self.tableName = tableName
        self.shortTableName = tableName.split('.')[0]
        
        # 根據表冊編號第一個字判斷類別
        firstChar = tableName[0:1]
        categoryMap = {
            '學': '學生類',
            '教': '教職類',
            '研': '研究類',
            '校': '校務類',
            '財': '財務類',
            '評': '校務評鑑'
        }
        self.category = categoryMap.get(firstChar, '未分類')
        
        self.shortCategory = self.shortTableName if self.shortTableName.find('-') == -1 else self.shortTableName.split('-')[0]
        self.details: list[ResultDetail] = []

    def addDetail(self, filterName: str, filterValue: str, dataCount: int) -> None:
        """新增篩選條件明細"""
        self.details.append(ResultDetail(filterName=filterName, filterValue=filterValue, dataCount=dataCount))

    def __eq__(self, o: object) -> bool:
        """比對兩個 Result 物件是否相等"""
        if type(o) != Result:
            return False
        target: Result = o
        result: bool = True
        result = result and self.tableName == target.tableName
        result = result and len(self.details) == len(target.details)
        for detail in self.details:
            result = result and len(list(filter(lambda targetDetail: targetDetail == detail, target.details))) == 1
        return result
    
    def __repr__(self) -> str:
        return f"Result(tableName='{self.tableName}', category='{self.category}', details={len(self.details)})"
