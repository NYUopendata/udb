# 業務表冊與 migration 統一看板

此檔由 `src/cli/tools/render_report_migration.py` 產生。業務關係為candidate；既有狀態從原看板讀取，此來源版本仍待核對。

本檢視包含 261 組單位表冊；完整索引有 33 份契約、32 個command、54 個原工作項目。

[Excel完整對照](output/report-migration-matrix.xlsx) · [整合入口](README.md)

| 單位 | 報表類別 | 表冊名稱 | 歷年來源112／113／114 | 對應狀態 | 既有migration狀態 | CLI command |
| --- | --- | --- | --- | --- | --- | --- |
| 學基庫 | 學生類 | 休學學生後續就學狀態追蹤 | 有／有／有 | 已列migration待辦 | CLI_PENDING；ERD_READY；INVENTORIED；SOURCE_CANDIDATE_FOUND |  |
| 學基庫 | 學生類 | 在學學生數（按學制班別） | 有／有／有 | 已列migration待辦 | CLI_PENDING；ERD_READY；INVENTORIED；SOURCE_CANDIDATE_FOUND |  |
| 學基庫 | 學生類 | 學16.學士班以下就學穩定率-以「校(含學制班別)」統計 | 有／有／有 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-stat-student-retention-rate-statistics import |
| 學基庫 | 學生類 | 退學學生後續就學狀態追蹤 | 有／有／有 | 已列migration待辦 | CLI_PENDING；ERD_READY；INVENTORIED；SOURCE_CANDIDATE_FOUND |  |
| 技專校庫 | 一覽表／主管資料 | 學院主管資料 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 技專校庫 | 一覽表／主管資料 | 系所主管資料 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 技專校庫 | 一覽表／主管資料 | 行政主管資料 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 技專校庫 | 一覽表／學校基本資料 | 學校基本資料 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 技專校庫 | 一覽表／學校基本資料 | 學校沿革 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 技專校庫 | 一覽表／學校基本資料 | 校區資料 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 技專校庫 | 一覽表／教師資料 | 系聘教師資料 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 技專校庫 | 一覽表／教師資料 | 行政單位教師資料 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 技專校庫 | 一覽表／教師資料 | 院聘教師資料 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 技專校庫 | 一覽表／系所資料 | 學院及系所資料 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 技專校庫 | 一覽表／系所資料 | 系所學制班別資料 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 技專校庫 | 一覽表／網址資料 | 單位網址 | 未見檔案／未見檔案／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 技專校庫 | 一覽表／網址資料 | 學校網址 | 未見檔案／未見檔案／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 技專校庫 | 一覽表／網址資料 | 學系網址 | 未見檔案／未見檔案／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 技專校庫 | 一覽表／行政單位資料 | 行政單位資料 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 技專校庫 | 學生類 | 學10.日間學制修讀雙聯學制學生數-以「系(所)」統計 | 有／有／有 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-sird-joint-dual-degree-students-statistics import |
| 技專校庫 | 學生類 | 學11.學校辦理國際合作與交流資料表-以「校」統計 | 有／有／有 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-sird-international-university-cooperation import |
| 技專校庫 | 學生類 | 學13-1.於學年底處於休學狀態之人數-以「系(所)」統計 (111學年度起) | 有（含X／待補版本）／僅X標記／僅X標記 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-stat-suspend-student-statistics import |
| 技專校庫 | 學生類 | 學13-2.於學年底處於休學狀態之人數-以「校(含學制班別)」統計 (111學年度起) | 有（含X／待補版本）／未見檔案／僅X標記 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-stat-suspend-student-statistics import |
| 技專校庫 | 學生類 | 學14-1.退學人數-以「系(所)」統計 (111學年度起) | 有（含X／待補版本）／僅X標記／僅X標記 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-stat-drop-out-student-statistics import |
| 技專校庫 | 學生類 | 學14-2.退學人數-以「校(含學制班別)」統計 (111學年度起) | 有（含X／待補版本）／未見檔案／僅X標記 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-stat-drop-out-student-statistics import |
| 技專校庫 | 學生類 | 學15.在學學生參與競賽、論文出版等成效-以「校(含學制班別)」統計 | 有／有／有 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-sird-participation-statistics import |
| 技專校庫 | 學生類 | 學17.獎助生及勞僱型學生兼任助理人數-以「校」統計 | 有（含X／待補版本）／僅X標記／僅X標記 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-moe-part-time-student-assistant import |
| 技專校庫 | 學生類 | 學18.學校執行工讀及生活助學金情形-以「校」統計 | 有（含X／待補版本）／僅X標記／僅X標記 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-moe-part-time-student-assistant-implementation import |
| 技專校庫 | 學生類 | 學19.兼任助理平均每月支給金額人數統計表-以「校」統計 | 有（含X／待補版本）／僅X標記／僅X標記 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-moe-part-time-student-assistant-avg-salary import |
| 技專校庫 | 學生類 | 學2-1.畢業生數及其取得輔系、雙主修資格人數-以「系(所)」統計 | 有／有／有 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-stat-student-statistics import |
| 技專校庫 | 學生類 | 學2-3.畢業授予學位之中英文名稱及人數表-以「系(所)」統計 | 有／有／有 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-sird-college-grand-people-statistics-and-degree-info import |
| 技專校庫 | 學生類 | 學2-4.畢業碩、博士學位論文資料-以「系(所)」統計 | 有／有／有 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-sird-graudated-master-and-doctorate-thesis import |
| 技專校庫 | 學生類 | 學3-5.畢業境外生數-以「系(所)」統計 | 有（含X／待補版本）／有／有（含X／待補版本） | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-stat-foreign-student-statistics import |
| 技專校庫 | 學生類 | 學3-6.畢業境外生數-以「校(含學制班別)」統計 | 有（含X／待補版本）／有／有（含X／待補版本） | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 技專校庫 | 學生類 | 學3-7.境外學位生數(依身分類別呈現)-以「校(含學制班別)」統計 | 有（含X／待補版本）／有／有（含X／待補版本） | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-stat-foreign-student-statistics import |
| 技專校庫 | 學生類 | 學4.日間學士班以下申請延長修業年限之延修生數-以「系(所)」統計 | 有／有／有 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-sird-delay-graduation-statistics import |
| 技專校庫 | 學生類 | 學5.日間學制本國學生出國進修交流人數-以「系(所)」統計(每年3月、10月) | 有／有／有 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-sird-continuing-education-and-exchange-students-statistics import |
| 技專校庫 | 學生類 | 學6.修讀校際選課人次-以「系(所)」統計 | 有／有／有 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-sird-study-situation-statistics import |
| 技專校庫 | 學生類 | 學7.修讀輔系人次-以「系(所)」統計 | 有／有／有 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-sird-study-situation-statistics import |
| 技專校庫 | 學生類 | 學8.修讀雙主修人次-以「系(所)」統計 | 有／有／有 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-sird-study-situation-statistics import |
| 技專校庫 | 學生類 | 學9.學校雙聯合作案件數-以「系(所)」統計 | 有／有／有 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-sird-joint-dual-degree-students-statistics import |
| 技專校庫 | 教職類 | 教13.私立學校兼任教師鐘點費-以「校」統計 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 技專校庫 | 教職類 | 教4-1.專任教師每週授課時數-以「系(所)」統計 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 技專校庫 | 教職類 | 教7.專任教師升等通過人數及其通過比率-以「校」統計 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 技專校庫 | 教職類 | 教8.專、兼任輔導人員數-以「校」統計 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 技專校庫 | 教職類／原始明細 | 專兼任教師明細表 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 技專校庫 | 校務類 | 校1-1.本國籍日間學士班以下學費、雜費收費基準-以「系(所)」統計 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 技專校庫 | 校務類 | 校10.獲弱勢學生助學計畫補助之受惠學生人數及其比率-以「校」統計 | 未見檔案／未見檔案／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 技專校庫 | 校務類 | 校11.學校以「自籌經費」提供學生之助學金額-以「校」統計 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 技專校庫 | 校務類 | 校13.私立學校法人董事、監察人名單及其任期資訊-以「校」統計 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 技專校庫 | 校務類 | 校14.學校課程、採購及校務資訊公開網址-以「校」統計 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 技專校庫 | 校務類 | 校15.學校開設全外語授課之院、系所、學位學程-以「系(所)」統計 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 技專校庫 | 校務類 | 校2.日間學士班以下專業必、選修實際開設學分數-以「系(所)」統計 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 技專校庫 | 校務類 | 校3.日間學士班以下畢業學分結構-以「系(所)」統計 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 技專校庫 | 校務類／原始明細 | 弱勢學生助學措施及補助經費明細 | 未見檔案／未見檔案／有 | 名稱候選待確認 | 尚未盤入migration |  |
| 技專校庫 | 研究類 | 研1.學校承接各單位資助「各類計畫經費」及其每師平均承接金額-以「校」統計 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 技專校庫 | 研究類 | 研2.學校承接各單位資助「產學合作」計畫經費及其每師平均承接金額-以「校」統計 | 未見檔案／未見檔案／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 技專校庫 | 研究類 | 研3.學校申請專利、新品種及授權件數-以「校」統計 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 技專校庫 | 研究類 | 研4.學校各種智慧財產權衍生運用總金額-以「校」統計 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 技專校庫 | 研究類 | 研5.專任教師獲資助「學術研究」計畫經費及其每師平均承接金額-以「校」統計 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 技專校庫 | 研究類 | 研6.學校衍生企業-以「校」統計 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 技專校庫 | 研究類 | 研7.學校合作企業新事業部門-以「校」統計 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 高教校庫 | 一覽表／主管資料 | 學院主管資料 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 高教校庫 | 一覽表／主管資料 | 系所主管資料 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 高教校庫 | 一覽表／主管資料 | 行政主管資料 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 高教校庫 | 一覽表／學校基本資料 | 學校基本資料 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 高教校庫 | 一覽表／學校基本資料 | 學校沿革 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 高教校庫 | 一覽表／學校基本資料 | 校區資料 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 高教校庫 | 一覽表／教師資料 | 系聘教師資料 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 高教校庫 | 一覽表／教師資料 | 行政單位教師資料 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 高教校庫 | 一覽表／教師資料 | 院聘教師資料 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 高教校庫 | 一覽表／系所資料 | 學院及系所資料 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 高教校庫 | 一覽表／系所資料 | 系所學制班別資料 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 高教校庫 | 一覽表／網址資料 | 單位網址 | 未見檔案／未見檔案／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 高教校庫 | 一覽表／網址資料 | 學校網址 | 未見檔案／未見檔案／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 高教校庫 | 一覽表／網址資料 | 學系網址 | 未見檔案／未見檔案／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 高教校庫 | 一覽表／行政單位資料 | 行政單位資料 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 高教校庫 | 學生類 | 學10.日間學制修讀雙聯學制學生數-以「系(所)」統計 | 有／有／有 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-sird-joint-dual-degree-students-statistics import |
| 高教校庫 | 學生類 | 學11.學校辦理國際合作與交流資料表-以「校」統計 | 有／有／有 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-sird-international-university-cooperation import |
| 高教校庫 | 學生類 | 學13-1.於學年底處於休學狀態之人數-以「系(所)」統計 (111學年度起) | 有（含X／待補版本）／僅X標記／僅X標記 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-stat-suspend-student-statistics import |
| 高教校庫 | 學生類 | 學13-2.於學年底處於休學狀態之人數-以「校(含學制班別)」統計 (111學年度起) | 有（含X／待補版本）／僅X標記／僅X標記 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-stat-suspend-student-statistics import |
| 高教校庫 | 學生類 | 學14-1.退學人數-以「系(所)」統計 (111學年度起) | 有（含X／待補版本）／僅X標記／僅X標記 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-stat-drop-out-student-statistics import |
| 高教校庫 | 學生類 | 學14-2.退學人數-以「校(含學制班別)」統計 (111學年度起) | 有（含X／待補版本）／僅X標記／僅X標記 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-stat-drop-out-student-statistics import |
| 高教校庫 | 學生類 | 學15.在學學生參與競賽、論文出版等成效-以「校(含學制班別)」統計 | 有／有／有 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-sird-participation-statistics import |
| 高教校庫 | 學生類 | 學17.獎助生及勞僱型學生兼任助理人數-以「校」統計 | 有（含X／待補版本）／僅X標記／僅X標記 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-moe-part-time-student-assistant import |
| 高教校庫 | 學生類 | 學18.學校執行工讀及生活助學金情形-以「校」統計 | 有（含X／待補版本）／僅X標記／僅X標記 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-moe-part-time-student-assistant-implementation import |
| 高教校庫 | 學生類 | 學19.兼任助理平均每月支給金額人數統計表-以「校」統計 | 有（含X／待補版本）／僅X標記／僅X標記 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-moe-part-time-student-assistant-avg-salary import |
| 高教校庫 | 學生類 | 學2-1.畢業生數及其取得輔系、雙主修資格人數-以「系(所)」統計 | 有／有／有（含X／待補版本） | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-stat-student-statistics import |
| 高教校庫 | 學生類 | 學2-3.畢業授予學位之中英文名稱及人數表-以「系(所)」統計 | 有／有／有 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-sird-college-grand-people-statistics-and-degree-info import |
| 高教校庫 | 學生類 | 學2-4.畢業碩、博士學位論文資料-以「系(所)」統計 | 有／有／有 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-sird-graudated-master-and-doctorate-thesis import |
| 高教校庫 | 學生類 | 學20.學生實習情形-以「系(所)」統計 | 有（含X／待補版本）／僅X標記／僅X標記 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-internship-situation import |
| 高教校庫 | 學生類 | 學21.學生實習機構及權益保障-以「系(所)」統計 | 有（含X／待補版本）／僅X標記／僅X標記 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-internship-institution import |
| 高教校庫 | 學生類 | 學3-5.畢業境外生數-以「系(所)」統計 | 有（含X／待補版本）／僅X標記／僅X標記 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-stat-foreign-student-statistics import |
| 高教校庫 | 學生類 | 學3-6.畢業境外生數-以「校(含學制班別)」統計 | 有（含X／待補版本）／僅X標記／僅X標記 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 高教校庫 | 學生類 | 學3-7.境外學位生數(依身分類別呈現)-以「校(含學制班別)」統計 | 有（含X／待補版本）／僅X標記／僅X標記 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-stat-foreign-student-statistics import |
| 高教校庫 | 學生類 | 學4.日間學士班以下申請延長修業年限之延修生數-以「系(所)」統計 | 有／有／有 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-sird-delay-graduation-statistics import |
| 高教校庫 | 學生類 | 學5.日間學制本國學生出國進修交流人數-以「系(所)」統計(每年3月、10月) | 有／有／有 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-sird-continuing-education-and-exchange-students-statistics import |
| 高教校庫 | 學生類 | 學6.修讀校際選課人次-以「系(所)」統計 | 有／有／有 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-sird-study-situation-statistics import |
| 高教校庫 | 學生類 | 學7.修讀輔系人次-以「系(所)」統計 | 有／有／有 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-sird-study-situation-statistics import |
| 高教校庫 | 學生類 | 學8.修讀雙主修人次-以「系(所)」統計 | 有／有／有 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-sird-study-situation-statistics import |
| 高教校庫 | 學生類 | 學9.學校雙聯合作案件數-以「系(所)」統計 | 有／有／有 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-sird-joint-dual-degree-students-statistics import |
| 高教校庫 | 教職類 | 教13.私立學校兼任教師鐘點費-以「校」統計 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 高教校庫 | 教職類 | 教19.專任教師基本授課時數-以「校」統計 | 有（含X／待補版本）／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 高教校庫 | 教職類 | 教20-1.專任教師實際授課時數大於規定職級之基本授課時數情形-以「系(所)」統計 | 有（含X／待補版本）／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 高教校庫 | 教職類 | 教21-1.專任教師減授授課時數情形-以「系(所)」統計 | 有（含X／待補版本）／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 高教校庫 | 教職類 | 教4-1.專任教師每週授課時數-以「系(所)」統計 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 高教校庫 | 教職類 | 教7.專任教師升等通過人數及其通過比率-以「校」統計 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 高教校庫 | 教職類 | 教8.專、兼任輔導人員數-以「校」統計 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 高教校庫 | 教職類／原始明細 | 專兼任教師明細表 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 高教校庫 | 校務類 | 校1-1.本國籍日間學士班以下學費、雜費收費基準-以「系(所)」統計 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 高教校庫 | 校務類 | 校10.獲弱勢學生助學計畫補助之受惠學生人數及其比率-以「校」統計 | 有（含X／待補版本）／有（含X／待補版本）／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 高教校庫 | 校務類 | 校11.學校以「自籌經費」提供學生之助學金額-以「校」統計 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 高教校庫 | 校務類 | 校12.學雜費減免人數-以「校」統計 | 有（含X／待補版本）／有（含X／待補版本）／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 高教校庫 | 校務類 | 校13.私立學校法人董事、監察人名單及其任期資訊-以「校」統計 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 高教校庫 | 校務類 | 校14.學校課程、採購及校務資訊公開網址-以「校」統計 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 高教校庫 | 校務類 | 校15.學校開設全外語授課之院、系所、學位學程-以「系(所)」統計 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 高教校庫 | 校務類 | 校2.日間學士班以下專業必、選修實際開設學分數-以「系(所)」統計 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 高教校庫 | 校務類 | 校3.日間學士班以下畢業學分結構-以「系(所)」統計 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 高教校庫 | 研究類 | 研1.學校承接各單位資助「各類計畫經費」及其每師平均承接金額-以「校」統計 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 高教校庫 | 研究類 | 研3.學校申請專利、新品種及授權件數-以「校」統計 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 高教校庫 | 研究類 | 研4.學校各種智慧財產權衍生運用總金額-以「校」統計 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 高教校庫 | 研究類 | 研5.專任教師獲資助「學術研究」計畫經費及其每師平均承接金額-以「校」統計 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 高教校庫 | 研究類 | 研6.學校衍生企業-以「校」統計 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 高教校庫 | 研究類 | 研7.學校合作企業新事業部門-以「校」統計 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 教育部人事室 | 教職類 | 教14.公立學校、政府機關(構)退休再任私立學校人數-以「校」統計 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 教育部人事室 | 教職類 | 教15.兼任教師聘任情形-以「校」統計 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 教育部人事室 | 教職類 | 教16.兼任教師不予再聘理由-以「校」統計 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 教育部人事室 | 教職類 | 教17.私立學校調整學術研究加給情形-以「校」統計 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 教育部人事室 | 教職類 | 教18.私立學校積欠教師薪資情形-以「校」統計 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 教育部人事室 | 教職類 | 教9. 私立學校編制內專任教師平均支給數額與公立學校支給數額比較表-以「校」統計 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 教育部技職司 | 學生類 | 學17.獎助生及勞僱型學生兼任助理人數-以「校」統計 | 未見檔案／有／有 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-moe-part-time-student-assistant import |
| 教育部技職司 | 學生類 | 學18.學校執行工讀及生活助學金情形-以「校」統計 | 未見檔案／有／有 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-moe-part-time-student-assistant-implementation import |
| 教育部技職司 | 學生類 | 學19.兼任助理平均每月支給金額人數統計表-以「校」統計 | 未見檔案／有／有 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-moe-part-time-student-assistant-avg-salary import |
| 教育部技職司 | 學生類 | 學20.學生實習情形-以「系(所)」統計 | 有／有／有 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-internship-situation import |
| 教育部技職司 | 學生類 | 學21.學生實習機構及權益保障-以「系(所)」統計 | 有／有／有 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-internship-institution import |
| 教育部技職司 | 教職類 | 教1-3.專任教師數-以「校(編制內外)」統計 | 未見檔案／僅X標記／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 教育部技職司 | 教職類 | 教1-4.專任教師數-以「校(編制內外、年齡組別)」統計 | 未見檔案／僅X標記／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 教育部技職司 | 教職類 | 教1-5.專任教師數-以「校(編制內外、學位別)」統計 | 未見檔案／僅X標記／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 教育部技職司 | 教職類 | 教10. 編制外專任教師平均支給數額與公立學校支給數額比較表-以「校」統計 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 教育部技職司 | 教職類 | 教11.編制外專任教師數及其比率-以「校」統計 (112學年度起) | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 教育部技職司 | 教職類 | 教12. 學校學術主管不符合聘任資格統計表-以「校」統計 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 教育部技職司 | 教職類 | 教13.私立學校兼任教師鐘點費-以「校」統計 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 教育部技職司 | 教職類 | 教19.專任教師基本授課時數-以「校」統計 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 教育部技職司 | 教職類 | 教20-1.專任教師實際授課時數大於規定職級之基本授課時數情形-以「系(所)」統計 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 教育部技職司 | 教職類 | 教21-1.專任教師減授授課時數情形-以「系(所)」統計 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 教育部技職司 | 校務類 | 校1-2.日間學士班以下學費、雜費收費基準-以「學院」統計 (111學年度起) | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 教育部技職司 | 校務類 | 校10.獲弱勢學生助學計畫補助之受惠學生人數及其比率-以「校」統計 | 未見檔案／未見檔案／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 教育部技職司 | 校務類 | 校12.學雜費減免人數-以「校」統計 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 教育部技職司 | 校務類 | 校16.私立學校校長、董事會成員之配偶及三親等任職學校人數-以「校」統計 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 教育部技職司 | 校務類 | 校17.學校課程數由專兼任教師授課數及其比率-以「校」統計 | 有／有／有 | 已有業務表冊對應的command | CLI_DONE；DISCOVERED | ipweb-import teacher-teaching-ratio import |
| 教育部技職司 | 校務類 | 校4.日間學士班以下學校課程授課人數及其比率-以「校(含學制班別)」統計 | 未見檔案／未見檔案／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 教育部技職司 | 研究類 | 研1.學校承接各單位資助「各類計畫經費」及其每師平均承接金額-以「校」統計 | 未見檔案／未見檔案／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 教育部技職司 | 研究類 | 研2.學校承接各單位資助「產學合作」計畫經費及其每師平均承接金額-以「校」統計 | 未見檔案／未見檔案／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 教育部高教司 | 學生類 | 學17.獎助生及勞僱型學生兼任助理人數-以「校」統計 | 未見檔案／有／有 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-moe-part-time-student-assistant import |
| 教育部高教司 | 學生類 | 學18.學校執行工讀及生活助學金情形-以「校」統計 | 未見檔案／有／有 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-moe-part-time-student-assistant-implementation import |
| 教育部高教司 | 學生類 | 學19.兼任助理平均每月支給金額人數統計表-以「校」統計 | 未見檔案／有／有 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-moe-part-time-student-assistant-avg-salary import |
| 教育部高教司 | 學生類 | 學20.學生實習情形-以「系(所)」統計 | 有／有／有 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-internship-situation import |
| 教育部高教司 | 學生類 | 學21.學生實習機構及權益保障-以「系(所)」統計 | 有／有／有 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-internship-institution import |
| 教育部高教司 | 教職類 | 教10. 編制外專任教師平均支給數額與公立學校支給數額比較表-以「校」統計 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 教育部高教司 | 教職類 | 教11.編制外專任教師數及其比率-以「校」統計 (112學年度起) | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 教育部高教司 | 教職類 | 教12. 學校學術主管不符合聘任資格統計表-以「校」統計 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 教育部高教司 | 教職類 | 教13.私立學校兼任教師鐘點費-以「校」統計 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 教育部高教司 | 教職類 | 教19.專任教師基本授課時數-以「校」統計 | 有／有／未見檔案 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 教育部高教司 | 教職類 | 教20-1.專任教師實際授課時數大於規定職級之基本授課時數情形-以「系(所)」統計 | 有／有／未見檔案 | 名稱候選待確認 | 尚未盤入migration |  |
| 教育部高教司 | 教職類 | 教20-2.專任教師實際授課時數大於規定職級之基本授課時數情形-以「校」統計 | 有／未見檔案／未見檔案 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 教育部高教司 | 教職類 | 教21-1.專任教師減授授課時數情形-以「系(所)」統計 | 有／有／未見檔案 | 名稱候選待確認 | 尚未盤入migration |  |
| 教育部高教司 | 教職類 | 教8.專、兼任輔導人員數-以「校」統計 | 未見檔案／未見檔案／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 教育部高教司 | 校務類 | 校10.獲弱勢學生助學計畫補助之受惠學生人數及其比率-以「校」統計 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 教育部高教司 | 校務類 | 校12.學雜費減免人數-以「校」統計 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 教育部高教司 | 校務類 | 校16.私立學校校長、董事會成員之配偶及三親等任職學校人數-以「校」統計 | 有／有／未見檔案 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 教育部高教司 | 校務類 | 校17.學校課程數由專兼任教師授課數及其比率-以「校」統計 | 有／有／有 | 已有業務表冊對應的command | CLI_DONE；DISCOVERED | ipweb-import teacher-teaching-ratio import |
| 教育部統計處 | 學生類 | 學1-1.正式學籍在學學生人數-以「系(所)」統計 | 有／有／有 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-stat-student-statistics import |
| 教育部統計處 | 學生類 | 學12-1.新生(含境外生)註冊率-以「系(所)」統計 | 有／有／有 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-stat-department-registration-rate-statistics import |
| 教育部統計處 | 學生類 | 學12-2.新生(含境外生)註冊率-以「校(含學制班別)」統計 | 有／有／有 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-stat-system-registration-rate-statistics import |
| 教育部統計處 | 學生類 | 學12-3.新生(含境外生)註冊率-以「校」統計 | 有／有／有 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-stat-university-registration-rate-statistics import |
| 教育部統計處 | 學生類 | 學13-1.於學年底處於休學狀態之人數-以「系(所)」統計 (111學年度起) | 有／有／有 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-stat-suspend-student-statistics import |
| 教育部統計處 | 學生類 | 學14-1.退學人數-以「系(所)」統計 (111學年度起) | 有／有／有 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-stat-drop-out-student-statistics import |
| 教育部統計處 | 學生類 | 學2-1.畢業生數及其取得輔系、雙主修資格人數-以「系(所)」統計 | 有／有／有 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-stat-student-statistics import |
| 教育部統計處 | 學生類 | 學3-1.境外學位生數及其在學比率-以「系(所)」統計 | 有／有／有 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-stat-foreign-student-statistics import |
| 教育部統計處 | 學生類 | 學3-2.外國學生數及其在學比率-以「系(所)」統計 | 有／有／有 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-stat-foreign-student-statistics import |
| 教育部統計處 | 學生類 | 學3-3.僑生、港澳生數及其在學比率-以「系(所)」統計 | 有／有／有 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-stat-foreign-student-statistics import |
| 教育部統計處 | 學生類 | 學3-4.大陸地區來臺學位生數及其在學比率-以「系(所)」統計 | 有／有／有 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-stat-foreign-student-statistics import |
| 教育部統計處 | 學生類 | 學3-5.畢業境外生數-以「系(所)」統計 | 有／有／有 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-stat-foreign-student-statistics import |
| 教育部統計處 | 學生類 | 學3-7.境外學位生數(依身分類別呈現)-以「校(含學制班別)」統計 | 有／有／有 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-stat-foreign-student-statistics import |
| 教育部統計處 | 教職類 | 教1-2.專任教師數-以「校」統計 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 教育部統計處 | 教職類 | 教1-3.專任教師數-以「校(編制內外)」統計 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 教育部統計處 | 教職類 | 教1-4.專任教師數-以「校(編制內外、年齡組別)」統計 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 教育部統計處 | 教職類 | 教1-5.專任教師數-以「校(編制內外、學位別)」統計 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 教育部統計處 | 教職類 | 教5.日間學制生師比-以「校」統計 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 教育部統計處 | 教職類 | 教6.近3學年度專任教師數增減比率-以「校」統計 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 教育部統計處 | 教職類／原始明細 | 專兼任教師整合數據 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 教育部統計處 | 校務類 | 校5.圖書館統計-以「校」統計 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 教育部統計處 | 校務類 | 校6.近3學年度學校購買圖書資料費及其每生平均經費-以「校」統計 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 教育部統計處 | 校務類 | 校7.校舍及校地面積-以「校」統計 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 教育部統計處 | 校務類 | 校8.提供學生住宿人數及其比率-以「校」統計 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 教育部統計處 | 校務類 | 校9.提供一年級學生住宿人數及其比率-以「校」統計 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 教育部會計處 | 財務類 | 財1-1.國立學校可用資金、本年度現金增減情形-以「校」統計 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 教育部會計處 | 財務類 | 財1-2.國立學校學雜費收入占總收入比率-以「校」統計 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 教育部會計處 | 財務類 | 財1-3.國立學校負債占總資產比率-以「校」統計 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 教育部會計處 | 財務類 | 財1-4.國立學校財務報表公告網址 | 有／未見檔案／未見檔案 | 已有業務表冊對應的command | CLI_DONE；NORMALIZATION_READY | ipweb-import web-address import |
| 教育部會計處 | 財務類 | 財1-5.國立學校財務相關比率-以「校」統計 | 有／未見檔案／未見檔案 | 已有業務表冊對應的command | CLI_DONE；NORMALIZATION_READY | ipweb-import related-ratio import |
| 教育部會計處 | 財務類 | 財1-6.查核國立各校財務狀況結果及追蹤辦理情形-以「校」統計 | 有／未見檔案／未見檔案 | 已有業務表冊對應的command | CLI_DONE；NORMALIZATION_READY | ipweb-import financial-situation import |
| 教育部會計處 | 財務類 | 財2-1.私立學校可用資金、本學年現金增減情形-以「校」統計 | 有／有／有 | 已有業務表冊對應的command | CLI_DONE；NORMALIZATION_READY | ipweb-import cash-flows import |
| 教育部會計處 | 財務類 | 財2-10.私立學校收支餘絀情形表-以「校」統計 | 有／未見檔案／未見檔案 | 已有業務表冊對應的command | CLI_DONE；NORMALIZATION_READY | ipweb-import balance-of-payments import |
| 教育部會計處 | 財務類 | 財2-2.私立學校學雜費收入占總收入比率-以「校」統計 | 有／有／有 | 已有業務表冊對應的command | CLI_DONE；NORMALIZATION_READY | ipweb-import tuitions-fees-income import |
| 教育部會計處 | 財務類 | 財2-3.私立學校負債占總資產比率-以「校」統計 | 有／有／有 | 已有業務表冊對應的command | CLI_DONE；NORMALIZATION_READY | ipweb-import balance-sheet import |
| 教育部會計處 | 財務類 | 財2-4.私立學校財務報表公告網址 | 有／未見檔案／未見檔案 | 已有業務表冊對應的command | CLI_DONE；NORMALIZATION_READY | ipweb-import web-address import |
| 教育部會計處 | 財務類 | 財2-6.私立學校各項收入情形-以「校」統計 | 有／未見檔案／未見檔案 | 已有業務表冊對應的command | CLI_DONE；NORMALIZATION_READY | ipweb-import private-all-incomes import |
| 教育部會計處 | 財務類 | 財2-7.私立學校各項經常支出情形-以「校」統計 | 有／未見檔案／未見檔案 | 已有業務表冊對應的command | CLI_DONE；NORMALIZATION_READY | ipweb-import private-current-expenditure import |
| 教育部會計處 | 財務類 | 財2-8.私立學校各項資本支出情形-以「校」統計 | 有／未見檔案／未見檔案 | 已有業務表冊對應的command | CLI_DONE；NORMALIZATION_READY | ipweb-import private-capital-expenditure import |
| 台評會（目錄歸屬） | 校務評鑑 | 大學校院校務評鑑第一週期結果 | 未見檔案／未見檔案／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 台評會（目錄歸屬） | 校務評鑑 | 大學校院校務評鑑第三週期結果 | 未見檔案／未見檔案／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 台評會（目錄歸屬） | 校務評鑑 | 大學校院校務評鑑第二週期結果 | 未見檔案／未見檔案／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 台評會（目錄歸屬） | 校務評鑑 | 技專校院校務評鑑第一週期結果 | 未見檔案／未見檔案／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 台評會（目錄歸屬） | 校務評鑑 | 技專校院校務評鑑第二週期結果 | 未見檔案／未見檔案／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 第二階段 | 校務類 | 校1-2.日間學士班以下學費、雜費收費基準-以「學院」統計 (111學年度起) | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 第二階段 | 校務類 | 校10.獲弱勢學生助學計畫補助之受惠學生人數及其比率-以「校」統計 | 有／有／未見檔案 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 第二階段 | 校務類 | 校11.學校以「自籌經費」提供學生之助學金額-以「校」統計 | 有／有／未見檔案 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 第二階段 | 校務類 | 校12.學雜費減免人數-以「校」統計 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 第二階段 | 校務類 | 校4.日間學士班以下學校課程授課人數及其比率-以「校(含學制班別)」統計 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 第二階段 | 財務類 | 財1-4.國立學校財務報表公告網址 | 未見檔案／有／未見檔案 | 已有業務表冊對應的command | CLI_DONE；NORMALIZATION_READY | ipweb-import web-address import |
| 第二階段 | 財務類 | 財1-5.國立學校財務相關比率-以「校」統計 | 未見檔案／有／未見檔案 | 已有業務表冊對應的command | CLI_DONE；NORMALIZATION_READY | ipweb-import related-ratio import |
| 第二階段 | 財務類 | 財1-6.查核國立各校財務狀況結果及追蹤辦理情形-以「校」統計 | 未見檔案／有／未見檔案 | 已有業務表冊對應的command | CLI_DONE；NORMALIZATION_READY | ipweb-import financial-situation import |
| 第二階段 | 財務類 | 財2-1.私立學校可用資金、本學年現金增減情形-以「校」統計 | 未見檔案／有／未見檔案 | 已有業務表冊對應的command | CLI_DONE；NORMALIZATION_READY | ipweb-import cash-flows import |
| 第二階段 | 財務類 | 財2-10.私立學校收支餘絀情形表-以「校」統計 | 未見檔案／有／未見檔案 | 已有業務表冊對應的command | CLI_DONE；NORMALIZATION_READY | ipweb-import balance-of-payments import |
| 第二階段 | 財務類 | 財2-2.私立學校學雜費收入占總收入比率-以「校」統計 | 未見檔案／有／未見檔案 | 已有業務表冊對應的command | CLI_DONE；NORMALIZATION_READY | ipweb-import tuitions-fees-income import |
| 第二階段 | 財務類 | 財2-3.私立學校負債占總資產比率-以「校」統計 | 未見檔案／有／未見檔案 | 已有業務表冊對應的command | CLI_DONE；NORMALIZATION_READY | ipweb-import balance-sheet import |
| 第二階段 | 財務類 | 財2-4.私立學校財務報表公告網址 | 未見檔案／有／未見檔案 | 已有業務表冊對應的command | CLI_DONE；NORMALIZATION_READY | ipweb-import web-address import |
| 第二階段 | 財務類 | 財2-6.私立學校各項收入情形-以「校」統計 | 未見檔案／有／未見檔案 | 已有業務表冊對應的command | CLI_DONE；NORMALIZATION_READY | ipweb-import private-all-incomes import |
| 第二階段 | 財務類 | 財2-7.私立學校各項經常支出情形-以「校」統計 | 未見檔案／有／未見檔案 | 已有業務表冊對應的command | CLI_DONE；NORMALIZATION_READY | ipweb-import private-current-expenditure import |
| 第二階段 | 財務類 | 財2-8.私立學校各項資本支出情形-以「校」統計 | 未見檔案／有／未見檔案 | 已有業務表冊對應的command | CLI_DONE；NORMALIZATION_READY | ipweb-import private-capital-expenditure import |
| 第二階段 | 財務類 | 財2-9.查核私立各校財務狀況結果及追蹤辦理情形-以「校」統計 | 未見檔案／有／有 | 已有業務表冊對應的command | CLI_DONE；NORMALIZATION_READY | ipweb-import financial-situation import |
| 一覽表下載專區 | 一覽表／學校基本資料 | 全國大專校院及校長名錄（含學校本部地址） | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 一覽表下載專區 | 一覽表／教師資料 | 大專校院教師學術專長彙整表 | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 一覽表下載專區 | 一覽表／系所資料 | 大專校院系所彙整表（以學門分類） | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 一覽表下載專區 | 一覽表／系所資料 | 大專校院系所彙整表（以學院分類） | 有／有／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 修正彙整（未註明單位） | 學生類 | 學12-1.新生(含境外生)註冊率-以「系(所)」統計 | 有／未見檔案／未見檔案 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-stat-department-registration-rate-statistics import |
| 修正彙整（未註明單位） | 學生類 | 學12-2.新生(含境外生)註冊率-以「校(含學制班別)」統計 | 有／未見檔案／未見檔案 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-stat-system-registration-rate-statistics import |
| 修正彙整（未註明單位） | 學生類 | 學12-3.新生(含境外生)註冊率-以「校」統計 | 有／未見檔案／未見檔案 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-stat-university-registration-rate-statistics import |
| 修正彙整（未註明單位） | 學生類 | 學18.學校執行工讀及生活助學金情形-以「校」統計 | 有／未見檔案／未見檔案 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-moe-part-time-student-assistant-implementation import |
| 修正彙整（未註明單位） | 學生類 | 學2-1.畢業生數及其取得輔系、雙主修資格人數-以「系(所)」統計 | 有／未見檔案／未見檔案 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-stat-student-statistics import |
| 修正彙整（未註明單位） | 學生類 | 學2-3.畢業授予學位之中英文名稱及人數表-以「系(所)」統計 | 有／未見檔案／未見檔案 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-sird-college-grand-people-statistics-and-degree-info import |
| 修正彙整（未註明單位） | 學生類 | 學2-4.畢業碩、博士學位論文資料-以「系(所)」統計 | 有／未見檔案／未見檔案 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-sird-graudated-master-and-doctorate-thesis import |
| 修正彙整（未註明單位） | 學生類 | 學21.學生實習機構及權益保障-以「系(所)」統計 | 有／未見檔案／未見檔案 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-internship-institution import |
| 修正彙整（未註明單位） | 教職類 | 教10. 編制外專任教師平均支給數額與公立學校支給數額比較表-以「校」統計 | 有／未見檔案／未見檔案 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 修正彙整（未註明單位） | 教職類 | 教12. 學校學術主管不符合聘任資格統計表-以「校」統計 | 有／未見檔案／未見檔案 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 修正彙整（未註明單位） | 教職類 | 教17.私立學校調整學術研究加給情形-以「校」統計 | 有／未見檔案／未見檔案 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 修正彙整（未註明單位） | 教職類 | 教9. 私立學校編制內專任教師平均支給數額與公立學校支給數額比較表-以「校」統計 | 有／未見檔案／未見檔案 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 修正彙整（未註明單位） | 校務類 | 校17.學校課程數由專兼任教師授課數及其比率-以「校」統計 | 有／未見檔案／未見檔案 | 已有業務表冊對應的command | CLI_DONE；DISCOVERED | ipweb-import teacher-teaching-ratio import |
| 修正彙整（未註明單位） | 財務類 | 財2-2.私立學校學雜費收入占總收入比率-以「校」統計 | 有／未見檔案／未見檔案 | 已有業務表冊對應的command | CLI_DONE；NORMALIZATION_READY | ipweb-import tuitions-fees-income import |
| 教育部（未分司處） | 學生類 | 學17.獎助生及勞僱型學生兼任助理人數-以「校」統計 | 有／未見檔案／未見檔案 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-moe-part-time-student-assistant import |
| 教育部（未分司處） | 學生類 | 學18.學校執行工讀及生活助學金情形-以「校」統計 | 有／未見檔案／未見檔案 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-moe-part-time-student-assistant-implementation import |
| 教育部（未分司處） | 學生類 | 學19.兼任助理平均每月支給金額人數統計表-以「校」統計 | 有／未見檔案／未見檔案 | 已有業務表冊對應的command | CLI_DONE | ipweb-import student-moe-part-time-student-assistant-avg-salary import |
| 教育部（未分司處） | 教職類 | 教13.私立學校兼任教師鐘點費-以「校」統計 | 有／未見檔案／未見檔案 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 教育部（未分司處） | 教職類 | 教19.專任教師基本授課時數-以「校」統計 | 未見檔案／未見檔案／有 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 教育部（未分司處） | 教職類 | 教20-1.專任教師實際授課時數大於規定職級之基本授課時數情形-以「系(所)」統計 | 未見檔案／未見檔案／有 | 名稱候選待確認 | 尚未盤入migration |  |
| 教育部（未分司處） | 教職類 | 教21-1.專任教師減授授課時數情形-以「系(所)」統計 | 未見檔案／未見檔案／有 | 名稱候選待確認 | 尚未盤入migration |  |
| 教育部（未分司處） | 校務類 | 校17.學校課程數由專兼任教師授課數及其比率-以「校」統計 | 未見檔案／有／未見檔案 | 已有業務表冊對應的command | CLI_DONE；DISCOVERED | ipweb-import teacher-teaching-ratio import |
| 教育部（未分司處） | 研究類 | 研1.學校承接各單位資助「各類計畫經費」及其每師平均承接金額-以「校」統計 | 未見檔案／未見檔案／僅已刪除標記 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 教育部（未分司處） | 研究類 | 研2.學校承接各單位資助「產學合作」計畫經費及其每師平均承接金額-以「校」統計 | 未見檔案／未見檔案／僅已刪除標記 | 本CLI未找到已確認對應 | 尚未盤入migration |  |
| 未註明單位 | 教職類 | 教11.編制外專任教師數及其比率-以「校」統計 (112學年度起) | 有／未見檔案／未見檔案 | 本CLI未找到已確認對應 | 尚未盤入migration |  |

## 原看板未完成項目

| 項目 | 狀態 | 權威來源 |
| --- | --- | --- |
| StudbFllowUpOfStudentStatus | INVENTORIED；SOURCE_CANDIDATE_FOUND；ERD_READY；CLI_PENDING | src/cli/docs/student/report-migration/student-migration-checklist.md#StudbFllowUpOfStudentStatus |
| StudbFllowUpOfDropOutStudent | INVENTORIED；SOURCE_CANDIDATE_FOUND；ERD_READY；CLI_PENDING | src/cli/docs/student/report-migration/student-migration-checklist.md#StudbFllowUpOfDropOutStudent |
| FrmStudbChineseDegreeDropOutStatus | INVENTORIED；SOURCE_CANDIDATE_FOUND；ERD_READY；CLI_PENDING | src/cli/docs/student/report-migration/student-migration-checklist.md#FrmStudbChineseDegreeDropOutStatus |
| StudbStudentStatistics | INVENTORIED；SOURCE_CANDIDATE_FOUND；ERD_READY；CLI_PENDING | src/cli/docs/student/report-migration/student-migration-checklist.md#StudbStudentStatistics |
| SIRD_ACCOMMODATION_STATUS | INVENTORIED；SOURCE_NEEDS_CONFIRMATION；ERD_READY；CLI_PENDING | src/cli/docs/student/report-migration/student-migration-checklist.md#SIRD_ACCOMMODATION_STATUS |
| SIRD_ASSISTANCES_FOR_STUDENT | INVENTORIED；SOURCE_NEEDS_CONFIRMATION；ERD_READY；CLI_PENDING | src/cli/docs/student/report-migration/student-migration-checklist.md#SIRD_ASSISTANCES_FOR_STUDENT |
| SirdFreshmanSourceStatistics | INVENTORIED；SOURCE_NEEDS_CONFIRMATION；ERD_READY；CLI_PENDING | src/cli/docs/student/report-migration/student-migration-checklist.md#SirdFreshmanSourceStatistics |
| SirdStudentOutSideSchoolTraining | INVENTORIED；SOURCE_NEEDS_CONFIRMATION；ERD_READY；CLI_PENDING | src/cli/docs/student/report-migration/student-migration-checklist.md#SirdStudentOutSideSchoolTraining |
| SirdStudentCounselingAndGuidance | INVENTORIED；SOURCE_NEEDS_CONFIRMATION；ERD_READY；CLI_PENDING | src/cli/docs/student/report-migration/student-migration-checklist.md#SirdStudentCounselingAndGuidance |
| SirdStudyProgramingSituation | INVENTORIED；SOURCE_NEEDS_CONFIRMATION；ERD_READY；CLI_PENDING | src/cli/docs/student/report-migration/student-migration-checklist.md#SirdStudyProgramingSituation |
| W4:尚需追蹤名單1 | NORMALIZATION_READY；CLI_PENDING；DOMAIN_DECISION | src/cli/docs/shared-workbook-normalization/migration-checklist.yaml#W4:尚需追蹤名單1 |
