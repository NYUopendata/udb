"""僅讀取 IP_Conn；不輸出連線字串，所有查詢皆為 SELECT。"""
import os
import re
import xml.etree.ElementTree as ET


def connection_options(config):
    raw = os.environ.get("EXPERTISE_SQL_CONNECTION")
    if not raw:
        root = ET.parse(config).getroot()
        raw = next(e.get("connectionString") for e in root.findall("./connectionStrings/add")
                   if e.get("name") == "IP_Conn")
    parts = re.findall(r'''(?:^|;)\s*([^=;]+)\s*=\s*("(?:[^"]|"")*"|'(?:[^']|'')*'|[^;]*)''', raw)
    values = {}
    for key, value in parts:
        value = value.strip()
        if len(value) >= 2 and value[0] in "\"'" and value[-1] == value[0]:
            value = value[1:-1].replace(value[0] * 2, value[0])
        values[key.strip().lower()] = value
    database = values.get("initial catalog", values.get("database"))
    if database != "IP_114_PRODUCTION":
        raise ValueError("此實驗限定 IP_114_PRODUCTION；請確認 IP_Conn 設定。")
    return dict(server=values.get("data source", values.get("server")),
                user=values.get("user id", values.get("uid")),
                password=values.get("password", values.get("pwd")), database=database,
                charset="UTF-8", tds_version="7.4", login_timeout=10, timeout=60,
                as_dict=True, appname="ExpertiseReadOnlyExperiment")


def extract(config, year, baseline):
    import pymssql
    with pymssql.connect(**connection_options(config)) as conn:
        def query(sql, params=()):
            with conn.cursor() as cur:
                cur.execute(sql, params)
                return cur.fetchall()

        # VARCHAR 使用伺服器定序轉 NVARCHAR，避免 FreeTDS 將 Big5 誤解為 Latin-1。
        options = query("""SELECT CAST(DATA_ID AS NVARCHAR(30)) code,
            CAST(DATA_NAME AS NVARCHAR(200)) name, CAST(DATA_TYPE AS NVARCHAR(30)) kind,
            CAST(ACTIVE AS NVARCHAR(1)) active FROM dbo.SSYS_COMBOBOX_LIST
            WHERE DATA_TYPE IN ('SKILL_ERROR_CODE','CHECK_COLUMN')""")
        rows = query("""SELECT q.RPT_SEQ seq, CAST(q.QC_TEACHER_KEY AS NVARCHAR(50)) qc_key,
            CAST(q.TEACHER_KEY AS NVARCHAR(50)) teacher_key, p.YEAR year,
            CAST(u.UNIVERSITY_ID AS NVARCHAR(30)) university_id,
            CAST(u.UNIVERSITY_NAME AS NVARCHAR(200)) university,
            CAST(q.UNIT_NAME AS NVARCHAR(200)) unit,
            CAST(t.TEACHER_NAME AS NVARCHAR(100)) teacher_name,
            CAST(t.CUSTOMIEZ_TEACHER_ID AS NVARCHAR(100)) teacher_source_id,
            CAST(q.HIS_EXPERTISE AS NVARCHAR(MAX)) previous,
            CAST(t.EXPERTISE AS NVARCHAR(MAX)) current_text,
            CAST(q.CHECK_STATUS AS NVARCHAR(1)) checked,
            CAST(t.IMPORT_TYPE AS NVARCHAR(20)) import_type,
            CAST(q.TRX_DATE AS NVARCHAR(30)) review_date,
            CAST(t.TRX_DATE AS NVARCHAR(30)) teacher_date
            FROM dbo.QC_TEACHER_EXPERTISE q
            JOIN dbo.SYS_B_PERIOD p ON p.PERIOD_KEY=q.PERIOD_KEY
            LEFT JOIN dbo.SYS_B_UNIVERSITY u ON u.UNIVERSITY_KEY=q.UNIVERSITY_KEY
            LEFT JOIN dbo.SYS_B_TEACHER t ON t.TEACHER_KEY=q.TEACHER_KEY
              AND q.DATA_SOURCE<>'SYS_B_TEACHER_WRONG'
            WHERE q.ACTIVE='Y' AND p.YEAR<=%s ORDER BY p.YEAR,q.RPT_SEQ""", (year,))
        labels = query("""SELECT RPT_SEQ seq, CAST(TEACHER_KEY AS NVARCHAR(50)) link_key,
            CAST(ERROR_ID AS NVARCHAR(30)) code, CAST(ERROR_COLUMN AS NVARCHAR(30)) column_code,
            CAST(COMMENT AS NVARCHAR(MAX)) comment, CAST(TRX_DATE AS NVARCHAR(30)) date,
            CAST(TRX_USER_KEY AS NVARCHAR(50)) reviewer
            FROM dbo.QCT_EXPERTISE_ERROR WHERE ACTIVE='Y' ORDER BY RPT_SEQ""")
        prior = query("""WITH affiliations AS (
            SELECT TEACHER_KEY,UNIVERSITY_KEY FROM dbo.SYS_B_UNI_TEA
            UNION
            SELECT ct.TEACHER_KEY,c.UNIVERSITY_KEY FROM dbo.SYS_B_COL_TEA ct
              JOIN dbo.SYS_B_COLLEGE c ON c.COLLEGE_KEY=ct.COLLEGE_KEY
            UNION
            SELECT dt.TEACHER_KEY,c.UNIVERSITY_KEY FROM dbo.SYS_B_DEP_TEA dt
              JOIN dbo.SYS_B_COLLEGE_GROUP cg ON cg.DEPARTMENT_KEY=dt.DEPARTMENT_KEY
              JOIN dbo.SYS_B_COLLEGE c ON c.COLLEGE_KEY=cg.COLLEGE_KEY
            )
            SELECT DISTINCT CAST(t.TEACHER_KEY AS NVARCHAR(50)) teacher_key,
            CAST(u.UNIVERSITY_ID AS NVARCHAR(30)) university_id,
            CAST(t.TEACHER_NAME AS NVARCHAR(100)) teacher_name,
            CAST(t.CUSTOMIEZ_TEACHER_ID AS NVARCHAR(100)) teacher_source_id,
            CAST(t.EXPERTISE AS NVARCHAR(MAX)) expertise
            FROM dbo.SYS_B_TEACHER t
            JOIN dbo.SYS_B_PERIOD p ON p.PERIOD_KEY=t.RPT_MST_KEY
            JOIN affiliations a ON a.TEACHER_KEY=t.TEACHER_KEY
            JOIN dbo.SYS_B_UNIVERSITY u ON u.UNIVERSITY_KEY=a.UNIVERSITY_KEY
            WHERE p.YEAR=%s AND t.IMPORT_TYPE='SECOND' AND t.TEACHER_TYPE='Teacher'
              AND u.ACTIVE='Y'""", (baseline,))
        counts = query("""SELECT CAST('QC_TEACHER_EXPERTISE' AS NVARCHAR(40)) source,
            CAST(ACTIVE AS NVARCHAR(1)) active,COUNT_BIG(*) count
            FROM dbo.QC_TEACHER_EXPERTISE GROUP BY ACTIVE
            UNION ALL SELECT 'QCT_EXPERTISE_ERROR',CAST(ACTIVE AS NVARCHAR(1)),COUNT_BIG(*)
            FROM dbo.QCT_EXPERTISE_ERROR GROUP BY ACTIVE""")
    return dict(database="IP_114_PRODUCTION", target_year=year, baseline_year=baseline, rows=rows, labels=labels,
                options=options, prior=prior, source_counts=counts)


def extract_operation(config, operation_id):
    """讀取指定 expertise-diff commit 尚待檢核的 QC 列；不讀取人工標籤。"""
    if not re.fullmatch(r"[0-9a-f]{64}", operation_id or ""):
        raise ValueError("operation 必須是 64 位小寫十六進位 commit ID。")
    import pymssql
    with pymssql.connect(**connection_options(config)) as conn:
        def query(sql, params=()):
            with conn.cursor() as cur:
                cur.execute(sql, params)
                return cur.fetchall()

        options = query("""SELECT CAST(DATA_ID AS NVARCHAR(30)) code,
            CAST(DATA_NAME AS NVARCHAR(200)) name, CAST(DATA_TYPE AS NVARCHAR(30)) kind,
            CAST(ACTIVE AS NVARCHAR(1)) active FROM dbo.SSYS_COMBOBOX_LIST
            WHERE DATA_TYPE IN ('SKILL_ERROR_CODE','CHECK_COLUMN')""")
        rows = query("""SELECT CAST(q.QC_TEACHER_KEY AS NVARCHAR(50)) qc_key,
            CAST(q.TEACHER_KEY AS NVARCHAR(50)) teacher_key, p.YEAR year,
            CAST(u.UNIVERSITY_ID AS NVARCHAR(30)) university_id,
            CAST(u.UNIVERSITY_NAME AS NVARCHAR(200)) university,
            CAST(q.UNIT_NAME AS NVARCHAR(200)) unit,
            CAST(COALESCE(t.TEACHER_NAME,w.TEACHER_NAME) AS NVARCHAR(100)) teacher_name,
            CAST(q.HIS_EXPERTISE AS NVARCHAR(MAX)) previous,
            CAST(COALESCE(t.EXPERTISE,w.EXPERTISE) AS NVARCHAR(MAX)) current_text,
            CAST(CASE WHEN w.TEACHER_WRONG_KEY IS NOT NULL THEN N'WRONG' ELSE t.IMPORT_TYPE END AS NVARCHAR(20)) import_type,
            CAST(m.SOURCE_ROW_ID AS NVARCHAR(64)) source_row_id,
            CAST(m.PAIR_ID AS NVARCHAR(64)) pair_id,
            CAST(COALESCE(t.RPT_MST_KEY,w.RPT_MST_KEY) AS NVARCHAR(50)) current_period_key
            FROM dbo.ULIST_EXPERTISE_OPERATION o
            JOIN dbo.ULIST_EXPERTISE_ROW_MAP m ON m.OPERATION_ID=o.OPERATION_ID
            JOIN dbo.QC_TEACHER_EXPERTISE q ON q.QC_TEACHER_KEY=m.QC_TEACHER_KEY
            JOIN dbo.SYS_B_PERIOD p ON p.PERIOD_KEY=q.PERIOD_KEY
            LEFT JOIN dbo.SYS_B_UNIVERSITY u ON u.UNIVERSITY_KEY=q.UNIVERSITY_KEY
            LEFT JOIN dbo.SYS_B_TEACHER t ON t.TEACHER_KEY=q.TEACHER_KEY
              AND q.DATA_SOURCE<>'SYS_B_TEACHER_WRONG'
            LEFT JOIN dbo.SYS_B_TEACHER_WRONG w ON w.TEACHER_WRONG_KEY=q.TEACHER_KEY
              AND q.DATA_SOURCE='SYS_B_TEACHER_WRONG'
            WHERE o.OPERATION_ID=%s AND q.ACTIVE='Y' AND q.CHECK_STATUS='N'
            ORDER BY q.RPT_SEQ""", (operation_id,))
        operation = query("""SELECT CAST(OPERATION_ID AS NVARCHAR(64)) operation_id,
            CAST(REQUEST_JSON AS NVARCHAR(MAX)) request_json,
            CAST(RECEIPT_JSON AS NVARCHAR(MAX)) receipt_json,
            CAST(COMMITTED_AT_UTC AS NVARCHAR(40)) committed_at
            FROM dbo.ULIST_EXPERTISE_OPERATION WHERE OPERATION_ID=%s""", (operation_id,))
    if not operation:
        raise ValueError("找不到指定的 expertise-diff commit。")
    if not rows:
        raise ValueError("指定 commit 沒有仍待檢核的 ACTIVE='Y'、CHECK_STATUS='N' QC 列。")
    years = {row["year"] for row in rows}
    if len(years) != 1:
        raise ValueError("指定 commit 的待檢核資料跨多個年度，停止建立正式輸入。")
    return dict(database="IP_114_PRODUCTION", profile="production", operation_id=operation_id,
                target_year=next(iter(years)), rows=rows, options=options,
                operation=operation[0], pending_count=len(rows))


def extract_batches(config, batch_ids, year):
    """讀取既有匯入批次對應的待檢核 QC 列；只執行 SELECT，不依賴 operation ledger。"""
    if not batch_ids or len(set(batch_ids)) != len(batch_ids):
        raise ValueError("請提供不重複的匯入批次 ID。")
    if any(not re.fullmatch(r"[A-Za-z0-9][A-Za-z0-9._-]{0,99}", value) for value in batch_ids):
        raise ValueError("匯入批次 ID 格式不合法。")
    import pymssql
    placeholders = ",".join(["%s"] * len(batch_ids))
    with pymssql.connect(**connection_options(config)) as conn:
        def query(sql, params=()):
            with conn.cursor() as cur:
                cur.execute(sql, params)
                return cur.fetchall()

        options = query("""SELECT CAST(DATA_ID AS NVARCHAR(30)) code,
            CAST(DATA_NAME AS NVARCHAR(200)) name, CAST(DATA_TYPE AS NVARCHAR(30)) kind,
            CAST(ACTIVE AS NVARCHAR(1)) active FROM dbo.SSYS_COMBOBOX_LIST
            WHERE DATA_TYPE IN ('SKILL_ERROR_CODE','CHECK_COLUMN')""")
        rows = query(f"""SELECT CAST(q.QC_TEACHER_KEY AS NVARCHAR(50)) qc_key,
            CAST(q.TEACHER_KEY AS NVARCHAR(50)) teacher_key, p.YEAR year,
            CAST(u.UNIVERSITY_ID AS NVARCHAR(30)) university_id,
            CAST(u.UNIVERSITY_NAME AS NVARCHAR(200)) university,
            CAST(q.UNIT_NAME AS NVARCHAR(200)) unit,
            CAST(COALESCE(t.TEACHER_NAME,w.TEACHER_NAME) AS NVARCHAR(100)) teacher_name,
            CAST(q.HIS_EXPERTISE AS NVARCHAR(MAX)) previous,
            CAST(COALESCE(t.EXPERTISE,w.EXPERTISE) AS NVARCHAR(MAX)) current_text,
            CAST(CASE WHEN w.TEACHER_WRONG_KEY IS NOT NULL THEN N'WRONG' ELSE t.IMPORT_TYPE END AS NVARCHAR(20)) import_type,
            CAST(m.PROVIDER AS NVARCHAR(30)) provider,
            CAST(m.BATCH_ID AS NVARCHAR(100)) batch_id,
            CAST(m.TARGET_TABLE AS NVARCHAR(80)) target_table
            FROM dbo.ULIST_IMPORT_ROW_MAP m
            JOIN dbo.QC_TEACHER_EXPERTISE q ON q.TEACHER_KEY=m.TARGET_KEY
              AND q.DATA_SOURCE=m.TARGET_TABLE
            JOIN dbo.SYS_B_PERIOD p ON p.PERIOD_KEY=q.PERIOD_KEY
            LEFT JOIN dbo.SYS_B_UNIVERSITY u ON u.UNIVERSITY_KEY=q.UNIVERSITY_KEY
            LEFT JOIN dbo.SYS_B_TEACHER t ON t.TEACHER_KEY=q.TEACHER_KEY
              AND q.DATA_SOURCE='SYS_B_TEACHER'
            LEFT JOIN dbo.SYS_B_TEACHER_WRONG w ON w.TEACHER_WRONG_KEY=q.TEACHER_KEY
              AND q.DATA_SOURCE='SYS_B_TEACHER_WRONG'
            WHERE m.BATCH_ID IN ({placeholders}) AND p.YEAR=%s
              AND q.ACTIVE='Y' AND q.CHECK_STATUS='N'
            ORDER BY q.RPT_SEQ""", (*batch_ids, year))
    if not rows:
        raise ValueError("指定匯入批次沒有對應年度的 ACTIVE='Y'、CHECK_STATUS='N' QC 列。")
    found_batches = {row["batch_id"] for row in rows}
    if found_batches != set(batch_ids):
        raise ValueError("來源映射未涵蓋所有指定批次，停止建立正式輸入。")
    if any(row["year"] != year for row in rows):
        raise ValueError("QC資料年度與指定年度不一致。")
    if any(row["provider"] not in ("HEDB", "TVEDB") for row in rows):
        raise ValueError("指定批次含非預期來源，停止建立正式輸入。")
    if any(row["target_table"] not in ("SYS_B_TEACHER", "SYS_B_TEACHER_WRONG") for row in rows):
        raise ValueError("指定批次含非教師來源表，停止建立正式輸入。")
    if len({row["qc_key"] for row in rows}) != len(rows):
        raise ValueError("來源映射造成重複 QC 列，停止建立正式輸入。")
    return dict(database="IP_114_PRODUCTION", profile="production", target_year=year,
                batch_ids=sorted(batch_ids), rows=rows, options=options, pending_count=len(rows))
