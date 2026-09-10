using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KhumaloCraft_POE.Pages
{
    public class Contact_UsModel : PageModel
    {
        public void OnGet()
        {
        }

            public bool hasdata = false;
            public string firstname = "";
            public string lastname = "";
            public string message = "";
           
            public void OnPost()
            {
                hasdata = true;
                firstname = Request.Form["firstname"];
                lastname = Request.Form["lastname"];
                message = Request.Form["message"];

            }
        }
    }

