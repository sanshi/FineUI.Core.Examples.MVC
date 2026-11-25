using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Data;
using System.Web;

namespace FineUI.Core.Examples.MVC.Areas.DataList.Controllers
{
    [Area("DataList")]
    public class DataListImageTextController : FineUI.Core.Examples.MVC.Controllers.BaseController
    {
        public IActionResult Index()
        {
            var countries = new List<DataListItem>();
            foreach (DataRow row in DataSourceUtil.GetCountryTable().Rows)
            {
                var item = new DataListItem(row["Name"].ToString(), row["Id"].ToString());
                string imageUrl = Url.Content("~/res/icon/flag_" + row["Image"] + ".png");
                item.Display = string.Format(
                    "<span class='country-summary'><img src='{0}' alt=''><span><strong>{1}</strong><br>{2}</span></span>",
                    HttpUtility.HtmlEncode(imageUrl),
                    HttpUtility.HtmlEncode(item.Text),
                    HttpUtility.HtmlEncode(row["Desc"].ToString()));
                countries.Add(item);
            }

            ViewBag.Countries = countries.ToArray();
            return View();
        }
    }
}
