using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using VilaniMartVillage.Models;
using VilaniMart;
using VilaniMart.Areas;
using System.Configuration;

namespace VilaniMartVillage.Controllers
{
    public class ContactUsController : BaseController
    {
        //
        // GET: /ContactUs/

        public ActionResult Index()
        {
            TempData["Message"] = "Create";
            return View();
        }



        [HttpPost]
        public JsonResult Index(ContactUs model)
        {
            try
            {
                if (ValidateContactUsModel(model))
                {
                    AddContactUS(model);
                    TempData["Message"] = "Thank you " + model.Name + ", for contacting us, We will get back to you soon !";
                }
            }
            catch (Exception ex)
            {
                TempData["Message"] = "Error While sending your message\n" + ex.Message;
            }

            return Json(new { Message = TempData["Message"] });
        }





        private bool ValidateContactUsModel(ContactUs model)
        {
            bool isValid = true;


            return isValid;
        }

        private void AddContactUS(ContactUs model)
        {
            List<ContactUs> contacts = GetAllContactedList(Constants.CONTACT_US_FILENAME);
            contacts.Add(model);
            Common.SerializeToContactUs(contacts, ConfigurationManager.AppSettings["XMLDBServer_Path"], Constants.CONTACT_US_FILENAME);
        }





        [Authorize]
        public ActionResult AllContactedPeople()
        {
            List<ContactUs> model = GetAllContactedList(Constants.CONTACT_US_FILENAME);
            return View(model);
        }


    }
}
