using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using VilaniMart.Models;
using VilaniMart.Areas;
using System.Web.Helpers;
using VilaniMartVillage.Other;
using VilaniMart.Areas.Home.Models;
using VilaniMartVillage.Models;

namespace VilaniMartVillage.Controllers
{
    public class PunePropertiesController : BaseController
    {



        public ActionResult ForSale(string property, string id)
        {

            try
            {
                if (id.Length < 8)
                {
                    return null;
                }
                int propertyID = Encryptions.DecryptID(id);
                var model = new PropertyPreviewSummary();
                model.PropertyPreview = (from s in GetPropertySchemeList() where s.PropertyID == (int)propertyID select s).FirstOrDefault();

                // Redirect to proper name
                if (property != null && property != model.PropertyPreview.SEOUrl.ToSeoUrl())
                {
                    return RedirectToActionPermanent("../puneproperties/forsale/", new { property = model.PropertyPreview.SEOUrl.ToSeoUrl(), id = id, });
                }
                model.SimilarPropertiesInLocalArea = new List<VilaniMartVillage.Models.SEOUrls>();
                model.SimilarPropertiesInLocalArea = GetSimilarProperties(model.PropertyPreview.PropertyID);
                //TODO: Amol fill seo url for city
                model.SimilarPropertiesInCity = GetSimilarPropertiesInCity(model.PropertyPreview.PropertyID);

                model.SEOPage = GetPropertSEOPage(model);
                ViewBag.Description = model.SEOPage.Description;
                ViewBag.Keywords = model.SEOPage.Keywords;
                return PartialView("PropertyPreviewSummary", model);
            }
            catch (Exception)
            {
                return View("Error");
            }

        }



        public ActionResult SearchArea(string id, string property)
        {

            try
            {
                if (id.Length < 8)
                    return null;
                int localAreaID = Encryptions.DecryptID(id);

                
                var localArea = GetLocalAreaData().Where(item => item.Key == Convert.ToString(localAreaID)).SingleOrDefault();
                string localAreaName = localArea.FileName;
                var propertyList = GetPropertySchemeListByArea(localAreaName).Where(x=>x.IsActive == true).ToList();

                List<RealEstateResults> model = MapRealEstateModelToResult(propertyList);

                ViewBag.AreaName = localArea.LocalAreaName;
                ViewBag.PageNumber = -1;

                return View(model);
            }
            catch (Exception ex)
            {
                return View("Error");
            }

        }



    }
}
