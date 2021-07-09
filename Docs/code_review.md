# code_review

code review:事前討論工作項目與分支名稱，每次僅變更一個項目並新增分支，由審核人員檢查完成後，原修改者合併分支至主要分支，git管理者發佈並驗收

git flow : 新增branch=>完成修改=>push remote=>通知審核=>pull remote=>審核完成=>merge commit to master

git message : 簽入訊息填寫完整來龍去脈，並附上修改檔案位置或行數，減少審核人員覆核時間

請細說明:what when how
發生什麼問題
什麼時候發生此問題(bug修正必須說明)
如何修正

變更原因:why

```markdown
範例說明
<style>:(修改表x-x 第3點統計說明)</style>

詳細說明:

原本統計說明:xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx
變更為:xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx
檔案位置: xxxx/xxxx/xx//xxxx/xxx

變更原因:
第3點統計說明變更
```

```markdown
<bugfix>:(修正合併學校資料發生失敗)</bugfix>

詳細說明:

學校基本資料建置學校資料時，執行發現null exception，經確認發現當統計處代碼未存在現有學校清單中，發生無法合併。
新增isexist()函式判斷學校是否存在
domain model 檢查學校代碼是否存在於現有清單

檔案位置: xxxx/xxxx/xx//xxxx/xxx

變更原因:
新增學校資料失敗
```

## 審核

政樺寫，嘉揚審核
嘉揚寫，宇傑審核
宇傑寫，政樺審核