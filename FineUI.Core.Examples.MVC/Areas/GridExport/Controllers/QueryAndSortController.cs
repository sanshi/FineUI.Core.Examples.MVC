using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ExcelExportExamples;
using FineUI.Core.Exporting;
using Microsoft.AspNetCore.Mvc;
using static ExcelExportExamples.ExcelExampleData;

namespace FineUI.Core.Examples.MVC.Areas.GridExport.Controllers
{
    [Area("GridExport")]
    [Route("GridExport/QueryAndSort")]
    public sealed class QueryAndSortController : FineUI.Core.Examples.MVC.Controllers.BaseController
    {
        [HttpGet]
        public IActionResult Index() => View(PageRows(ReadOrders(Request.Query["customer"] == "C002" ? "C002" : "C001", "amount", ""), 0).ToArray());

        [HttpPost("Download")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Download([FromForm] DemoRequest request)
        {
            if (request.Validate(ModelState, "all") is { } error)
            {
                return error;
            }

            var profile = new ExcelProfile<DemoOrder>(new[]
            {
                OrderNoColumn(),
                CustomerColumn(),
                AmountColumn(),
                ExcelColumn<DemoOrder>.Text("Status", "状态", row => row.Status)
            });
            if (!profile.TryResolve(request.ColumnIds, out var plan, out var message))
            {
                return DemoRequest.Error(message);
            }

            var rows = ReadOrders(request.Customer, request.Sort, request.Variant);

            var options = new ExcelExportOptions
            {
                Engine = ExcelEngine.MiniExcel,
                FileName = "订单-MiniExcel.xlsx"
            };
            return await ExcelExporter.ExportAsync(rows, plan, options, HttpContext.RequestAborted);
        }

        private static IEnumerable<DemoOrder> ReadOrders(string customer, string sort, string variant) =>
            OrderRows(customer, sort, FullOrderCount(customer), tiedAmounts: 3)
                .Where(row => row.Status == "待审批");
    }
}
