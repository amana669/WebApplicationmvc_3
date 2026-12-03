using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace WebApplicationmvc_3.Models
{

    public class stclass
    {
        public int sid { set; get; }
        public string sname { set; get; }
    }

    public class checkclass
    {
        public string value { set; get; }
        public string text { set; get; }
        public bool ischecked { set; get; }
    }

    public class Class
    {
        public int sid { set; get; }
        public string sname { set; get; }

        public List<checkclass> myfouQual { set; get; }
        public string[] selectedQual { set; get; }

        [Required(ErrorMessage ="Enter the name")]
        public string Name { set; get; }

        [Range(20,50,ErrorMessage ="Enter the age")]
        public int Age { set; get; }

        [Required(ErrorMessage ="Enter the Address")]
        public string Address { set; get; }
        
        [EmailAddress(ErrorMessage ="Enter valid email id")]
        public string Email { set; get; }

        public string Photo { set; get; }

        public string Gender { set; get; }

        public string Qual { set; get; }
        public string username { set; get; }
        public string password { set; get; }

        [Compare("password",ErrorMessage ="password mismatch")]
        public string cpassword { set; get; }

        public string msg { set; get; }
    }
}