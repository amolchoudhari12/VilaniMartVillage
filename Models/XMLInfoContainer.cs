using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using VilaniMartVillage.Models;

namespace VilaniMart.Areas.ManageSchemes.Models
{
    public class XMLInfoContainer
    {
        public int PropertyID { get; set; }
        public string SEOUrlToEdit { get; set; }
        public List<XMLParentChilds> ListOfXMLParentChilds { get; set; }
    
    }
}