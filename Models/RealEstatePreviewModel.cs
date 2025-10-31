using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace VilaniMart.Areas.Home.Models
{
    public class RealEstatePreviewModel
    {
        public string BedRoom { get; set; }
        public string BathRoom { get; set; }
        public string PriceRange { get; set; }
        public string SizeRange { get; set; }
        public string SEO_URL { get; set; }
        public bool IsHeadImageExists { get; set; }

    }
}