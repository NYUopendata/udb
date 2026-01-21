import io
import os
setting = {}
def GetSetting(path:str='.\\Setting.txt') -> dict:
    if not setting:
        try:
            f = open(path, 'r', io.DEFAULT_BUFFER_SIZE, 'utf-8')
        except:
            return None
        for line in f.readlines():
            if line.find('#') == -1 and line.strip():
                dict = line.split(':', 1)
                key = dict[0]
                values = dict[1].strip()
                if key == 'categories':
                    setting[key] = values.split(',')
                elif key == 'parametersDict':
                    pDict = {}
                    for value in values.split(','):
                        obj = value.split('=')
                        pDict[obj[0]] = obj[1]
                    setting[key] = pDict
                else:
                    setting[key] = values
            else:
                continue
    return setting

def OpenWrite(path:str):
    try:
        return open(path, 'w', io.DEFAULT_BUFFER_SIZE, 'utf-8')
    except FileNotFoundError:
        os.mkdir(path[0:path.rindex('\\')])
        return open(path, 'w', io.DEFAULT_BUFFER_SIZE, 'utf-8')