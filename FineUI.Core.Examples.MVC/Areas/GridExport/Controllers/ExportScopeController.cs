using System.Linq;
using System.Threading.Tasks;
using ExcelExportExamples;
using FineUI.Core.Exporting;
using Microsoft.AspNetCore.Mvc;
using static ExcelExportExamples.ExcelExampleData;

namespace FineUI.Core.Examples.MVC.Areas.GridExport.Controllers
{
    [Area("GridExport")]
    [Route("GridExport/ExportScope")]
    public sealed class ExportScopeController : FineUI.Core.Examples.MVC.Controllers.BaseController
    {
        [HttpGet]
        public IActionResult Index() => View(PageRows(OrderRows(count: 45), ReadPageIndex(Request)).ToArray());

        [HttpPost("Download")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Download([FromForm] string scope, [FromForm] int? pageIndex)
        {
            if (!ModelState.IsValid || scope is not ("current" or "all"))
            {
                return BadDownloadRequest("请选择导出当前页或全部结果。");
            }
            if (scope == "current" && (pageIndex is null or < 0 or > 2))
            {
                return BadDownloadRequest("导出当前页时，请指定有效的页码。");
            }

            var exportColumns = ExcelExportColumns<DemoOrder>.Create(
                OrderNoColumn(),
                CustomerColumn(),
                AmountColumn(),
                DateColumn());

            // 两个按钮共用查询和列规则，只有“导出当前页”会截取本页记录。
            var rows = OrderRows(count: 45);
            if (scope == "current")
            {
                rows = PageRows(rows, pageIndex.Value);
            }

            var options = new ExcelExportOptions
            {
                Engine = ExcelEngine.MiniExcel,
                FileName = "订单-MiniExcel.xlsx"
            };
            return await ExcelExporter.ExportAsync(rows, exportColumns, options, HttpContext.RequestAborted);
        }
    }
}
