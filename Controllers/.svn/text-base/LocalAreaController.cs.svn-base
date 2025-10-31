using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using VilaniMart.Models;
using System.IO;
using System.Configuration;

namespace VilaniMart.Areas.LocalArea.Controllers
{
    [Authorize]
    public class LocalAreaController : BaseController
    {
        //
        // GET: /Admin/

        [Authorize]
        public ActionResult Index()
        {
            return View();
        }


        [Authorize]
        public ActionResult LocalAreas()
        {
            List<LocalAreaData> model = Common.DeserializeLocalAreaDataFromXML(ConfigurationManager.AppSettings["XMLDBServer_Path"]);
            return View(model);
        }

        [Authorize]
        public ActionResult DeactivtedLocalAreas()
        {
            List<LocalAreaData> model = Common.DeserializeLocalAreaDataFromXML(ConfigurationManager.AppSettings["XMLDBServer_Path"]).Where(x => x.IsActive == false).ToList();
            return View(model);
        }



        [Authorize]
        public ActionResult CreateLocalArea()
        {
            LocalAreaData model = new LocalAreaData();
            model.Key = Convert.ToString(GetLocalAreaData().Count() + 1);
            return View(model);
        }



        [Authorize]
        [HttpPost]
        public ActionResult CreateLocalArea(LocalAreaData model)
        {
            try
            {
                model.FileName += ".xml";


                List<LocalAreaData> localAreas = GetLocalAreaData();
                if (ValidateLocalAreaModel(model, localAreas))
                {
                    AddLocalArea(model, localAreas);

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



            return RedirectToAction("LocalAreas");
        }

        private void AddLocalArea(LocalAreaData model, List<LocalAreaData> localAreas)
        {
            model.IsActive = true;
            localAreas.Add(model);
            var path = ConfigurationManager.AppSettings["XMLDBServer_Path"];
            Common.SerializeToLocalAreaData(localAreas, path);
            CreateDBFolder(ConfigurationManager.AppSettings["XMLDBServer_Path"] + Constants.LOCALAREA_PROPERTIES);
            TempData["Message"] = "Local Area [ " + model.LocalAreaName + " ] Added Successfully.";
        }


        [Authorize]
        public ActionResult EditLocalArea(int? id)
        {
            LocalAreaData model = (from s in GetLocalAreaData() where s.Key == Convert.ToString(id) select s).FirstOrDefault();
            return View(model);
        }

        [Authorize]
        [HttpPost]
        public ActionResult EditLocalArea(LocalAreaData model)
        {
            try
            {
                List<LocalAreaData> localAreas = GetLocalAreaData();
                localAreas.Remove(localAreas.Where(x => x.Key == model.Key).FirstOrDefault());


                if (ValidateLocalAreaModel(model, localAreas))
                {
                    AddLocalArea(model, localAreas);


                }
                else
                {
                    return View(model);
                }

            }
            catch (Exception ex)
            {
                TempData["Message"] = "Error While Editing Local Area \n" + ex.Message;
            }



            return RedirectToAction("LocalAreas");
        }


        [Authorize]
        public ActionResult DeActivateLocalArea(int? id)
        {
            LocalAreaData model = (from s in GetLocalAreaData() where s.Key == Convert.ToString(id) select s).FirstOrDefault();
            return View(model);
        }

        [Authorize]
        public ActionResult ActivateLocalArea(int? id)
        {
            LocalAreaData model = (from s in GetLocalAreaData() where s.Key == Convert.ToString(id) select s).FirstOrDefault();
            return View(model);
        }


        [Authorize]
        [HttpPost]
        public ActionResult ActivateLocalArea(int id, FormCollection collection)
        {
            try
            {
                ActiveDeactiveLocalArea(id, "activeted");



            }
            catch (Exception ex)
            {
                TempData["Message"] = "Error While Activating Local Area \n" + ex.Message;
            }



            return RedirectToAction("LocalAreas");
        }

        private void ActiveDeactiveLocalArea(int id, string status)
        {
            List<LocalAreaData> localAreas = GetLocalAreaData();

            LocalAreaData tobeDelete = localAreas.Where(x => x.Key == Convert.ToString(id)).FirstOrDefault();

            if (status == "activeted")
                tobeDelete.IsActive = true;
            else if (status == "deactiveted")
                tobeDelete.IsActive = false;

            Common.SerializeToLocalAreaData(localAreas, ConfigurationManager.AppSettings["XMLDBServer_Path"]);
            TempData["Message"] = "Local Area [ " + tobeDelete.LocalAreaName + " ] " + status + " Successfully.";
        }

        [Authorize]
        [HttpPost]
        public ActionResult DeActivateLocalArea(int id, FormCollection collection)
        {
            try
            {
                ActiveDeactiveLocalArea(id, "deactiveted");


            }
            catch (Exception ex)
            {
                TempData["Message"] = "Error While De-Activating Local Area \n" + ex.Message;
            }



            return RedirectToAction("LocalAreas");
        }


        private void CreateDBFolder(string physicalPath)
        {
            if (!Directory.Exists(physicalPath))
                Directory.CreateDirectory(physicalPath);
        }

        private bool ValidateLocalAreaModel(LocalAreaData model, List<LocalAreaData> localAreas)
        {
            bool isvalid = true;



            if (localAreas.Where(x => x.Key == model.Key).Count() > 0)
            {
                ModelState.AddModelError("Key", "Local Area Key already exists !");
                isvalid = false;
            }


            if (localAreas.Where(x => x.LocalAreaName == model.LocalAreaName).Count() > 0)
            {
                ModelState.AddModelError("LocalAreaName", "Local Area Name already exists !");
                isvalid = false;
            }


            if (localAreas.Where(x => x.FileName == model.FileName).Count() > 0)
            {
                ModelState.AddModelError("FileName", "File Name already exists !");
                isvalid = false;
            }

            if (model.FileName.IndexOfAny(System.IO.Path.GetInvalidFileNameChars()) != -1)
            {
                ModelState.AddModelError("FileName", "File name is invalid!");
                isvalid = false;
            }



            return isvalid;
        }

    }
}
