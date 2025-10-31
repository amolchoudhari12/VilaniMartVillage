using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using VilaniMart.Areas.Home.Models;
using VilaniMart.Models;
using System.Configuration;
using System.Web.Helpers;
using VilaniMartVillage.Other;
using VilaniMartVillage.Models;

namespace VilaniMart.Areas.Home.Controllers
{
    public class HomeController : BaseController
    {
        //
        // GET: /Home/Index/

        public ActionResult Index()
        {

            HomeModel model = new HomeModel();
            model.HeaderImages = new Dictionary<string, string>();
            var listedProperties = GetPropertySchemeList().OrderByDescending(x => x.ListedDate).ToList();
            model.AnnoucementUrls = GetNewLounchedProjects(listedProperties);

            int counter = 0;
            foreach (var item in listedProperties)
            {
                try
                {
                    if (counter == 9)
                        break;
                    if (item.IsActive)
                    {
                       model.HeaderImages.Add(item.SchemeTitle, item.CoverImage);
                        counter++;
                    }
                }
                catch (Exception)
                {

                    continue;
                }


            }
            var localAreas = GetLocalAreaData();
            ViewData[Constants.LOCALAREA] = new SelectList(localAreas, "Key", "LocalAreaName");
        
            return View("Home", model);
        }

        private List<SEOUrls> GetNewLounchedProjects(List<RealEstateModel> listedProperties)
        {
            var newlyLouncheds = listedProperties.Where(x => x.IsNewlyLounched == true && x.IsActive ==true).ToList();
            List<SEOUrls> annoucementUrls = new List<SEOUrls>();

            int counter = 0;

            foreach (var item in newlyLouncheds)
            {
                if (counter > 5)
                    break;
                SEOUrls temp = new SEOUrls()
                     {
                         ActionName = "../puneproperties/forsale/",
                         ID = Encryptions.EncryptID(item.PropertyID),
                         LocalAreaName = item.LocalAreaName,
                         UrlDisplayName = item.SchemeTitle + " at " + item.LocalAreaName + " by " + item.DeveloperName,
                         SEOUrl = item.SchemeTitle + " at " + item.LocalAreaName + " by " + item.DeveloperName
                     };
      

                annoucementUrls.Add(temp);

                counter++;
            }

            return annoucementUrls;
        }

        public ActionResult PropertyResults(int? id)
        {
            //TODO::
            //System.Threading.Thread.Sleep(3000);
            int skipCount = (int)id * 8;
            List<RealEstateModel> propertyList = GetPropertySchemeList().Where(x => x.IsActive == true).Skip(skipCount).Take(8).ToList();
            List<RealEstateResults> model = MapRealEstateModelToResult(propertyList);
            ViewBag.PageNumber = id + 2;

            if (model.Count == 0)
            {
                ViewBag.PageNumber = -1;
            }
            return PartialView(model);
        }



        public ActionResult Aboutus()
        {
            return View();
        }

        public ActionResult About()
        {
            return View();
        }


        [HttpGet]
        public ActionResult SearchPropertyResult(int id)
        {
            var properties = GetPropertySchemeList();
            string localAreaName = GetLocalAreaData().Where(item => item.Key == Convert.ToString(id)).SingleOrDefault().FileName;
            var propertyList = GetPropertySchemeListByArea(localAreaName);
            ViewBag.PageNumber = -1;
            return PartialView("PropertyResults", MapRealEstateModelToResult(propertyList));
        }

        [HttpPost]
        public List<LocalAreaData> GetLocalAreaListAjax(string text, int maxResults)
        {
            return GetLocalAreaData();
        }



        public ActionResult PropertyListing(int? id, string propertyName)
        {
            var model = new PropertyPreviewSummary();
            model.PropertyPreview = (from s in GetPropertySchemeList() where s.PropertyID == (int)id select s).FirstOrDefault();

            // Redirect to proper name
            if (propertyName != null && propertyName != model.PropertyPreview.SEOUrl.ToSeoUrl())
            {
                return RedirectToActionPermanent("PropertyListing", new { id = id, name = model.PropertyPreview.SEOUrl.ToSeoUrl() });
            }
            model.SimilarPropertiesInLocalArea = GetSimilarProperties(model.PropertyPreview.PropertyID);
            return PartialView("PropertyPerviewSummary", model);

        }

        public ActionResult ContactUs()
        {
            return View();
        }

        [HttpPost]
        public ActionResult ContactUs(ContactUs model)
        {
            return View();
        }



    }
}
