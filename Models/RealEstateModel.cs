using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using VilaniMart.CompositeXMLNodes;
using Vilani.CompositeXMLNodes;
using VilaniMartVillage.Models;
using VilaniMartVillage.Other;


namespace VilaniMart.Models
{
    [AttributeUsageAttribute(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class RealEstateModel : System.Attribute
    {
        public int PropertyID { get; set; }

        public string XMLFileName { get; set; }
        [Required]
        public string SchemeName { get; set; }
        [Required]
        public string SchemeTitle { get; set; }
        [Required]
        public string SchemeDescription { get; set; }
        [Required]
        public string SchemeAddress { get; set; }
        [Required]
        public string SchemeContact { get; set; }
        [Required]
        public string SchemeLocation { get; set; }

        public string LocalAreaName { get; set; }

        public string SchemeEmail { get; set; }

        public string SchemeWebSite { get; set; }
        [Required]
        public string DeveloperName { get; set; }
        [Required]
        public string DeveloperAddress { get; set; }
        [Required]
        public string DeveloperContactNos { get; set; }
        [Required]
        public string DeveloperWebsite { get; set; }
        [Required]
        public string DeveloperEmail { get; set; }
        [Required]
        public string DeveloperDetails { get; set; }
        [Required]
        public string CoverImage { get; set; }
        [Required]
        public string Image1 { get; set; }

        public string Image2 { get; set; }

        public string Image3 { get; set; }

        public string Image4 { get; set; }

        public string Image5 { get; set; }
        public string Image6 { get; set; }
        public string Image7 { get; set; }
        public string Image8 { get; set; }
        public string Image9 { get; set; }
        public string Image10 { get; set; }
        public string Bedrooms { get; set; }



        public string PlotTypeDesc { get; set; }

        public string Bathrooms { get; set; }
        [Required]
        public string PriceRange { get; set; }
        [Required]
        public string AreaRange { get; set; }
        [Required]
        public string Possession { get; set; }
        [Required]
        public int PropertyType { get; set; }

        public List<SelectListItem> LocalAreas { get; set; }

        public List<CompositeXMLNode> ListOfAdditionalDetails { get; set; }

        public bool IsActive { get; set; }


        public string SEOUrl { get; set; }

        public string HeaderTitle
        {
            get
            {
                return SetHeaderUrl();
            }
        }

        public DateTime ListedDate { get; set; }

        public bool IsFeatured { get; set; }

        public bool IsNewlyLounched { get; set; }

        public string LocatorLatitude { get; set; }
        public string LocatorLongitude { get; set; }


        internal string SetSEOUrl()
        {
            string prefix = SEOHelper.GetBedAprtmentTypeString(this.Bedrooms, this.PropertyType);

            return prefix + " for sale in " + LocalAreaName + " pune at " + SchemeName + " by " + DeveloperName;
        }

        internal string SetHeaderUrl()
        {
            string prefix = SEOHelper.GetBedAprtmentTypeString(this.Bedrooms, this.PropertyType);

            return prefix + " for sale in " + LocalAreaName + ", Pune";
        }
    }
}