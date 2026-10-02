# 助學措施 test packet

Version: 0.1.0；2026-10-01。

GWT：有效助學來源，解析lookup完成後由Shape兩性別展開、保留all-male/all-female順序，單次提交；前置失敗時無提交。

AAA cases：1來源→1ruled→2target；兩來源male-major順序；6 exact kind mappings及unknown raw；semester上/下/數字；原始數值parse錯誤只該欄0、不影響其他欄；blank numeric依legacy為0；duplicate/missing headers與empty fail-stop；missing lookup row/field；mixed-period明確拒絕；多次commit序號/keys連續；source/JSON/DB counts和兩種money numeric sums與row values一致。

technical guards：7roles接線、各stage單public Execute、Effect標記、helper／importer不得另編排、QueryService／readonlyDTO、16欄schema；不以私有實作名稱判business成功。
