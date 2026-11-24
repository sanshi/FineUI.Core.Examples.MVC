using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace FineUI.Core.Examples.MVC.Areas.DropDownList.Controllers
{
    [Area("DropDownList")]
    public class AutoCompleteCustomDisplayController : FineUI.Core.Examples.MVC.Controllers.BaseController
    {
        // GET: DropDownList/AutoCompleteCustomDisplay
        public IActionResult Index()
        {
            return View();
        }


    }
}