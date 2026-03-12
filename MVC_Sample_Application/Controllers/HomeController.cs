using MVC_Sample_Application.Models;
using MVC_Sample_Application.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MVC_Sample_Application.Controllers
{
    public class HomeController : Controller
    {
        //[ViewData]  ----> in ASP.NET Core
        //public string Title { get; set; }

        public ActionResult Index()
        {
            TempData["Title"] = "ABOUT PAGE TITLE";
            return View();
        }

        public ActionResult About()
        {
            if (TempData.ContainsKey("Title")) { 
            ViewBag.title = TempData["Title"];
            }
            //VIEWDATA
            var Users = new List<UserViewModel> { 
                new UserViewModel{
                    UserId = 1,
                    UserName = "anc",
                    Company = "a"
                },
                new UserViewModel{
                    UserId = 2,
                    UserName = "asd",
                    Company = "b"
                }
            };

            ViewData["Users"] = Users;
            
            var information = new List<string> { 
                "A", "B", "C"
            };
            ViewData["information"] = information;

            ViewData["myIntegerValue"] = 20;
            ViewData["myIntegerValue2"] = 10;

            //ViewBag.Message = "Your application description page using ViewBag.";
            ViewData["Message"] = "Your application description page using ViewData";

            //VIEWBAG\
            var students = new List<string>();
            students.Add("Gunjan");
            students.Add("Anushka");

            ViewBag.Students = students;

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.title = TempData["title"];
            ViewBag.Message = "Your contact page.";
            return View();
        }

        public ActionResult Blog()
        {
            List<BlogViewModel> model = GetBlogs();
            return View(model);
        }

        public List<BlogViewModel> GetBlogs()
        {

            List<BlogViewModel> blogList = new List<BlogViewModel>();
            BlogViewModel blog = new BlogViewModel {
                Image = "/Images/nature.jpg",
                Description = "Lorem ipsum dolor sit amet consectetur adipisicing elit. Aspernatu voluptatem error commodi libero enim, quibusdam, possimus esse facere dolorem eaque architecto quod accusamus maiores iste rem cumque? us maiores iste rem cumque? Facilis, accusamus vitae? ",
                ReadMore = "read more"
            };
            blogList.Add(blog);

            blog = new BlogViewModel
            {
                Image = "/Images/rock.jpg",
                Description = "Lorem ipsum dolor sit amet consectetur adipisicing elit. Aspernatu voluptatem error commodi libero enim, quibusdam, possimus esse facere dolorem eaque architecto quod accusamus maiores iste rem cumque? us maiores iste rem cumque? Facilis, accusamus vitae? ",
                ReadMore = "read more"
            };
            blogList.Add(blog);
            return blogList;
        }

        public JsonResult GetUserData()
        {
            UserDetails userDetails = new UserDetails();
            var result = userDetails.GetUsers();
            return Json(result, JsonRequestBehavior.AllowGet);  
        }
    }
}