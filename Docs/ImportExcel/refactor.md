# refactor import function

## example

 analysis below files 
 
 OpenData/Evaluation/FrmInstituionalEvaluation.cs
 OpenDataInputModel/Evaluation/BatchInsertInstituionalEvaluationCommand.cs
 OpenDataInputModel/Evaluation/CreateInstituionalEvaluationCommand.cs
 OpenDataInputModel/InstituionalEvaluation.cs
 OpenDataInputModel/InstituionalEvaluationReport

## implementation step

 every step should check no reference error.

 1. generate report folder under OpenDataInputModel folder
 2. according header value generate Create{report name}Command Class
 3. move or generate entity class to specific folder , the entity name should follow Pascal Case
 4. implement CommandHandler
 5. generate BatchInsert{report name}Command and Handler
 6. inherit from FrmImportBaseForm<TImportEntity>
 7. override Execute
 8. fix RptImportTime declare
 
## test

