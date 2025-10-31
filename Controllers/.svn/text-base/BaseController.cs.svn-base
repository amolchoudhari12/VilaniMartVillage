using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using VilaniMart.Models;
using System.Configuration;
using VilaniMart.Areas.Home.Models;
using VilaniMartVillage.Models;
using VilaniMartVillage.Other;

namespace VilaniMart.Areas
{
    public class BaseController : Controller
    {
        public BaseController()
        {
            ViewBag.Description = "search for plots, properties and real estate on Pune's largest list of properties for sale . Find homes for sale, plots , houses and flats for buy and sale";
            ViewBag.Keywords = "pune plots, resedential plots in pune , pune properties, pune residential property, properties in pune,  pune property rates, pune property prices, property rates in pune, flats pune," +
    "row house pune, apartment pune, apartments in pune, shops in pune,farm house pune, land for sale pune";
        }
        //protected virtual void EndExecute(IAsyncResult asyncResult);

        protected List<LocalAreaData> GetLocalAreaData()
        {
            List<LocalAreaData> localAreas = Common.DeserializeLocalAreaDataFromXML(ConfigurationManager.AppSettings["XMLDBServer_Path"]);
            return localAreas;
        }


        protected List<RealEstateModel> GetPropertySchemeListByArea(string areaFileName)
        {
            List<RealEstateModel> propertySchems = Common.DeserializePropertySchemesFromXML(ConfigurationManager.AppSettings["XMLDBServer_Path"], areaFileName);
            return propertySchems;
        }


        protected List<RealEstateModel> GetPropertySchemeList()
        {
            List<RealEstateModel> propertySchems = new List<RealEstateModel>();

            foreach (var item in GetLocalAreaData())
            {
                propertySchems.AddRange(Common.DeserializePropertySchemesFromXML(ConfigurationManager.AppSettings["XMLDBServer_Path"], item.FileName));
            }

            return propertySchems;
        }
        [HttpGet]
        public List<LocalAreaData> GetLocalAreaData(string searchText)
        {
            List<LocalAreaData> localAreas = Common.DeserializeLocalAreaDataFromXML(ConfigurationManager.AppSettings["XMLDBServer_Path"]);
            return localAreas;
        }



        protected List<RequirementModel> GetAllRequirements(string requirementFileName)
        {
            List<RequirementModel> requirements = Common.DeserializeRequirementsFromXML(ConfigurationManager.AppSettings["XMLDBServer_Path"], requirementFileName);
            return requirements;
        }


        protected List<ContactUs> GetAllContactedList(string contactUsFileName)
        {
            List<ContactUs> contactedList = Common.DeserializeContactUsFromXML(ConfigurationManager.AppSettings["XMLDBServer_Path"], contactUsFileName);
            return contactedList;
        }


        protected List<RealEstateResults> MapRealEstateModelToResult(List<RealEstateModel> propertyList)
        {
            List<RealEstateResults> model = new List<RealEstateResults>();

            foreach (var item in propertyList)
            {
                RealEstateResults temp = new RealEstateResults();
                temp.PropertyID = Encryptions.EncryptID(item.PropertyID);
                temp.SizeRange = item.AreaRange;
                temp.PriceRange = item.PriceRange;
                temp.HeaderImageURL = item.CoverImage;
                temp.SchemeName = item.SchemeName;
                temp.LocalArea = item.LocalAreaName;

                temp.SEOUrl = item.SEOUrl;

                if (item.PropertyType == Convert.ToInt16(PropertyTypeEnum.Plot))
                {
                    temp.PlotTypeDesc = item.PlotTypeDesc;

                }
                else
                {
                    temp.BedRooms = item.Bedrooms;
                }

                model.Add(temp);
            }


            return model;
        }


        [HttpGet]
        public ActionResult FooterLocalAreaUrls()
        {
            List<LocalAreaData> localAreas = GetLocalAreaData().Where(x => x.IsActive == true).Take(5).ToList();

            List<SEOUrls> footerUrls = new List<SEOUrls>();

            foreach (var item in localAreas)
            {
                SEOUrls temp = new SEOUrls();

                temp.ID = Encryptions.EncryptID(Convert.ToInt32(item.Key));
                temp.LocalAreaName = item.LocalAreaName;
                temp.UrlDisplayName = "Properties in " + item.LocalAreaName;
                temp.SEOUrl = "properties for buy sale in " + item.LocalAreaName;
                temp.ActionName = "../puneproperties/searcharea/";

                footerUrls.Add(temp);

            }

            return PartialView("SEOUrls", footerUrls);
        }

        [HttpGet]
        public ActionResult FooterProjectsUrls()
        {
            List<RealEstateModel> properties = GetPropertySchemeList().Where(x => x.IsActive == true).OrderByDescending(x => x.ListedDate).Take(5).ToList();

            List<SEOUrls> footerUrls = new List<SEOUrls>();

            foreach (var item in properties)
            {
                SEOUrls temp = new SEOUrls();

                temp.ID = Encryptions.EncryptID(Convert.ToInt32(item.PropertyID));
                temp.LocalAreaName = item.LocalAreaName;
                temp.UrlDisplayName = item.SchemeName + " by " + item.DeveloperName;
                temp.SEOUrl = "properties for buy sale in " + item.LocalAreaName + " at " + item.SchemeName + " by " + item.DeveloperName;
                temp.ActionName = "../puneproperties/forsale/";
                footerUrls.Add(temp);

            }

            return PartialView("SEOUrls", footerUrls);
        }

        public List<SEOUrls> GetSimilarProperties(int peoprtyId)
        {
            try
            {
                List<SEOUrls> similarProperties = null;
                List<RealEstateModel> propertyList = GetPropertySchemeList().ToList();
                string localAreaXMlFileName = propertyList.Where(p => p.PropertyID == peoprtyId && p.IsActive == true).FirstOrDefault().XMLFileName;
                List<RealEstateModel> nearbyProperties = GetPropertySchemeListByArea(localAreaXMlFileName).Where(x => x.IsActive == true).ToList();
                if (nearbyProperties.Count > 0)
                {
                    similarProperties = new List<SEOUrls>();
                    for (int i = 0; i < nearbyProperties.Count; i++)
                    {
                        if (i == 10)
                        {
                            break;
                        }
                        SEOUrls seoUrl = new SEOUrls();
                        seoUrl.ActionName = "../puneproperties/forsale/";
                        seoUrl.ID = Encryptions.EncryptID(nearbyProperties[i].PropertyID);
                        seoUrl.LocalAreaName = nearbyProperties[i].LocalAreaName;
                        seoUrl.UrlDisplayName = nearbyProperties[i].SchemeTitle + " at " + nearbyProperties[i].LocalAreaName + " by " + nearbyProperties[i].DeveloperName;
                        seoUrl.SEOUrl = nearbyProperties[i].SchemeTitle + " at " + nearbyProperties[i].LocalAreaName + " by " + nearbyProperties[i].DeveloperName;

                        similarProperties.Add(seoUrl);
                    }
                }
                return similarProperties;

            }
            catch (Exception ex)
            {

                throw;
            }

        }

        public List<SEOUrls> GetSimilarPropertiesInCity(int peoprtyId)
        {
            try
            {
                List<SEOUrls> similarProperties = null;
                List<RealEstateModel> propertyList = GetPropertySchemeList().ToList();
                RealEstateModel property = propertyList.Where(p => p.PropertyID == peoprtyId).FirstOrDefault();
                List<RealEstateModel> similarPropertiesInCity = propertyList.Where(x => x.PropertyType == property.PropertyType && x.IsActive == true).ToList();


                if (similarPropertiesInCity.Count > 0)
                {
                    similarProperties = new List<SEOUrls>();
                    for (int i = 0; i < similarPropertiesInCity.Count; i++)
                    {
                        if (i == 10)
                        {
                            break;
                        }
                        SEOUrls seoUrl = new SEOUrls();
                        seoUrl.ActionName = "../puneproperties/forsale/";
                        seoUrl.ID = Encryptions.EncryptID(similarPropertiesInCity[i].PropertyID);
                        seoUrl.LocalAreaName = similarPropertiesInCity[i].LocalAreaName;
                        seoUrl.UrlDisplayName = similarPropertiesInCity[i].SchemeTitle + " at " + similarPropertiesInCity[i].LocalAreaName + " by " + similarPropertiesInCity[i].DeveloperName;
                        seoUrl.SEOUrl = similarPropertiesInCity[i].SchemeTitle + " at " + similarPropertiesInCity[i].LocalAreaName + " by " + similarPropertiesInCity[i].DeveloperName;

                        similarProperties.Add(seoUrl);
                    }
                }
                return similarProperties;

            }
            catch (Exception ex)
            {

                throw;
            }

        }




        protected void UpdateProeprtyScheme(RealEstateModel propertyScheme, string filename)
        {
            List<RealEstateModel> propertySchems = GetPropertySchemeListByArea(filename);

            RealEstateModel toBeRemoved = propertySchems.Where(x => x.PropertyID == propertyScheme.PropertyID).FirstOrDefault();

            if (toBeRemoved.ListOfAdditionalDetails.Count > 0)
                Session["AdditionalDetails"] = toBeRemoved.ListOfAdditionalDetails;


            //Remoeve the existsing proeprtyScheme from XML List
            propertySchems.Remove(toBeRemoved);

            propertySchems.Add(propertyScheme);

            Common.SerializeToPropertyScheme(propertySchems, ConfigurationManager.AppSettings["XMLDBServer_Path"], filename);
            TempData["Message"] = "Proeprty Scheme [ " + propertyScheme.SchemeName + " ] Updated Successfully.";

        }

        protected SEOPage GetPropertSEOPage(PropertyPreviewSummary model)
        {
            SEOPage sEOPage = new SEOPage();
            sEOPage.Title = model.PropertyPreview.SEOUrl;

            string bedroomAprtmentType = SEOHelper.GetBedAprtmentTypeString(model.PropertyPreview.Bedrooms, model.PropertyPreview.PropertyType);

            sEOPage.Keywords = "Plots , Property, Properties in pune, Apartments," + bedroomAprtmentType + " , Apartment, Available, sale, " + model.PropertyPreview.LocalAreaName + ", Pune";
            sEOPage.Description = bedroomAprtmentType + " for Sale in Pune for price of " + model.PropertyPreview.PriceRange + " developed by " + model.PropertyPreview.DeveloperName + ", detail of Map location, Nearby services, Floor plans, Specification and amenities.";

            return sEOPage;

        }

    }
}