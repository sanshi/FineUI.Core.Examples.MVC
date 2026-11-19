using System;
using Microsoft.AspNetCore.Mvc;
using FineUI.Core.Examples.MVC.Code;

namespace FineUI.Core.Examples.MVC.Areas.DropDownList.Controllers
{
    [Area("DropDownList")]
    public class DataUrlSourceController : FineUI.Core.Examples.MVC.Controllers.BaseController
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult btnChangeSource_Click()
        {
            UIHelper.DropDownList("ddlCustomer").DataUrl(Url.Content("~/DropDownList/DataUrlData?source=second"));
            return UIHelper.Result();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult btnRestoreSource_Click()
        {
            UIHelper.DropDownList("ddlCustomer").DataUrl(Url.Content("~/DropDownList/DataUrlData?source=first"));
            return UIHelper.Result();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult btnReadRegion_Click(string ddlRegion, string[] ddlRegionCustomer)
        {
            string region = ddlRegion == "shenzhen" ? "shenzhen" : "shanghai";
            UIHelper.Label("labRegionResult").Text(DataUrlCustomers.ReadSelection(ddlRegionCustomer, null, region));
            return UIHelper.Result();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ddlRegion_SelectedIndexChanged(string ddlRegion)
        {
            string region = ddlRegion == "shenzhen" ? "shenzhen" : "shanghai";
            UIHelper.DropDownList("ddlRegionCustomer").ClearSelection();
            UIHelper.DropDownList("ddlRegionCustomer").DataUrl(Url.Content("~/DropDownList/DataUrlData?region=") + region);
            return UIHelper.Result();
        }
    }
}
