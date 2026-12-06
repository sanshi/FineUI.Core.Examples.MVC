using System.Linq;
using System.Threading.Tasks;
using ExcelExportExamples;
using FineUI.Core.Exporting;
using Microsoft.AspNetCore.Mvc;
using static ExcelExportExamples.ExcelExampleData;

namespace FineUI.Core.Examples.MVC.Areas.GridExport.Controllers
{
    [Area("GridExport")]
    [Route("GridExport/SelectColumns")]
    public sealed class SelectColumnsController : FineUI.Core.Examples.MVC.Controllers.BaseController
    {
        [HttpGet]
        public IActionResult Index() => View(OrderRows(count: PageSize).ToArray());

        [HttpPost("Download")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Download([FromForm] string[] columnIds)
        {
            // 按服务器登记的列校验请求。例如提交未登记的 InternalCost 时，即使它来自浏览器表单也会被拒绝。
            var allowedColumns = new[]
            {
                OrderNoColumn(),
                CustomerColumn(),
                AmountColumn(),
                DateColumn()
            };

            if (!ExcelExportColumns<DemoOrder>.TrySelect(allowedColumns, columnIds, out var exportColumns, out var message))
            {
                return BadDownloadRequest(message);
            }

            var rows = OrderRows(count: PageSize);

            var options = new ExcelExportOptions
            {
                Engine = ExcelEngine.MiniExcel,
                FileName = "订单-MiniExcel.xlsx"
            };
            return await ExcelExporter.ExportAsync(rows, exportColumns, options, HttpContext.RequestAborted);
        }
    }
}
