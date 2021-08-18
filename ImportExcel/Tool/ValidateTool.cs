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
              
        public static bool AddressValidate(string address, string city)
        {
            bool result;
            //address = "臺北市文山區指南路2段64號";
            //city = "嘉義市";
            if (address.Contains(city))
                result = true;
            else
                result = false;
            return result;
        }

        public static bool TaiwanAreaValidate(string city, string area)
        {
            //city = "臺北市";
            //area = "文山區x";            
            city = Regex.Replace(city, @"\s", "");
            area = Regex.Replace(area, @"\s", "");
            bool result = true;
            var CityArea = new List<UniversityAddress>();
            CityArea.Add(new UniversityAddress() { City = "臺北市", AreaGroup = "中正區、大同區、中山區、松山區、大安區、萬華區、信義區、士林區、北投區、內湖區、南港區、文山區" });
            CityArea.Add(new UniversityAddress() { City = "新北市", AreaGroup = "板橋區、新莊區、中和區、永和區、土城區、樹林區、三峽區、鶯歌區、三重區、蘆洲區、五股區、泰山區、林口區、八里區、淡水區、三芝區、石門區、金山區、萬里區、汐止區、瑞芳區、貢寮區、平溪區、雙溪區、新店區、深坑區、石碇區、坪林區、烏來區" });
            CityArea.Add(new UniversityAddress() { City = "桃園市", AreaGroup = "桃園區、中壢區、平鎮區、八德區、楊梅區、蘆竹區、大溪區、龍潭區、龜山區、大園區、觀音區、新屋區、復興區" });
            CityArea.Add(new UniversityAddress() { City = "臺中市", AreaGroup = "中區、東區、南區、西區、北區、北屯區、西屯區、南屯區、太平區、大里區、霧峰區、烏日區、豐原區、后里區、石岡區、東勢區、新社區、潭子區、大雅區、神岡區、大肚區、沙鹿區、龍井區、梧棲區、清水區、大甲區、外埔區、大安區、和平區" });
            CityArea.Add(new UniversityAddress() { City = "臺南市", AreaGroup = "中西區、東區、南區、北區、安平區、安南區、永康區、歸仁區、新化區、左鎮區、玉井區、楠西區、南化區、仁德區、關廟區、龍崎區、官田區、麻豆區、佳里區、西港區、七股區、將軍區、學甲區、北門區、新營區、後壁區、白河區、東山區、六甲區、下營區、柳營區、鹽水區、善化區、大內區、山上區、新市區、安定區" });
            CityArea.Add(new UniversityAddress() { City = "高雄市", AreaGroup = "楠梓區、左營區、鼓山區、三民區、鹽埕區、前金區、新興區、苓雅區、前鎮區、旗津區、小港區、鳳山區、大寮區、鳥松區、林園區、仁武區、大樹區、大社區、岡山區、路竹區、橋頭區、梓官區、彌陀區、永安區、燕巢區、田寮區、阿蓮區、茄萣區、湖內區、旗山區、美濃區、內門區、杉林區、甲仙區、六龜區、茂林區、桃源區、那瑪夏區" });
            CityArea.Add(new UniversityAddress() { City = "基隆市", AreaGroup = "基隆市、仁愛區、中正區、信義區、中山區、安樂區、暖暖區、七堵區" });
            CityArea.Add(new UniversityAddress() { City = "新竹市", AreaGroup = "新竹市、東區、北區、香山區" });
            CityArea.Add(new UniversityAddress() { City = "嘉義市", AreaGroup = "嘉義市、東區、西區" });
            CityArea.Add(new UniversityAddress() { City = "新竹縣", AreaGroup = "竹北市、竹東鎮、新埔鎮、關西鎮、湖口鄉、新豐鄉、峨眉鄉、寶山鄉、北埔鄉、芎林鄉、橫山鄉、尖石鄉、五峰鄉" });
            CityArea.Add(new UniversityAddress() { City = "苗栗縣", AreaGroup = "苗栗市、頭份市、竹南鎮、後龍鎮、通霄鎮、苑裡鎮、卓蘭鎮、造橋鄉、西湖鄉、頭屋鄉、公館鄉、銅鑼鄉、三義鄉、大湖鄉、獅潭鄉、三灣鄉、南庄鄉、泰安鄉" });
            CityArea.Add(new UniversityAddress() { City = "彰化縣", AreaGroup = "彰化市、員林市、和美鎮、鹿港鎮、溪湖鎮、二林鎮、田中鎮、北斗鎮、花壇鄉、芬園鄉、大村鄉、永靖鄉、伸港鄉、線西鄉、福興鄉、秀水鄉、埔心鄉、埔鹽鄉、大城鄉、芳苑鄉、竹塘鄉、社頭鄉、二水鄉、田尾鄉、埤頭鄉、溪州鄉" });
            CityArea.Add(new UniversityAddress() { City = "南投縣", AreaGroup = "南投市、埔里鎮、草屯鎮、竹山鎮、集集鎮、名間鄉、鹿谷鄉、中寮鄉、魚池鄉、國姓鄉、水里鄉、信義鄉、仁愛鄉" });
            CityArea.Add(new UniversityAddress() { City = "雲林縣", AreaGroup = "斗六市、斗南鎮、虎尾鎮、西螺鎮、土庫鎮、北港鎮、林內鄉、古坑鄉、大埤鄉、莿桐鄉、褒忠鄉、二崙鄉、崙背鄉、麥寮鄉、臺西鄉、東勢鄉、元長鄉、四湖鄉、口湖鄉、水林鄉" });
            CityArea.Add(new UniversityAddress() { City = "嘉義縣", AreaGroup = "太保市、朴子市、布袋鎮、大林鎮、民雄鄉、溪口鄉、新港鄉、六腳鄉、東石鄉、義竹鄉、鹿草鄉、水上鄉、中埔鄉、竹崎鄉、梅山鄉、番路鄉、大埔鄉、阿里山鄉" });
            CityArea.Add(new UniversityAddress() { City = "屏東縣", AreaGroup = "屏東市、潮州鎮、東港鎮、恆春鎮、萬丹鄉、長治鄉、麟洛鄉、九如鄉、里港鄉、鹽埔鄉、高樹鄉、萬巒鄉、內埔鄉、竹田鄉、新埤鄉、枋寮鄉、新園鄉、崁頂鄉、林邊鄉、南州鄉、佳冬鄉、琉球鄉、車城鄉、滿州鄉、枋山鄉、霧臺鄉、瑪家鄉、泰武鄉、來義鄉、春日鄉、獅子鄉、牡丹鄉、三地門鄉" });
            CityArea.Add(new UniversityAddress() { City = "宜蘭縣", AreaGroup = "宜蘭市、頭城鎮、羅東鎮、蘇澳鎮、礁溪鄉、壯圍鄉、員山鄉、冬山鄉、五結鄉、三星鄉、大同鄉、南澳鄉" });
            CityArea.Add(new UniversityAddress() { City = "花蓮縣", AreaGroup = "花蓮市、鳳林鎮、玉里鎮、新城鄉、吉安鄉、壽豐鄉、光復鄉、豐濱鄉、瑞穗鄉、富里鄉、秀林鄉、萬榮鄉、卓溪鄉" });
            CityArea.Add(new UniversityAddress() { City = "臺東縣", AreaGroup = "臺東市、成功鎮、關山鎮、長濱鄉、池上鄉、東河鄉、鹿野鄉、卑南鄉、大武鄉、綠島鄉、太麻里鄉、海端鄉、延平鄉、金峰鄉、達仁鄉、蘭嶼鄉" });
            CityArea.Add(new UniversityAddress() { City = "澎湖縣", AreaGroup = "馬公市、湖西鄉、白沙鄉、西嶼鄉、望安鄉、七美鄉" });
            CityArea.Add(new UniversityAddress() { City = "金門縣", AreaGroup = "金城鎮、金湖鎮、金沙鎮、金寧鄉、烈嶼鄉、烏坵鄉" });
            CityArea.Add(new UniversityAddress() { City = "連江縣", AreaGroup = "南竿鄉、北竿鄉、莒光鄉、東引鄉" });


            if (CityArea.Any(y => y.City.Equals(city)))
                result = CityArea.Where(y => y.City.Equals(city)).Select(y => y.AreaGroup).Any(y => y.Contains(area));
            else
                result = false;

            return result;
        }

    }
}
