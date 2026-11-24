using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace FineUI.Core.Examples.MVC.Areas.DropDownList.Controllers
{
    [Area("DropDownList")]
    public class AutoCompleteInlineWindowController : FineUI.Core.Examples.MVC.Controllers.BaseController
    {
        // GET: DropDownList/AutoCompleteInlineWindow
        public IActionResult Index()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Button1_Click(string ddlLanguage_text)
        {
            ShowNotify(String.Format("用户输入值：{0}", HtmlEncode(ddlLanguage_text)));

            return UIHelper.Result();
        }

    }
}