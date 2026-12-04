# Verification Qc Published Structure

## 行為介面（public)

| 介面 | 類型 | 來源 |
|---|---|---|
| `Index()` | HTTP GET | `QcPublishedController` |
| `Read(FormDataRequest Parameter)` | HTTP action | `QcPublishedController` |
| `Edit(FormDataRequest Parameter)` | HTTP action | `QcPublishedController` |
| `AjaxCheck(string UNIVERSITY_ID, int Page, string TYPE)` | HTTP action | `QcPublishedController` |

## 資料結構（public)

| 結構 | 角色 | 來源 |
|---|---|---|
| `FormModel<SYS_B_UNIVERSITY>` | 清單投影 | `Infrastructure.WebExtension.Form.FormModel` |
| `SYS_B_UNIVERSITY` | 檢核學校主資料 | `IP_Web.DataAccess.IP` |
| `SYS_RPT_TEACHER_QUERY_TEMP` | 暫存檢核資料 | `IP_Web.DataAccess.IP` |
| `DataTable` | 學校細節 SQL 投影 | `System.Data` |

## 主要 helper

| helper | 角色 |
|---|---|
| `SelectDetail` | 查詢日期明細 |
| `SelectArea` | 查詢區域資料 |
| `SelectUniManager` | 查詢學校管理層資料 |
| `SelectCollege` | 查詢學院資料 |
| `SelectUnitDetail` | 查詢單位細節資料 |

*最後更新：2026-07-09*
