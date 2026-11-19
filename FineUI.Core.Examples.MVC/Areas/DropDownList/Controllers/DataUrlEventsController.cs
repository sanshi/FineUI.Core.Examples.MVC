using System;
using Microsoft.AspNetCore.Mvc;
using FineUI.Core.Examples.MVC.Code;

namespace FineUI.Core.Examples.MVC.Areas.DropDownList.Controllers
{
    [Area("DropDownList")]
    public class DataUrlEventsController : FineUI.Core.Examples.MVC.Controllers.BaseController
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
        public IActionResult ddlCustomer_SelectedIndexChanged(string[] ddlCustomer)
        {
            UIHelper.Label("labEventResult").Text("用户选择变化：" + DataUrlCustomers.ReadSelection(ddlCustomer));
            return UIHelper.Result();
        }
    }
}
