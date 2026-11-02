# 校6獨立審查範圍

實作者 school_normalization，審查者 root。核對原件147列及110/111/112年度映射、固定15欄、manifest與原格完整性、既有缺值0及明空失敗、rounding規則、查詢與clock行為。直接openpyxl原件推導expected，不匯入normalizer或實作者oracle，核對JSON、兩輪SQL及回滾重試。確認架構gate及SHA在SQL前通過。
