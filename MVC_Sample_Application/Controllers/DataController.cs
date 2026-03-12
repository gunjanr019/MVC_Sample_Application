using MVC_Sample_Application.Models;
using MVC_Sample_Application.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;

namespace MVC_Sample_Application.Controllers
{
    public class DataController : Controller
    {
        // GET: Data
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Index(UserLoginViewModel user)
        {
            var name = user.Username;
            var pass = user.Password;

            if (pass == "123")
            {
                HttpCookie cookie = new HttpCookie("TestMyCookie");
                cookie.Value = name;
                cookie.Expires= DateTime.Now.AddMinutes(1);
                this.ControllerContext.HttpContext.Response.Cookies.Add(cookie);
                //Response.Cookies.Add(cookie);
            }
            return View(user);
        }

        public ActionResult Contact()
        {
            return View();
        }

        public ActionResult JsonData()
        {
            return View();
        }
        [HttpPost]
        public JsonResult UpdateUsersDetails(string usersJson)
        {
            //TODO: Serializer , Deserializer
            var js = new JavaScriptSerializer();
            UserViewModel[] user = js.Deserialize<UserViewModel[]>(usersJson);
            return Json("Updated");
        }
    }
}