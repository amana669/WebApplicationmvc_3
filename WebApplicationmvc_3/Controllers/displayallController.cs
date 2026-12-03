using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WebApplicationmvc_3.Controllers
{
    public class displayallController : Controller
    {
        mvc_regEntities ob = new mvc_regEntities();
        // GET: displayall
        public ActionResult display_pageload()
        {
            var getdata = ob.sp_selectall().ToList();
            ViewBag.fulldetails = getdata;
            return View();
        }
    }
}