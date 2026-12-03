using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplicationmvc_3.Models;
namespace WebApplicationmvc_3.Controllers
{
    public class insertController : Controller
    {
        mvc_regEntities ob = new mvc_regEntities();
        // GET: insert
        public ActionResult Index()
        {
            List<stclass> stlist = new List<stclass>()
            {
                new stclass{sid=1,sname="Kerala"},
                new stclass{sid=2,sname="Karnadaka"},
                new stclass{sid=3,sname="Goa"}
            };

            ViewBag.stat = new SelectList(stlist, "sid", "sname");


            Class ob1 = new Class();
            ob1.myfouQual = getQualificationData();
            return View(ob1);
        }
        public List<checkclass> getQualificationData()
        {
            List<checkclass> sts = new List<checkclass>()
            {
                new checkclass {value="SSLC",text="SSLC",ischecked=true},
                new checkclass {value="PLUS TWO",text="PLUSTWO",ischecked=false},
                new checkclass {value="BCA",text="BCA",ischecked=false},
                new checkclass {value="BTECH",text="BTECH",ischecked=false},
                new checkclass {value="MTECH",text="METCH",ischecked=false},
            };
            return sts;
        }

        public ActionResult click(Class clsob,HttpPostedFileBase file,FormCollection form)
        {
            if(ModelState.IsValid)
            {
                if(file.ContentLength>0)
                {
                    string fname = Path.GetFileName(file.FileName);
                    var s = Server.MapPath("~/p");
                    string pa = Path.Combine(s, fname);
                    file.SaveAs(pa);
                    var fullpath = Path.Combine("~/p", fname);
                    clsob.Photo = fullpath;
                }

                List<stclass> stlist = new List<stclass>()
            {
                new stclass{sid=1,sname="Kerala"},
                new stclass{sid=2,sname="Karnadaka"},
                new stclass{sid=3,sname="Goa"}
            };

                ViewBag.stat = new SelectList(stlist, "sid", "sname");

                int selectedid = Convert.ToInt32(form["ddst"]);
                stclass selecteditem = stlist.FirstOrDefault(c => c.sid == selectedid);
                clsob.sid = selecteditem.sid;
                clsob.sname = selecteditem.sname;

                clsob.myfouQual = getQualificationData();

                var qualid = string.Join(",", clsob.selectedQual);
                clsob.Qual = qualid;

                ob.sp_insert(clsob.Name, clsob.Age, clsob.Address, clsob.Email, clsob.Photo, clsob.Gender, clsob.sname, clsob.Qual, clsob.username, clsob.password);
                clsob.msg = "inserted";
                return View("Index", clsob);

            }
            else
            {
                List<stclass> stlist = new List<stclass>()
               {
                new stclass{sid=1,sname="Kerala"},
                new stclass{sid=2,sname="Karnadaka"},
                new stclass{sid=3,sname="Goa"}
            };

                ViewBag.stat = new SelectList(stlist, "sid", "sname");
                clsob.myfouQual = getQualificationData();
                return View("Index", clsob);
            }


        }


    }
}