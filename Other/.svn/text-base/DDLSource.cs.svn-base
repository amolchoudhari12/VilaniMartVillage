using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace VilaniMartVillage
{
    public class SelectOptionsDTO
    {
        public int ID { get; set; }
        public string Name { get; set; }
    }


    public class DDLSource
    {
        public static System.Collections.IEnumerable CreateDropDownFromENUM(Type enumType)
        {
            string[] names = Enum.GetNames(enumType);

            Array values = Enum.GetValues(enumType);

            IList<SelectOptionsDTO> items = new List<SelectOptionsDTO>();

            for (int i = 0; i < names.Length; i++)
            {

                int val = (int)values.GetValue(i);

                items.Add(new SelectOptionsDTO
                {
                    Name = names[i],
                    ID = val
                });
            }
            return items;
        }

    }
}