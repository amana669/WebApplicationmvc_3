using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplicationmvc_3.Models;
namespace WebApplicationmvc_3.Controllers
{
    public class dbloginController : Controller
    {
        mvc_regEntities ob = new mvc_regEntities();
        // GET: dblogin
        public ActionResult loginIndex()
        {
            return View();
        }

        public ActionResult Home()
        {
            return View();
        }

        public ActionResult loginclick(userloginclass clsob)
        {
            if(ModelState.IsValid)
            {
                ObjectParameter op = new ObjectParameter("status", typeof(int));
                ob.sp_login(clsob.username, clsob.password, op);
                int val = Convert.ToInt32(op.Value);
                if(val==1)
                {
                    var getid = ob.sp_id(clsob.username, clsob.password).FirstOrDefault();
                    Session["id"] = getid;
                    return RedirectToAction("Home");
                }
                else
                {
                    ModelState.Clear();
                    clsob.msg = "Invalid login";
                    return View("loginIndex", clsob);
                }
            }
            return View("loginIndex", clsob);
        }
    }
}