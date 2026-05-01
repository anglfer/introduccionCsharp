using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace introduccionCsharp.Controllers

{
    public class HomeController : Controller
    {
        public ActionResult Index() //cada una corresponde a un archivo de views
        {
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Roberto Cardiel RCR";
            //viewBag (nombre de tipo de objeto)
            //message (nombre de como voy a usar la variable -su nombre
            ViewBag.Grupo = "IDGS904";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
    }
}