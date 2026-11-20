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
    [Route("GridExport/Privacy")]
    public sealed class PrivacyController : FineUI.Core.Examples.MVC.Controllers.BaseController
    {
        [HttpGet]
        public IActionResult Index() => View(PageRows(ReadOrders("C001", "id"), 0).ToArray());

        [HttpPost("Download")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Download([FromForm] DemoRequest request)
        {
            if (request.Validate(ModelState, "current", "all") is { } error)
            {
                return error;
            }

            var profile = new ExcelProfile<DemoOrder>(new[]
            {
                OrderNoColumn(),
                PhoneColumn(),
                AmountColumn()
            });
            if (!profile.TryResolve(request.ColumnIds, out var plan, out var message))
            {
                return DemoRequest.Error(message);
            }

            var rows = ReadOrders(request.Customer, request.Sort);
            if (request.Scope == "current")
            {
                rows = PageRows(rows, request.PageIndex);
            }

            var options = new ExcelExportOptions
            {
                Engine = ExcelEngine.MiniExcel,
                FileName = "订单-MiniExcel.xlsx"
            };
            return await ExcelExporter.ExportAsync(rows, plan, options, HttpContext.RequestAborted);
        }

        // 首屏和两种导出范围读取同一份脱敏订单。
        private static IEnumerable<DemoOrder> ReadOrders(string customer, string sort) =>
            OrderRows(customer, sort, FullOrderCount(customer));
    }
}
