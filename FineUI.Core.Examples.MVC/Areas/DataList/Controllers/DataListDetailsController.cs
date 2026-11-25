using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Data;

namespace FineUI.Core.Examples.MVC.Areas.DataList.Controllers
{
    [Area("DataList")]
    public class DataListDetailsController : FineUI.Core.Examples.MVC.Controllers.BaseController
    {
        public IActionResult Index()
        {
            var countries = new List<DataListItem>();
            foreach (DataRow row in DataSourceUtil.GetCountryTable().Rows)
            {
                var item = new DataListItem(row["Name"].ToString(), row["Id"].ToString());
                string imageUrl = Url.Content("~/res/icon/flag_" + row["Image"] + ".png");
                item.NavigateUrl = "#";
                item.ShowArrow = true;
                item.Attributes["imageUrl"] = imageUrl;
                item.Attributes["description"] = row["Desc"].ToString();
                countries.Add(item);
            }

            ViewBag.Countries = countries.ToArray();
            return View();
        }
    }
}
