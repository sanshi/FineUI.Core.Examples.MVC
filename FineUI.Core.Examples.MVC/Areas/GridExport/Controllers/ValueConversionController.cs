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
    [Route("GridExport/ValueConversion")]
    public sealed class ValueConversionController : FineUI.Core.Examples.MVC.Controllers.BaseController
    {
        [HttpGet]
        public IActionResult Index() => View(PageRows(ReadOrders("C001", "id"), 0).ToArray());

        [HttpPost("Download")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Download([FromForm] DemoRequest request)
        {
            if (request.Validate(ModelState, "current") is { } error)
            {
                return error;
            }

            var profile = new ExcelProfile<DemoOrder>(new[]
            {
                PhoneColumn(),
                ExcelColumn<DemoOrder>.Text("Status", "状态", row => row.Approved ? "已完成" : "待审批"),
                ExcelColumn<DemoOrder>.Boolean("Approved", "已审核", row => row.Approved),
                ExcelColumn<DemoOrder>.Text("ApprovalText", "审核标记", row => row.Approved ? "√" : "×")
            });
            if (!profile.TryResolve(request.ColumnIds, out var plan, out var message))
            {
                return DemoRequest.Error(message);
            }

            var rows = PageRows(ReadOrders(request.Customer, request.Sort), request.PageIndex);

            var options = new ExcelExportOptions
            {
                Engine = ExcelEngine.MiniExcel,
                FileName = "订单-MiniExcel.xlsx"
            };
            return await ExcelExporter.ExportAsync(rows, plan, options, HttpContext.RequestAborted);
        }

        private static IEnumerable<DemoOrder> ReadOrders(string customer, string sort) =>
            OrderRows(customer, sort);
    }
}
