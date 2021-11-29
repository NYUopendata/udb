using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.DelayGraduation.Entity
{
    public class DelayFactor
    {
        public string Factor { get; private set; }

        public int Count { get; private set; }

        internal DelayFactor(string factor, int count) => (Factor, Count) = (SwitchValue(factor), count);

        public static DelayFactor FromValue(string factor, int count) => new DelayFactor(factor, count);

        private string SwitchValue(string factor)
        {
            if (Factors.ContainsValue(factor))
                return Factors[factor];
            else
                return factor;
        }

        private Dictionary<string, string> Factors => new Dictionary<string, string>
            {
                {"因畢業學分未修滿因素","1"},
                {"因未通過畢業門檻(條件)因素","2" },
                {"因修讀雙主修因素","3"},
                {"因修讀輔系因素","4"},
                {"因修讀跨校學位因素","5"},
                {"因出國學習因素","6"},
                {"其他因素","7"},
                {"因修讀教育學程(學分學程)因素","8"},
                {"因病因素","9"},
                {"因個人因素","10"},
            };
    }
}
