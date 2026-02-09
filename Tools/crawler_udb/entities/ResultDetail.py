"""
篩選條件明細實體類別
"""


class ResultDetail:
    def __init__(self, filterName: str, filterValue: str, dataCount: int) -> None:
        self.filterName = filterName
        self.filterValue = filterValue
        self.dataCount = dataCount

    def __eq__(self, o: object) -> bool:
        """比對兩個 ResultDetail 物件是否相等"""
        if type(o) != ResultDetail:
            return False
        target: ResultDetail = o
        return (self.filterName == target.filterName and 
                self.filterValue == target.filterValue and 
                self.dataCount == target.dataCount)
    
    def __repr__(self) -> str:
        return f"ResultDetail(filter='{self.filterName}', value='{self.filterValue}', count={self.dataCount})"
