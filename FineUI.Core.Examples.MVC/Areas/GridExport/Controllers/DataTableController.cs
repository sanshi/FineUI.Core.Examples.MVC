using System.Data;
using System.Threading.Tasks;
using System;
using FineUI.Core.Exporting;
using Microsoft.AspNetCore.Mvc;
using static ExcelExportExamples.ExcelExampleData;

namespace FineUI.Core.Examples.MVC.Areas.GridExport.Controllers
{
    [Area("GridExport")]
    [Route("GridExport/DataTable")]
    public sealed class DataTableController : FineUI.Core.Examples.MVC.Controllers.BaseController
    {
        [HttpGet]
        public IActionResult Index() => View(CreateTable());

        [HttpPost("Download")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Download()
        {
            var exportColumns = ResolveFixedColumns(
                ExcelColumn<DataRow>.Text("Name", "姓名", row => row.Field<string>("Name")),
                ExcelColumn<DataRow>.Number("Amount", "订单金额", row => row.Field<decimal?>("Amount")),
                ExcelColumn<DataRow>.Date("CreatedAt", "下单日期", row => row.Field<DateTime?>("CreatedAt")));

            using var table = CreateTable();
            var rows = table.AsEnumerable();

            var options = new ExcelExportOptions
            {
                Engine = ExcelEngine.MiniExcel,
                FileName = "订单-MiniExcel.xlsx"
            };
            return await ExcelExporter.ExportAsync(rows, exportColumns, options, HttpContext.RequestAborted);
        }

        private static DataTable CreateTable()
        {
            var table = new DataTable();
            table.Columns.Add("Name", typeof(string));
            table.Columns.Add("Amount", typeof(decimal));
            table.Columns.Add("CreatedAt", typeof(DateTime));
            table.Columns.Add("InternalMemo", typeof(string));
            table.Rows.Add("陈晨", 1280.50m, new DateTime(2026, 11, 14), "机密备注 99001");

            return table;
        }
    }
}
