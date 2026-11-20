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
    [Route("GridExport/RowDoubleClick")]
    public sealed class RowDoubleClickController : FineUI.Core.Examples.MVC.Controllers.BaseController
    {
        [HttpGet]
        public IActionResult Index() => View(PageRows(ReadOrders("C001", "id"), 0).ToArray());

        [HttpPost("Download")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Download([FromForm] DemoRequest request)
        {
            if (request.Validate(ModelState, "row") is { } error)
            {
                return error;
            }

            var profile = new ExcelProfile<DemoOrder>(new[]
            {
                OrderNoColumn(),
                CustomerColumn(),
                AmountColumn(),
                DateColumn()
            });
            if (!profile.TryResolve(request.ColumnIds, out var plan, out var message))
            {
                return DemoRequest.Error(message);
            }

            // 用提交的行 ID 在当前客户的记录中查找，其他客户的行不会被导出。
            DemoOrder row = ReadOrders(request.Customer, request.Sort).SingleOrDefault(row => row.Id == request.RowId);
            if (row == null)
            {
                return NotFound();
            }
            var rows = new[] { row };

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
