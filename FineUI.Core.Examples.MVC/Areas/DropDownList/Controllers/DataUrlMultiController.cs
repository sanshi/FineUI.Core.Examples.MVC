using System;
using Microsoft.AspNetCore.Mvc;
using FineUI.Core.Examples.MVC.Code;

namespace FineUI.Core.Examples.MVC.Areas.DropDownList.Controllers
{
    [Area("DropDownList")]
    public class DataUrlMultiController : FineUI.Core.Examples.MVC.Controllers.BaseController
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult btnRead_Click(string[] ddlCustomer)
        {
            UIHelper.Label("labResult").Text(DataUrlCustomers.ReadSelection(ddlCustomer));
            return UIHelper.Result();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult btnClear_Click()
        {
            UIHelper.DropDownList("ddlCustomer").ClearSelection();
            return UIHelper.Result();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult btnReadInitial_Click(string[] ddlInitialCustomers)
        {
            UIHelper.Label("labInitialResult").Text(DataUrlCustomers.ReadSelection(ddlInitialCustomers));
            return UIHelper.Result();
        }
    }
}
