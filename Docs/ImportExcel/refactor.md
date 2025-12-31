# refactor import function

## example

 analysis below files 
 
 OpenData/Financial/FrmAccountingBalanceOfPayments.cs
 OpenDataInputModel/Financial/BalanceOfPayments/ImportAccountBalanceOfPaymentCommand.cs
 OpenDataInputModel/Financial/BalanceOfPayments/ImportAccountingBalanceOfPaymentsHandler
 OpenDataInputModel/Financial/BalanceOfPayments/AccountBalanceOfPaymentDto.cs
 OpenDataInputModel/InstituionalEvaluation.cs
 OpenDataInputModel/InstituionalEvaluationReport

## implementation step

 every step should check no reference error.

 1. generate report folder under OpenDataInputModel folder
 2. according header value generate Create{report name}Dto Class
 3. generate Command to carry IEnumerable<Dto> object to CommandHandler
 3. move or generate entity class to specific folder , the entity name should follow Pascal Case
 4. implement CommandHandler
 5. inherit from FrmImportBaseForm<TImportEntity>
 6. override Execute
 7. fix RptImportTime declare
 
## test

