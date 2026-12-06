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
            var exportColumns = ExcelExportColumns<DemoOrder>.Create(
                PhoneColumn(),
                ExcelColumn<DemoOrder>.Text("Status", GetDisplayName(nameof(DemoOrder.Status)), row => row.Approved ? "已完成" : "待审批"),
                ExcelColumn<DemoOrder>.Boolean("Approved", GetDisplayName(nameof(DemoOrder.Approved)), row => row.Approved),
                ExcelColumn<DemoOrder>.Text("ApprovalText", GetDisplayName(nameof(DemoOrder.ApprovalText)), row => row.ApprovalText));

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
