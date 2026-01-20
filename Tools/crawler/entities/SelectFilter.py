class SelectFilter:
    def __init__(self, name:str, chtName:str, options:list[str], chtOptions:list[str]):
        self.name = name
        self.chtName = chtName
        self.options = options
        self.chtOptions = chtOptions