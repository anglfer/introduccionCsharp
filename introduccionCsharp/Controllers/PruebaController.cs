using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace introduccionCsharp.Controllers
{
    public class PruebaController : Controller
    {
        // GET: Prueba
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Suma() //Todos los action por defecto tienen algo que regresar
                                   //este seria mi get
        {
            return View();
        }

        [HttpPost]
        public ActionResult Suma(string x, string y, string r1)//este seria mi post
        {
            int res = Convert.ToInt16(x) + Convert.ToInt16(y); //conversion de string a int
            ViewBag.Res = Convert.ToString(res);
            return View();
        }

    }
}