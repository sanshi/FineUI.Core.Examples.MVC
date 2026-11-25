using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace FineUI.Core.Examples.MVC.Areas.MobileDataList.Controllers
{
    [Area("MobileDataList")]
    public class DataListLinkToPanelController : FineUI.Core.Examples.MVC.Controllers.BaseMobileController
    {
        // GET: MobileDataList/DataListLinkToPanel
        public IActionResult Index()
        {
            LoadData();

            return View();
        }


        private void LoadData()
        {
            DataTable source = DataSourceUtil.GetCountryTable();

            List<DataListItem> items = new List<DataListItem>();
            foreach (DataRow row in source.Rows)
            {
                DataListItem listItem = new DataListItem();
                listItem.Value = row["Id"].ToString();
                listItem.Text = row["Name"].ToString();
                string imageUrl = Url.Content("~/res/icon/flag_" + row["Image"] + ".png");
                string description = row["Desc"].ToString();
                listItem.Display = String.Format(DATALIST_ITEM_TEMPLATE,
                    HttpUtility.HtmlEncode(imageUrl),
                    HttpUtility.HtmlEncode(listItem.Text),
                    HttpUtility.HtmlEncode(description));

                listItem.Attributes["imageUrl"] = imageUrl;
                listItem.Attributes["description"] = description;

                listItem.NavigateUrl = "#";
                listItem.ShowArrow = true;


                items.Add(listItem);
            }

            ViewBag.DataList1Items = items.ToArray();
        }

    }
}