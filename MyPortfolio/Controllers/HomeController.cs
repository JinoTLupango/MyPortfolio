//using JinoPortfolio.Models;
using Microsoft.AspNetCore.Mvc;
using MyPortfolio.Models;
using System.Collections.Generic;
//using System.Web.Mvc;

namespace JinoPortfolio.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            return View();
        }
        //public ActionResult Project()
        //{
        //    return View();
        //}

        public ActionResult Projects()
        {
            List<Project> projects = new List<Project>()
            {
                new Project()
                {
                    Title = "FaithConnect",
                    Description = "Enhancing faith community engagement using intelligent recommender system.",
                    Role = "Tester & Programmer",
                    Technologies = "C#, ASP.NET MVC, Selenium"
                }
            };

            return View(projects);
        }

        public ActionResult Contact()
        {
            return View();
        }
    }
}
