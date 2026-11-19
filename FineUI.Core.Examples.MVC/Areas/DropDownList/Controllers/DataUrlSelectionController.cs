using System;
using Microsoft.AspNetCore.Mvc;
using FineUI.Core.Examples.MVC.Code;

namespace FineUI.Core.Examples.MVC.Areas.DropDownList.Controllers
{
    [Area("DropDownList")]
    public class DataUrlSelectionController : FineUI.Core.Examples.MVC.Controllers.BaseController
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult btnSelectPreset_Click()
        {
            UIHelper.DropDownList("ddlCustomer").SelectedValue("C00308");
            return UIHelper.Result();
        }
    }
}
