using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplicationmvc_3.Models;

namespace WebApplicationmvc_3.Controllers
{
    public class updatepasswController : Controller
    {
        mvc_regEntities ob = new mvc_regEntities();

        // GET: updatepassw
        public ActionResult loadps(updateclass obj)
        {
            int uid = Convert.ToInt32(Session["uid"]);
            var getdata = ob.sp_psselect(uid).FirstOrDefault();
            return View(new updateclass
            {
                oldpassword=getdata
            });
        }

        public ActionResult updatepw( updateclass objj)
        {
            int uid = Convert.ToInt32(Session["uid"]);
            ob.sp_psupdate(uid, objj.newpassword);
            var getdata = ob.sp_psselect(uid).FirstOrDefault();
            return View("loadps", new updateclass
            {
                newpassword = getdata,
                msg="changed"
            });

        }
    }
}