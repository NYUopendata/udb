-- Read-only schema inspection; does not query receipts, report bytes or business rows.
SELECT DB_NAME() AS DatabaseName, S.name AS SchemaName, T.name AS TableName,
       C.column_id AS ColumnOrdinal, C.name AS ColumnName, Y.name AS TypeName,
       C.max_length AS MaxLengthBytes, C.precision AS Precision, C.scale AS Scale,
       C.is_nullable AS IsNullable, C.collation_name AS CollationName
FROM sys.tables T
JOIN sys.schemas S ON S.schema_id=T.schema_id
JOIN sys.columns C ON C.object_id=T.object_id
JOIN sys.types Y ON Y.user_type_id=C.user_type_id
WHERE S.name=N'dbo' AND T.name IN (N'ULIST_IMPORT_BATCH',N'ULIST_IMPORT_SELECTION',N'ULIST_IMPORT_ROW_MAP')
ORDER BY T.name,C.column_id;

SELECT T.name AS TableName,I.name AS IndexName,I.is_primary_key AS IsPrimaryKey,
       I.is_unique AS IsUnique,IC.key_ordinal AS KeyOrdinal,C.name AS ColumnName
FROM sys.tables T
JOIN sys.indexes I ON I.object_id=T.object_id
JOIN sys.index_columns IC ON IC.object_id=I.object_id AND IC.index_id=I.index_id
JOIN sys.columns C ON C.object_id=IC.object_id AND C.column_id=IC.column_id
WHERE SCHEMA_NAME(T.schema_id)=N'dbo'
  AND T.name IN (N'ULIST_IMPORT_BATCH',N'ULIST_IMPORT_SELECTION',N'ULIST_IMPORT_ROW_MAP')
ORDER BY T.name,I.index_id,IC.key_ordinal;

SELECT OBJECT_NAME(F.parent_object_id) AS ChildTable,PC.name AS ChildColumn,
       OBJECT_NAME(F.referenced_object_id) AS ParentTable,RC.name AS ParentColumn,
       F.delete_referential_action_desc AS OnDelete,F.update_referential_action_desc AS OnUpdate,
       F.is_disabled AS IsDisabled,F.is_not_trusted AS IsNotTrusted
FROM sys.foreign_keys F
JOIN sys.foreign_key_columns FC ON FC.constraint_object_id=F.object_id
JOIN sys.columns PC ON PC.object_id=FC.parent_object_id AND PC.column_id=FC.parent_column_id
JOIN sys.columns RC ON RC.object_id=FC.referenced_object_id AND RC.column_id=FC.referenced_column_id
WHERE OBJECT_SCHEMA_NAME(F.parent_object_id)=N'dbo'
  AND OBJECT_NAME(F.parent_object_id) IN (N'ULIST_IMPORT_SELECTION',N'ULIST_IMPORT_ROW_MAP')
ORDER BY ChildTable,FC.constraint_column_id;
