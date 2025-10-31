using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace VilaniMartVillage.Other
{
    public class Encryptions
    {
        public static string EncryptID(int identifier)
        {
            Random random = new Random();
            int prefix = random.Next(100, 900);
            int postfix = random.Next(1000, 9000);

            return prefix.ToString() + identifier.ToString() + postfix.ToString();

        }

        public static int DecryptID(string identifier)
        {
            string id = "-1";
            if (identifier.Length >= 7)
            {
                id = identifier.Substring(3, identifier.Length - 7);
            }
            return Convert.ToInt32(id);
        }
    }
}