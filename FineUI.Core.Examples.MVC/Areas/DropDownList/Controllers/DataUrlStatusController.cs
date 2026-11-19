using System;
using Microsoft.AspNetCore.Mvc;
using FineUI.Core.Examples.MVC.Code;

namespace FineUI.Core.Examples.MVC.Areas.DropDownList.Controllers
{
    [Area("DropDownList")]
    public class DataUrlStatusController : FineUI.Core.Examples.MVC.Controllers.BaseController
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult btnSlow_Click()
        {
            UIHelper.DropDownList("ddlCustomer").ClearSelection();
            UIHelper.DropDownList("ddlCustomer").DataUrl(Url.Content("~/DropDownList/DataUrlData?scenario=slow"));
            return UIHelper.Result();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult btnEmpty_Click()
        {
            UIHelper.DropDownList("ddlCustomer").ClearSelection();
            UIHelper.DropDownList("ddlCustomer").DataUrl(Url.Content("~/DropDownList/DataUrlData?scenario=empty"));
            return UIHelper.Result();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult btnFailure_Click()
        {
            UIHelper.DropDownList("ddlCustomer").ClearSelection();
            UIHelper.DropDownList("ddlCustomer").DataUrl(Url.Content("~/DropDownList/DataUrlData?scenario=retry&caseId=") + Guid.NewGuid().ToString("N"));
            return UIHelper.Result();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult btnInvalidSelection_Click()
        {
            UIHelper.DropDownList("ddlCustomer").ClearSelection();
            UIHelper.DropDownList("ddlCustomer").DataUrl(Url.Content("~/DropDownList/DataUrlData"));
            UIHelper.DropDownList("ddlCustomer").SelectedValue("C99999");
            return UIHelper.Result();
        }
    }
}
