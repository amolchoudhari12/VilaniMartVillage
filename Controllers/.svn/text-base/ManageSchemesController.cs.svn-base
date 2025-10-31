using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using VilaniMart.Models;
using Vilani.CompositeXMLNodes;
using System.Configuration;
using VilaniMart.Areas.ManageSchemes.Models;
using VilaniMartVillage;
using VilaniMartVillage.Other;

namespace VilaniMart.Areas.ManageSchemes.Controllers
{
    [Authorize]
    public class ManageSchemesController : BaseController
    {
        //
        // GET: /ManageRealEstateScheme/


        public ActionResult Index()
        {
            List<RealEstateModel> model = GetPropertySchemeList();
            return View(model);
        }


        public ActionResult AddScheme()
        {
            RealEstateModel model = new RealEstateModel();
            model.LocalAreas = GetLocalAreas();
            var propertyType = new SelectList(GetPropertyTypes(), "ID", "Name");
            ViewBag.PropertyTypeID = propertyType;

            return View(model);
        }

        internal static System.Collections.IEnumerable GetPropertyTypes()
        {
            return DDLSource.CreateDropDownFromENUM(typeof(PropertyTypeEnum));
        }

        [HttpPost]
        public ActionResult AddScheme(RealEstateModel model)
        {
            try
            {
                List<LocalAreaData> localAreas = GetLocalAreaData();
                model.LocalAreaName = localAreas.Where(x => x.Key == model.SchemeLocation).FirstOrDefault().LocalAreaName;
                model.ListedDate = System.DateTime.Now;
                TempData["SEOUrl"] = model.SEOUrl = model.SetSEOUrl();


                string fileName = (from s in localAreas where s.Key == model.SchemeLocation select s.FileName).FirstOrDefault();

                if (ValidatePropertyDetails(model))
                {
                    model.PropertyID = GetPropertySchemeList().Count + 1;
                    model.XMLFileName = fileName;
                    AddProeprtyScheme(model, fileName);
                    return RedirectToAction("../Image/Upload/" + model.PropertyID.ToString());

                }
                else
                {
                    return View(model);
                }
            }
            catch (Exception ex)
            {
                TempData["Message"] = "Error While Adding Local Area \n" + ex.Message;
            }

            return RedirectToAction("Index");
        }

        public ActionResult AdditionalDetailsView(CompositeXMLNode model)
        {
            return View(model);
        }

        public ActionResult AddSchemeMoreDetails(int? id)
        {

            XMLInfoContainer model = new XMLInfoContainer();

            model.PropertyID = (int)id;
            model.SEOUrlToEdit = TempData["SEOUrl"] as string;
            model.ListOfXMLParentChilds = new List<XMLParentChilds>();

            XMLParentChilds temp;

            for (int i = 0; i < 15; i++)
            {
                temp = new XMLParentChilds();
                temp.ListOfValues = new List<string>();

                for (int j = 0; j < 15; j++)
                {
                    temp.ListOfValues.Add(string.Empty);
                }

                model.ListOfXMLParentChilds.Add(temp);
            }


            return View(model);
        }

        [HttpPost]
        public ActionResult AddSchemeMoreDetails(XMLInfoContainer model)
        {

            try
            {
                //First Fetch the Proeprty Scheme From XML
                RealEstateModel propertScheme = new RealEstateModel();

                string fileName = (from s in GetPropertySchemeList() where s.PropertyID == model.PropertyID select s.XMLFileName).FirstOrDefault();

                List<RealEstateModel> propertiesInArea = GetPropertySchemeListByArea(fileName);

                //Assign Additional Features
                propertScheme = propertiesInArea.Where(x => x.PropertyID == model.PropertyID).FirstOrDefault();
                propertScheme.ListOfAdditionalDetails = SetAdditionalFeaturesFromModel(model);
                propertScheme.IsActive = true;
                propertScheme.SEOUrl = model.SEOUrlToEdit;

                //Add new Scheme with additional Details 
                UpdateProeprtyScheme(propertScheme, fileName);

                return RedirectToActionPermanent("PropertyPreviewPage/" + model.PropertyID);

            }
            catch (Exception ex)
            {
                TempData["Message"] = "Error While Saving additional details \n" + ex.Message;
                throw;
            }


            return RedirectToAction("Index");
        }



        private List<CompositeXMLNode> SetAdditionalFeaturesFromModel(XMLInfoContainer model)
        {
            List<CompositeXMLNode> featuresList = new List<CompositeXMLNode>();

            foreach (var parent in model.ListOfXMLParentChilds)
            {
                if (parent.ParentName != string.Empty && parent.ParentName != null)
                {
                    int counterParent = 1;
                    if (parent.ListOfValues.Count > 0)
                    {
                        CompositeXMLNode node = new CompositeXMLNode();
                        node.Key = counterParent.ToString();
                        node.Value = parent.ParentName;
                        node.ListOfChilds = new List<CompositeXMLNodes.XMLNodeComponent>();
                        int counter = 1;
                        foreach (var child in parent.ListOfValues)
                        {
                            if (child != string.Empty)
                            {
                                node.ListOfChilds.Add(new LeafXMLNode(counter.ToString(), child));
                                counter++;
                            }
                        }
                        counterParent++;

                        featuresList.Add(node);
                    }
                }
            }

            return featuresList;
        }

        private void AddProeprtyScheme(RealEstateModel model, string filename)
        {
            List<RealEstateModel> propertySchems = GetPropertySchemeListByArea(filename);

            propertySchems.Add(model);
            Common.SerializeToPropertyScheme(propertySchems, ConfigurationManager.AppSettings["XMLDBServer_Path"], filename);
            TempData["Message"] = "Proeprty Scheme [ " + model.SchemeName + " ] Added Successfully.";

        }




        public ActionResult EditSchemeDetails(int? id)
        {
            RealEstateModel model = (from s in GetPropertySchemeList() where s.PropertyID == (int)id select s).FirstOrDefault();
            model.LocalAreas = GetLocalAreas();
            return View(model);
        }


        [HttpPost]
        public ActionResult EditSchemeDetails(RealEstateModel model)
        {
            try
            {

                List<RealEstateModel> propertySchems = GetPropertySchemeListByArea(model.XMLFileName);

                if (ValidatePropertyDetails(model))
                {
                    model.IsActive = true;
                    UpdateProeprtyScheme(model, model.XMLFileName);
                }
                else
                {
                    return View(model);
                }

                return RedirectToAction("EditSchemeMoreDetails/" + model.PropertyID.ToString());

            }
            catch (Exception ex)
            {
                TempData["Message"] = "Error While Editing Property Scheme \n" + ex.Message;
            }

            return RedirectToAction("Index");
        }


        public ActionResult EditSchemeMoreDetails(int? id)
        {
            RealEstateModel schemeDetails = (from s in GetPropertySchemeList() where s.PropertyID == (int)id select s).FirstOrDefault();

            //retriving the valus from sessions
            if (Session["AdditionalDetails"] != null)
                schemeDetails.ListOfAdditionalDetails = Session["AdditionalDetails"] as List<CompositeXMLNode>;

            XMLInfoContainer model = new XMLInfoContainer();
            model.PropertyID = (int)id;
            model.SEOUrlToEdit = schemeDetails.SEOUrl;

            model.ListOfXMLParentChilds = new List<XMLParentChilds>();

            XMLParentChilds temp;

            for (int i = 0; i < 15; i++)
            {
                temp = new XMLParentChilds();

                if (schemeDetails.ListOfAdditionalDetails != null && schemeDetails.ListOfAdditionalDetails.Count >= (i + 1))
                    temp.ParentName = schemeDetails.ListOfAdditionalDetails[i].Value;

                temp.ListOfValues = new List<string>();

                for (int j = 0; j < 20; j++)
                {
                    string childValue = string.Empty;

                    if (schemeDetails.ListOfAdditionalDetails.Count >= (i + 1) &&
                        schemeDetails.ListOfAdditionalDetails[i].ListOfChilds != null &&
                         schemeDetails.ListOfAdditionalDetails[i].ListOfChilds.Count >= (j + 1))
                    {
                        childValue = schemeDetails.ListOfAdditionalDetails[i].ListOfChilds[j].Value;
                    }
                    temp.ListOfValues.Add(childValue);
                }

                model.ListOfXMLParentChilds.Add(temp);
            }


            return View(model);
        }



        [Authorize]
        public ActionResult DeActivateScheme(int? id)
        {
            RealEstateModel model = (from s in GetPropertySchemeList() where s.PropertyID == (int)id select s).FirstOrDefault();
            return View(model);
        }


        [Authorize]
        [HttpPost]
        public ActionResult DeActivateScheme(int id, FormCollection collection)
        {
            try
            {
                ActiveDeactiveScheme(id, "deactiveted");


            }
            catch (Exception ex)
            {
                TempData["Message"] = "Error While De-Activating Local Area \n" + ex.Message;
            }



            return RedirectToAction("Index");
        }





        [Authorize]
        public ActionResult DeactivatedScheme()
        {
            List<RealEstateModel> model = GetPropertySchemeList().Where(x => x.IsActive == false).ToList();
            return View(model);
        }




        [Authorize]
        public ActionResult ActivateScheme(int? id)
        {
            RealEstateModel model = GetPropertySchemeList().Where(x => x.PropertyID == (int)id).FirstOrDefault();
            return View(model);
        }


        [Authorize]
        [HttpPost]
        public ActionResult ActivateScheme(int? id, FormCollection model)
        {
            try
            {
                ActiveDeactiveScheme((int)id, "activeted");



            }
            catch (Exception ex)
            {
                TempData["Message"] = "Error While Activating Property Scheme \n" + ex.Message;
            }



            return RedirectToAction("Index");
        }


        private void ActiveDeactiveScheme(int id, string status)
        {
            List<RealEstateModel> propertySchemes = GetPropertySchemeList();
            RealEstateModel tobeDelete = propertySchemes.Where(x => x.PropertyID == Convert.ToInt32(id)).FirstOrDefault();

            if (status == "activeted")
                tobeDelete.IsActive = true;
            else if (status == "deactiveted")
                tobeDelete.IsActive = false;


            UpdateProeprtyScheme(tobeDelete, tobeDelete.XMLFileName);
            TempData["Message"] = "Property Scheme  [ " + tobeDelete.SchemeName + " ] " + status + " Successfully.";
        }

        [HttpGet]
        public ActionResult PropertyPreviewPage(int? id)
        {
            if (id != null)
            {
                var model = new PropertyPreviewSummary();
                model.PropertyPreview = (from s in GetPropertySchemeList() where s.PropertyID == (int)id select s).FirstOrDefault();
                model.SimilarPropertiesInLocalArea = GetSimilarProperties(model.PropertyPreview.PropertyID);
                model.SimilarPropertiesInCity = GetSimilarPropertiesInCity(model.PropertyPreview.PropertyID);
                model.SEOPage = GetPropertSEOPage(model);
                ViewBag.Description = model.SEOPage.Description;
                ViewBag.Keywords = model.SEOPage.Keywords;
                return View("PropertyPreviewSummary", model);
            }
            else { return View("Error"); }
        }

        public ActionResult BloggerView(int? id)
        {
            if (id != null)
            {
                var model = new PropertyPreviewSummary();
                model.PropertyPreview = (from s in GetPropertySchemeList() where s.PropertyID == (int)id select s).FirstOrDefault();
                return View("BloggerPreview", model);
            }
            return null;
        }
        public ActionResult BloggerViewPartial(int? id)
        {
            if (id != null)
            {
                var model = new PropertyPreviewSummary();
                model.PropertyPreview = (from s in GetPropertySchemeList() where s.PropertyID == (int)id select s).FirstOrDefault();
                return PartialView("BloggerView", model);
            }
            return null;
        }

        private bool ValidatePropertyDetails(RealEstateModel model)
        {
            bool isValid = true;


            return isValid;
        }

        public List<SelectListItem> GetLocalAreas()
        {
            List<LocalAreaData> model = Common.DeserializeLocalAreaDataFromXML(ConfigurationManager.AppSettings["XMLDBServer_Path"]);
            List<SelectListItem> localAreas = new List<SelectListItem>();

            foreach (var item in model)
            {
                localAreas.Add(new SelectListItem { Text = item.LocalAreaName, Value = item.Key });
            }
            return localAreas;
        }

    }
}
