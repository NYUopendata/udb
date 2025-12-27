using ImportExcel.Kernal;
using ImportExcel.OpenDataInputModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.UlistInputModel
{
    public class MileStone : ValueObject
    {
        public string Id { get; private set; }
        public string Value { get; private set; }

        protected MileStone()
        {
        }

        internal MileStone(string id, string value)
        {
            Id = id;
            Value = value;
        }

        //public static MileStone FromString(string value)
        //    => new MileStone(SwitchValueToId(value), value);

        public static MileStone FromString(string input)
        {
            var id = FindIdByValue(input);
            var value = FindValueById(input);

            // If neither transformation works, input could be returned as a value with no corresponding Id.
            return new MileStone(id ?? input, value ?? input);
        }

        private static Dictionary<string, List<string>> idToValuesMap = new Dictionary<string, List<string>>
        {
            { "Build", new List<string>{ "創校" } },
            { "Modify", new List<string>{ "改名", "校名變更" } },
            { "Reform", new List<string>{ "改制", "改制科大", "改名科大" } }
        };

        private static string FindIdByValue(string value)
        {
            foreach (var pair in idToValuesMap)
            {
                if (pair.Value.Contains(value))
                {
                    return pair.Key;
                }
            }
            return null;
        }

        private static string FindValueById(string id)
        {
            if (idToValuesMap.TryGetValue(id, out var values))
            {
                // In case of multiple values for an id, you need a rule to decide which one to return.
                // For this example, we're returning the first match.
                return values.FirstOrDefault();
            }
            return null;
        }

        //private static string SwitchValueToId(string input)
        //{
        //    if (valueToIdMap.TryGetValue(input, out var id))
        //        return id;

        //    // Check if the input is a key in the ID-to-value map
        //    if (idToValueMap.TryGetValue(input, out var value))
        //        return value;

        //    //if (value == "創校")
        //    //    return "Build";
        //    //if (value == "改名")
        //    //    return "Modify";
        //    //if (value == "改制")
        //    //    return "Reform";
        //    //if(value== "改制科大")
        //    //    return "Reform";
        //    //if (value == "校名變更")
        //    //    return "Modify";
        //    //if(value== "改名科大")
        //    //    return "Reform";
        //    return string.Empty;
        //}

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return Id;
            yield return Value;
        }
    }
}