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
        public IActionResult Index() => View(OrderRows().ToArray());

        [HttpPost("Download")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Download()
        {
            var exportColumns = ResolveFixedColumns(
                PhoneColumn(),
                ExcelColumn<DemoOrder>.Text("Status", "状态", row => row.Approved ? "已完成" : "待审批"),
                ExcelColumn<DemoOrder>.Boolean("Approved", "已审核", row => row.Approved),
                ExcelColumn<DemoOrder>.Text("ApprovalText", "审核标记", row => row.Approved ? "√" : "×"));

            var rows = OrderRows();

            var options = new ExcelExportOptions
            {
                Engine = ExcelEngine.MiniExcel,
                FileName = "订单-MiniExcel.xlsx"
            };
            return await ExcelExporter.ExportAsync(rows, exportColumns, options, HttpContext.RequestAborted);
        }
    }
}
