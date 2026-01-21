import os
import logging
from datetime import datetime

class Logger:
    def __init__(self) -> None:
        FORMAT = '%(asctime)s %(levelname)s: %(message)s'
        DATE_FORMAT = '%Y/%m/%d %H:%M:%S'
        fileName = '.\\log\\{datetime}_log.log'.format(datetime=datetime.now().strftime('%Y%m%d_%H%M%S'))
        try:
            logging.basicConfig(level=logging.DEBUG, filename=fileName, filemode='w', format=FORMAT, datefmt=DATE_FORMAT, encoding='utf-8')
        except FileNotFoundError:
            os.mkdir(fileName[0:fileName.rindex('\\')])
            logging.basicConfig(level=logging.DEBUG, filename=fileName, filemode='w', format=FORMAT, datefmt=DATE_FORMAT, encoding='utf-8')
    
    def print(self, msg:str, needLog:bool=True) -> None:
        print(msg)
        if needLog:
            logging.debug(msg)
    
    def clearScreen(self) -> None:
        os.system('cls')