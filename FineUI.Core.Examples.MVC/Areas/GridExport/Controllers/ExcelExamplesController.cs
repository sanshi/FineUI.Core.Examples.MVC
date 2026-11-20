using System.Threading.Tasks;
using ExcelExportExamples;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;

namespace FineUI.Core.Examples.MVC.Areas.GridExport.Controllers
{
    [Area("GridExport")]
    public sealed class ExcelExamplesController : FineUI.Core.Examples.MVC.Controllers.BaseController
    {
        private readonly IWebHostEnvironment _environment;

        public ExcelExamplesController(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        [HttpGet("GridExport/BasicMiniExcel")]
        public IActionResult BasicMiniExcel() => Example(nameof(BasicMiniExcel));

        [HttpGet("GridExport/BasicClosedXml")]
        public IActionResult BasicClosedXml() => Example(nameof(BasicClosedXml));

        [HttpGet("GridExport/EngineComparison")]
        public IActionResult EngineComparison() => Example(nameof(EngineComparison));

        [HttpGet("GridExport/TextIdentifiers")]
        public IActionResult TextIdentifiers() => Example(nameof(TextIdentifiers));

        [HttpGet("GridExport/NumbersAndDates")]
        public IActionResult NumbersAndDates() => Example(nameof(NumbersAndDates));

        [HttpGet("GridExport/ValueConversion")]
        public IActionResult ValueConversion() => Example(nameof(ValueConversion));

        [HttpGet("GridExport/CurrentPageAndAll")]
        public IActionResult CurrentPageAndAll() => Example(nameof(CurrentPageAndAll));

        [HttpGet("GridExport/QueryAndSort")]
        public IActionResult QueryAndSort() => Example(nameof(QueryAndSort));

        [HttpGet("GridExport/ColumnOrder")]
        public IActionResult ColumnOrder() => Example(nameof(ColumnOrder));

        [HttpGet("GridExport/ColumnVisibility")]
        public IActionResult ColumnVisibility() => Example(nameof(ColumnVisibility));

        [HttpGet("GridExport/SelectColumns")]
        public IActionResult SelectColumns() => Example(nameof(SelectColumns));

        [HttpGet("GridExport/ColumnTitles")]
        public IActionResult ColumnTitles() => Example(nameof(ColumnTitles));

        [HttpGet("GridExport/Privacy")]
        public IActionResult Privacy() => Example(nameof(Privacy));

        [HttpGet("GridExport/ColumnPermissions")]
        public IActionResult ColumnPermissions() => Example(nameof(ColumnPermissions));

        [HttpGet("GridExport/NativeInputs")]
        public IActionResult NativeInputs() => Example(nameof(NativeInputs));

        [HttpGet("GridExport/EditedRows")]
        public IActionResult EditedRows() => Example(nameof(EditedRows));

        [HttpGet("GridExport/RowCommand")]
        public IActionResult RowCommand() => Example(nameof(RowCommand));

        [HttpGet("GridExport/RowDoubleClick")]
        public IActionResult RowDoubleClick() => Example(nameof(RowDoubleClick));

        [HttpGet("GridExport/GroupHeaders")]
        public IActionResult GroupHeaders() => Example(nameof(GroupHeaders));

        [HttpGet("GridExport/Images")]
        public IActionResult Images() => Example(nameof(Images));

        [HttpGet("GridExport/StudentGroupHeaders")]
        public IActionResult StudentGroupHeaders() => Example(nameof(StudentGroupHeaders));

        [HttpGet("GridExport/StudentImages")]
        public IActionResult StudentImages() => Example(nameof(StudentImages));

        [HttpGet("GridExport/EmptyValues")]
        public IActionResult EmptyValues() => Example(nameof(EmptyValues));

        [HttpGet("GridExport/ExistingFile")]
        public IActionResult ExistingFile() => Example(nameof(ExistingFile));

        [HttpGet("GridExport/ExportLimits")]
        public IActionResult ExportLimits() => Example(nameof(ExportLimits));

        [HttpGet("GridExport/SafeText")]
        public IActionResult SafeText() => Example(nameof(SafeText));

        [HttpGet("GridExport/Cancellation")]
        public IActionResult Cancellation() => Example(nameof(Cancellation));

        [HttpGet("GridExport/RowNumbers")]
        public IActionResult RowNumbers() => Example(nameof(RowNumbers));

        [HttpGet("GridExport/DataTable")]
        public IActionResult DataTable() => Example(nameof(DataTable));

        [HttpPost("GridExport/Download")]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> Download([FromForm] DemoRequest request)
        {
            if (!ModelState.IsValid)
            {
                return Task.FromResult<IActionResult>(BadRequest(new ValidationProblemDetails(ModelState)));
            }

            return ExcelExportDemo.DownloadAsync(request, _environment.WebRootPath, HttpContext.RequestAborted);
        }

        private IActionResult Example(string name) => View($"~/Areas/GridExport/Views/{name}/Index.cshtml");
    }
}
