import time
import requests
from requests.models import Response
import FileReader

setting = FileReader.GetSetting()
delayTime = 0.5 if setting == None else float(setting['delayTime'])

def delay() -> None:
    time.sleep(delayTime)

def get(url:str) -> Response:
    result = requests.get(url)
    delay()
    return result

def post(url:str, data) -> Response:
    headers={
        'Host':'udb.moe.edu.tw'
        , 'Content-Type': 'application/x-www-form-urlencoded charset=UTF-8;'
        , 'X-Requested-With': 'XMLHttpRequest'
        , 'Origin': 'https://udb.moe.edu.tw'
    }
    result = requests.post(url, headers=headers, data=data)
    delay()
    return result