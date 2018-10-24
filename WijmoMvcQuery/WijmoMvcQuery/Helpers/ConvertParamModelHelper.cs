namespace WijmoMvcQuery.Helpers
{
    public class ConvertParamModelHelper
    {
        //轉換參數之中英字，以供Sql使用
        public static string ConvertChEn(string Param, string DEP_DET_NAME)
        {
            if (!string.IsNullOrEmpty(DEP_DET_NAME))
            {
                switch (Param)
                {
                    case "博士":
                        Param = "D";
                        break;

                    case "碩士":
                        Param = "M";
                        break;

                    case "學士":
                        Param = "B";
                        break;

                    case "副學士":
                        Param = "B1";
                        break;

                    case "D":
                        Param = "博士";
                        break;

                    case "M":
                        Param = "碩士";
                        break;

                    case "B":
                        Param = "學士";
                        break;

                    case "B1":
                        Param = "副學士";
                        break;
                }
            }
            else
            {
                switch (Param)
                {
                    case "北":
                        Param = "N";
                        break;

                    case "中":
                        Param = "M";
                        break;

                    case "南":
                        Param = "S";
                        break;

                    case "東":
                        Param = "E";
                        break;

                    case "離島":
                        Param = "O";
                        break;

                    case "國立":
                        Param = "PUBLIC";
                        break;

                    case "私立":
                        Param = "PRIVATE";
                        break;

                    case "技專":
                        Param = "Tech";
                        break;

                    case "大學":
                        Param = "Reg";
                        break;

                    case "軍警":
                        Param = "Mil";
                        break;

                    case "空大":
                        Param = "Air";
                        break;

                    case "N":
                        Param = "北";
                        break;

                    case "M":
                        Param = "中";
                        break;

                    case "S":
                        Param = "南";
                        break;

                    case "E":
                        Param = "東";
                        break;

                    case "O":
                        Param = "離島";
                        break;

                    case "PUBLIC":
                        Param = "國立";
                        break;

                    case "PRIVATE":
                        Param = "私立";
                        break;

                    case "Tech":
                        Param = "技專";
                        break;

                    case "Reg":
                        Param = "大學";
                        break;

                    case "Mil":
                        Param = "軍警";
                        break;

                    case "Air":
                        Param = "空大";
                        break;

                    case "Rel":
                        Param = "宗教研修學院";
                        break;

                    case "宗教研修學院":
                        Param = "Rel";
                        break;
                }
            }

            return Param;
        }
    }
}