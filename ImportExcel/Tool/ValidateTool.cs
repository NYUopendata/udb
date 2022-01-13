using ImportExcel.Tool.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;


namespace ImportExcel.Tool
{
    public class ValidateTool
    {        
        public string Value { private set; get; }
        private bool _allowChinese = false;
        private bool _allowEnglish = false;
        private bool _allowSpace = false;
        private bool _allowBracket = false;
        private bool _allowLatin = false;
        private bool _allowRomanNumber = false;
        private bool _allowNumber = false;
        private bool _allowChineseSymbol = false;
        private bool _allowEnglishSymbol = false;
        private bool _allowOtherSymbol = false;
        private bool _allowHtmlCharsets = false;
        private bool _checkBracketRepeat = false;
        private bool _isEngAbb = true;
        private bool _isEngWord = true;

        public static List<string> DictList => DictService.EngDictList();

        public ValidateTool(string str)
        {
            Value = str;
        }

        public bool Validate()
        {
            if (String.IsNullOrEmpty(Value))
            {
                return false;
            }
            bool result = true;
            for (int i = 0; i < Value.Length; i++)
            {
                int dRange = Convert.ToInt32(Convert.ToChar(Value.Substring(i, 1)));
                if (_allowChinese && IsChinese(dRange))
                {
                    result = result && true;
                }
                else if (_allowEnglish && IsEnglish(dRange))
                {
                    result = result && true;
                }
                else if (_allowSpace && IsSpace(dRange))
                {
                    result = result && true;
                }
                else if (_allowLatin && IsLatin(dRange))
                {
                    result = result && true;
                }
                else if (_allowRomanNumber && IsRomanNumber(dRange))
                {
                    result = result && true;
                }
                else if (_allowNumber && IsNumber(dRange))
                {
                    result = result && true;
                }
                else if (_allowEnglishSymbol && IsEnglishSymbol(dRange))
                {
                    result = result && true;
                }
                else if (_allowChineseSymbol && IsChineseSymbol(dRange))
                {
                    result = result && true;
                }
                else if (_allowOtherSymbol && IsOtherSymbol(dRange))
                {
                    result = result && true;
                }
                else if (_allowBracket && _checkBracketRepeat && IsBracket(dRange, Value, i))
                {
                    result = result && true;
                }
                else if (_allowBracket && !_checkBracketRepeat && IsBracket(dRange))
                {
                    result = result && true;
                }
                else if (_allowHtmlCharsets && IsHtmlCharsets(Value))
                {
                    result = result && true;
                }
                else if (!_isEngAbb)
                    result &= _isEngAbb;
                else if (!_isEngWord)
                    result &= _isEngWord;

                else
                {
                    result = false;
                }
            }
            return result;
        }

        public ValidateTool HaveChinese()
        {
            _allowChinese = true;
            return this;
        }

        public ValidateTool HaveEnglish()
        {
            _allowEnglish = true;
            return this;
        }

        public ValidateTool HaveSpace()
        {
            _allowSpace = true;
            return this;
        }

        public ValidateTool HaveLatin()
        {
            _allowLatin = true;
            return this;
        }

        public ValidateTool HaveRomanNumber()
        {
            _allowRomanNumber = true;
            return this;
        }

        public ValidateTool HaveNumber()
        {
            _allowNumber = true;
            return this;
        }

        public ValidateTool HaveSymbol()
        {
            _allowEnglishSymbol = true;
            _allowChineseSymbol = true;
            _allowOtherSymbol = true;
            return this;
        }

        public ValidateTool HaveEnglishSymbol()
        {
            _allowEnglishSymbol = true;
            return this;
        }

        public ValidateTool HaveChineseSymbol()
        {
            _allowChineseSymbol = true;
            return this;
        }

        public ValidateTool HaveOtherSymbol()
        {
            _allowOtherSymbol = true;
            return this;
        }

        public ValidateTool HaveBracket(bool checkRepeat = true)
        {
            _allowBracket = true;
            _checkBracketRepeat = checkRepeat;
            return this;
        }

        public ValidateTool HaveHtmlCharsets()
        {
            _allowHtmlCharsets = true;
            return this;
        }

        public ValidateTool IsEngabb()
        {
            _isEngAbb = EngAbbreviationValidate();
            return this;
        }
        public ValidateTool IsEngWord()
        {
            _isEngWord = EngWordValidate();
            return this;
        }


        /**
         * 姓名檢核
         * 檢核內容:
         * 1. 不為空值
         * 2. 可輸入中文字
         * 3. 可輸入特定符號
         * 4. 可輸入括號，並有對稱檢查，且只允許存在一組。
         * 5. 可輸入英文
         * 6. 可輸入拉丁字母
         * 7. 可輸入半形空格
         **/
        public static bool ValidateName(string str)
        {
            return new ValidateTool(str).HaveChinese().HaveSymbol().HaveBracket().HaveEnglish().HaveLatin().HaveSpace().Validate();
        }
        /**
         * 中文學位名稱檢核
         * 檢核內容:
         * 1. 不為空值
         * 2. 可輸入中文字
         * 3. 可輸入特定符號
         * 4. 可輸入括號，並有對稱檢查，且只允許存在一組。
         **/
        public static bool ValidateDegreeChinese(string str)
        {
            return new ValidateTool(str).HaveChinese().HaveSymbol().HaveBracket().Validate();
        }

        /**
         * 英文學位名稱(含英文學位簡稱)檢核
         * 檢核內容:
         * 1. 不為空值
         * 2. 可輸入特定符號
         * 3. 可輸入括號，並有對稱檢查，且只允許存在一組。
         * 4. 可輸入英文
         * 5. 可輸入拉丁字母
         * 6. 可輸入半形空格
         **/
        public static bool ValidateDegreeEnglish(string str)
        {
            return new ValidateTool(str).HaveSymbol().HaveBracket().HaveEnglish().HaveLatin().HaveSpace().Validate();
        }

        private bool IsChinese(int utf8Code)
        {
            //UTF-8 中日韓統一表意文字1
            int cht1Max = Convert.ToInt32("9FFF", 16);
            int cht1Min = Convert.ToInt32("4E00", 16);

            //UTF-8 中日韓相容表意文字2
            int cht2Max = Convert.ToInt32("FA6D", 16);
            int cht2Min = Convert.ToInt32("F900", 16);

            //UTF-8 中日韓統一表意文字擴充區A
            int cht3Max = Convert.ToInt32("4DBF", 16);
            int cht3Min = Convert.ToInt32("3400", 16);

            //UTF-16的高半區、UTF-16的低半區(中文造字區域)
            int utf16Max = Convert.ToInt32("DFFF", 16);
            int utf16Min = Convert.ToInt32("D800", 16);

            return (utf8Code >= cht1Min && utf8Code <= cht1Max) 
                || (utf8Code >= cht2Min && utf8Code <= cht2Max) 
                || (utf8Code >= cht3Min && utf8Code <= cht3Max) 
                || (utf8Code >= utf16Min && utf8Code <= utf16Max);
        }
        
        private bool IsSpace(int utf8Code)
        {
            //空格
            List<int> space = new List<int> {
            Convert.ToInt32("20", 16)
            , Convert.ToInt32("A0", 16)
        };

            return space.IndexOf(utf8Code) != -1;
        }
        
        private bool IsEnglish(int utf8Code)
        {
            //英文大寫
            int eBMax = Convert.ToInt32("5A", 16);
            int eBMin = Convert.ToInt32("41", 16);

            //英文小寫
            int eSMax = Convert.ToInt32("7A", 16);
            int eSMin = Convert.ToInt32("61", 16);

            return (utf8Code >= eBMin && utf8Code <= eBMax) || (utf8Code >= eSMin && utf8Code <= eSMax);
        }

        private bool IsLatin(int utf8Code)
        {
            //拉丁字母擴充
            int latinMax = Convert.ToInt32("24F", 16);
            int latinMin = Convert.ToInt32("C0", 16);
            List<int> latinExclude = new List<int>
        {
            Convert.ToInt32("D7", 16)
            , Convert.ToInt32("F7", 16)
        };

            return (utf8Code >= latinMin && utf8Code <= latinMax && latinExclude.IndexOf(utf8Code) == -1);
        }

        private bool IsRomanNumber(int utf8Code)
        {
            //羅馬數字區間
            int eBMax = Convert.ToInt32("217F", 16);
            int eBMin = Convert.ToInt32("2160", 16);

            return (utf8Code >= eBMin && utf8Code <= eBMax);
        }

        private bool IsNumber(int utf8Code)
        {
            //拉丁字母擴充
            int numberMax = Convert.ToInt32("39", 16);
            int numberMin = Convert.ToInt32("30", 16);

            return (utf8Code >= numberMin && utf8Code <= numberMax);
        }

        private bool IsChineseSymbol(int utf8Code)
        {
            List<int> symbol = new List<int> {
                Convert.ToInt32("2D", 16) //「-」
                , Convert.ToInt32("2013", 16) //「–」
                , Convert.ToInt32("2014", 16) //「—」
                , Convert.ToInt32("2026", 16) //「…」
                , Convert.ToInt32("2027", 16) //「‧」
                , Convert.ToInt32("2500", 16) //「─」
                , Convert.ToInt32("3001", 16) //「、」
                , Convert.ToInt32("3002", 16) //「。」
                , Convert.ToInt32("3008", 16) //「〈」
                , Convert.ToInt32("3009", 16) //「〉」
                , Convert.ToInt32("300A", 16) //「《」
                , Convert.ToInt32("300B", 16) //「》」
                , Convert.ToInt32("300C", 16) //「「」
                , Convert.ToInt32("300D", 16) //「」」
                , Convert.ToInt32("300E", 16) //「『」
                , Convert.ToInt32("300F", 16) //「』」
                , Convert.ToInt32("3014", 16) //「〔」
                , Convert.ToInt32("3015", 16) //「〕」
                , Convert.ToInt32("30FB", 16) //「・」
                , Convert.ToInt32("FF01", 16) //「！」
                , Convert.ToInt32("FF08", 16) //「（」
                , Convert.ToInt32("FF09", 16) //「）」
                , Convert.ToInt32("FF0C", 16) //「，」
                , Convert.ToInt32("FF0D", 16) //「－」
                , Convert.ToInt32("FF0E", 16) //「．」
                , Convert.ToInt32("FF1A", 16) //「：」
                , Convert.ToInt32("FF1B", 16) //「；」
                , Convert.ToInt32("FF1F", 16) //「？」
                , Convert.ToInt32("FF3B", 16) //「［」
                , Convert.ToInt32("FF3D", 16) //「］」
                , Convert.ToInt32("FF5E", 16) //「～」
            };

            return (symbol.IndexOf(utf8Code) != -1);
        }

        private bool IsEnglishSymbol(int utf8Code)
        {
            List<int> symbol = new List<int> {
                Convert.ToInt32("21", 16) //「!」
                , Convert.ToInt32("22", 16) //「"」
                , Convert.ToInt32("27", 16) //「'」
                , Convert.ToInt32("28", 16) //「(」
                , Convert.ToInt32("29", 16) //「)」
                , Convert.ToInt32("2C", 16) //「,」
                , Convert.ToInt32("2D", 16) //「-」
                , Convert.ToInt32("2E", 16) //「.」
                , Convert.ToInt32("3B", 16) //「;」
                , Convert.ToInt32("3A", 16) //「:」
                , Convert.ToInt32("3F", 16) //「?」
                , Convert.ToInt32("5B", 16) //「[」
                , Convert.ToInt32("5D", 16) //「]」
                , Convert.ToInt32("2018", 16) //「‘」
                , Convert.ToInt32("2019", 16) //「’」
                , Convert.ToInt32("201C", 16) //「“」
                , Convert.ToInt32("201D", 16) //「”」
                , Convert.ToInt32("2026", 16) //「…」
                , Convert.ToInt32("FF0D", 16) //「－」
            };

            return (symbol.IndexOf(utf8Code) != -1);
        }

        private bool IsOtherSymbol(int utf8Code)
        {
            List<int> symbol = new List<int> {
                Convert.ToInt32("26", 16) //「&」
                , Convert.ToInt32("2F", 16) //「/」
            };

            return (symbol.IndexOf(utf8Code) != -1);
        }

        private bool IsBracket(int utf8Code, string str = "", int i = 0)
        {
            //判斷括號位置及是否重複出現
            int lSBracket = Convert.ToInt32("28", 16); //「(」
            int rSBracket = Convert.ToInt32("29", 16); //「)」
            int lBBracket = Convert.ToInt32("FF08", 16); //「（」
            int rBBracket = Convert.ToInt32("FF09", 16); //「）」

            if (String.IsNullOrEmpty(str)) return utf8Code == lSBracket || utf8Code == rSBracket || utf8Code == lBBracket || utf8Code == rBBracket;

            string bracket = Convert.ToChar(utf8Code).ToString();
            string anotherBracket;
            if (str.IndexOf(bracket, i + 1) != -1) { return false; }

            else if (utf8Code == lSBracket)
            {
                anotherBracket = Convert.ToChar(rSBracket).ToString();
                if (str.IndexOf(anotherBracket) == -1 || str.IndexOf(anotherBracket) <= i + 1) { return false; }
                else { return true; }
            }
            else if (utf8Code == rSBracket)
            {
                anotherBracket = Convert.ToChar(lSBracket).ToString();
                if (str.IndexOf(anotherBracket) == -1 || str.IndexOf(anotherBracket) >= i - 1) { return false; }
                else { return true; }
            }
            else if (utf8Code == lBBracket)
            {
                anotherBracket = Convert.ToChar(rBBracket).ToString();
                if (str.IndexOf(anotherBracket) == -1 || str.IndexOf(anotherBracket) <= i + 1) { return false; }
                else { return true; }
            }
            else if (utf8Code == rBBracket)
            {
                anotherBracket = Convert.ToChar(lBBracket).ToString();
                if (str.IndexOf(anotherBracket) == -1 || str.IndexOf(anotherBracket) >= i - 1) { return false; }
                else { return true; }
            }
            else { return false; }
        }

        private bool IsHtmlCharsets(string str)
        {
            Regex regex = new Regex(@"&#?[a-z0-9]{1,};?|\\[ux]{?[\da-fA-F]{1,}}?");
            return regex.IsMatch(str);
        }


        private bool EngAbbreviationValidate()
        {
            var regexResult = RegexHelper.RegexPttern(RegexPattern.EngAbbreviation).Match(Value);
            //WriteService.WriteLog($"context:{_context} regex:{RegexPattern.EngAbbreviation};status:{regexResult.Success}");
            //if (!regexResult.Success && !String.IsNullOrEmpty(_context))
            //    Message = MessageService.Add(Message, $"英文簡稱錯誤：[{ _context}]");
            return regexResult.Success;
        }

        private bool EngWordValidate()
        {
            var isWord = true;
            foreach (var word in RegexHelper.ReplacePunctuationMarks(Value, " ").Split(' '))
            {
                isWord = DictList.Any(x => x.Contains(word.ToLower()) || DictList.Any(y => y.Contains(word)));

                //if (isWord)
                //    WriteService.WriteLog($" context:{_context} ; check:[{word}] ; status:{isWord} ");
                //else
                //{
                //    Message = MessageService.Add(Message, $"英文單字錯誤：[{ word}]");
                //    WriteService.WriteLog($" context:{_context} ; check:[{word}]對應不到英文單字 ; status:{isWord}");
                //}
            }
            return isWord;
        }
    }
}
