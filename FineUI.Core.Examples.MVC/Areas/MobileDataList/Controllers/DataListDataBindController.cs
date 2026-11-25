using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace FineUI.Core.Examples.MVC.Areas.MobileDataList.Controllers
{
    [Area("MobileDataList")]
    public class DataListDataBindController : FineUI.Core.Examples.MVC.Controllers.BaseMobileController
    {
        // GET: MobileDataList/DataListDataBind
        public IActionResult Index()
        {
            LoadData();

            return View();
        }

        private void LoadData()
        {
            ViewBag.DataList1Items = GetSource1();
        }



        private DataListItem[] GetSource(DataTable source)
        {
            List<DataListItem> items = new List<DataListItem>();
            foreach (DataRow row in source.Rows)
            {
                DataListItem listItem = new DataListItem();
                listItem.Value = row["Id"].ToString();
                listItem.Text = row["Name"].ToString();
                string imageUrl = Url.Content("~/res/icon/flag_" + row["Image"] + ".png");
                listItem.Display = String.Format(DATALIST_ITEM_TEMPLATE,
                    HttpUtility.HtmlEncode(imageUrl),
                    HttpUtility.HtmlEncode(listItem.Text),
                    HttpUtility.HtmlEncode(row["Desc"].ToString()));

                items.Add(listItem);
            }

            return items.ToArray();
        }

        private DataListItem[] GetSource1()
        {
            return GetSource(DataSourceUtil.GetCountryTable());
        }

        private DataListItem[] GetSource2()
        {
            return GetSource(DataSourceUtil.GetCountryTable2());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult btnReDataBind_Click(string source)
        {
            var dataList1 = UIHelper.DataList("DataList1");

            if (source == "source1")
            {
                dataList1.LoadData(GetSource2());
                dataList1.Attribute("data-source-key", "source2");
            }
            else
            {
                dataList1.LoadData(GetSource1());
                dataList1.Attribute("data-source-key", "source1");
            }

            return UIHelper.Result();
        }

    }
}