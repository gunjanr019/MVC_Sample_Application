using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVC_Sample_Application.Models;
using MVC_Sample_Application.Models.Forms;
using MVC_Sample_Application.Repository;


namespace MVC_Sample_Application.Controllers
{
    public class FormController : Controller
    {

        public ActionResult MultiStepForm()
        {
            FormDetails formDetails = new FormDetails();
            var model = formDetails.GetFormDetails();
            return View(model);
        }

        [HttpPost]
        public JsonResult FormSubmit(FormRequestModel formRequestParams)
        {
            var errorMessages = new List<string>();
            if (ModelState.IsValid){
                return Json(new {result="success"});
            }
            else
            {
                foreach (var key in ModelState.Keys)
                {
                    errorMessages.Add(key);
                    //var value = ModelState[key].Errors;
                }
                return Json(new {result=false, validationKey = errorMessages, message="validation failed"}, JsonRequestBehavior.AllowGet);
            }
       
            //return Json("sucess");
        }
    }
}