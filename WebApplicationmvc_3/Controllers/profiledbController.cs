using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplicationmvc_3.Models;

namespace WebApplicationmvc_3.Controllers
{
    public class profiledbController : Controller
    {
        mvc_regEntities ob = new mvc_regEntities();
        // GET: profiledb
        public ActionResult profileload(profileclass obj)
        {
            int id = Convert.ToInt32(Session["id"]);
            var getdata = ob.sp_profile(id).FirstOrDefault();

            return View(new profileclass 
            { 
                Name=getdata.Name,
                Age=getdata.Age,
                Email=getdata.Email,
                Photo=getdata.Photo});
        }

        public ActionResult profile_update(profileclass obje)
        {
            int uid = Convert.ToInt32(Session["id"]);
            ob.sp_update(uid, obje.Age, obje.Email);
            var getdata = ob.sp_update(uid).FirstOrDefault();
            return View("profileload", new profileclass
            {
                Name = getdata.Name,
                Age = getdata.Age,
                Email = getdata.Email,
                Photo = getdata.Photo
            });
        }



    }
}