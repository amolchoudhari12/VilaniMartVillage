using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using VilaniMart.Areas;
using VilaniMart.Areas.Home.Models;
using VilaniMart;
using System.Configuration;

namespace VilaniMartVillage.Controllers
{
    public class RequirementController : BaseController
    {
        //
        // GET: /Requirement/

        public ActionResult Index()
        {
            return View();
        }

        public ActionResult AddRequirement(string id)
        {
            RequirementModel model = new RequirementModel();
            

            ViewBag.Added = "0";
            return PartialView(model);
        }

        [HttpPost]
        public JsonResult AddRequirement(RequirementModel model)
        {
            try
            {

                if (ModelState.IsValid)
                {
                    AddPropertyRequirement(model);
                    TempData["Message"] = "Thank you for posting your requirement, We will get back to you soon !";
                }
            }
            catch (Exception ex)
            {
                TempData["Message"] = "Error While Adding Requirement \n" + ex.Message;
            }

            return Json(new { Message = TempData["Message"] });
        }

        private void AddPropertyRequirement(RequirementModel model)
        {
            List<RequirementModel> requirements = GetAllRequirements(Constants.REQUIREMENTS_FILENAME);
            requirements.Add(model);
            Common.SerializeToRequirement(requirements, ConfigurationManager.AppSettings["XMLDBServer_Path"], Constants.REQUIREMENTS_FILENAME);
        }



        private Dictionary<string, string> ValidateRequirementModel(RequirementModel model)
        {
            Dictionary<string, string> errors = new Dictionary<string, string>();



            if (model.RequirementText == null || model.RequirementText == "")
            {
                errors.Add("RequirementText", "Requirement Text is required field");
            }

            if (model.LocalAreaName == null || model.LocalAreaName == "")
            {
                errors.Add("LocalAreaName", "Local Area Name is required field");
            }

            if (model.Email == null || model.Email == "")
            {
                errors.Add("Email", "Emaile is required field");
            }

            if (model.PropertyType == null || model.PropertyType == "")
            {
                errors.Add("PropertyType", "PropertyType is required field");
            }

            return errors;
        }


        [Authorize]
        public ActionResult AllRequirements()
        {
            List<RequirementModel> model = GetAllRequirements(Constants.REQUIREMENTS_FILENAME);
            return View(model);
        }


    }
}
