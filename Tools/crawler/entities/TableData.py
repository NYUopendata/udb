class TableData:
    def __init__(self, name:str, url:str):
        self.name = name
        self.url = url
        self.filterUrl = url.replace('Index', 'Filter')