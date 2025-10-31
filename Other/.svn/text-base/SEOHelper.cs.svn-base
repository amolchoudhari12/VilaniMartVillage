using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace VilaniMartVillage.Other
{
    public class SEOHelper
    {

        public static string GetBedAprtmentTypeString(string bedrooms, int propertyType)
        {
            string prefix = string.Empty;

            switch (propertyType)
            {
                case 1:
                    prefix = bedrooms + " apartments";
                    break;

                case 2:
                    prefix = bedrooms + " villas";
                    break;
                case 3:
                    prefix = bedrooms + " rowhouses";
                    break;
                case 4:
                    prefix = "plots";
                    break;
                case 5:
                    prefix = bedrooms + " bunglows";
                    break;
                case 6:
                    prefix = bedrooms + " penthouses";
                    break;
                default:
                    prefix = "properties";
                    break;
            }
            return prefix;
        }
    }
}