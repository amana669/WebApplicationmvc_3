using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace WebApplicationmvc_3.Models
{
    public class updateclass
    {
        public string oldpassword { set; get; }
        public string newpassword { set; get; }
        
        [Compare("newpassword",ErrorMessage ="Password Mismatch")]
        public string confpassword { set; get; }
        public string msg { set; get; }

    }
}