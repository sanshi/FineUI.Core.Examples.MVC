using Microsoft.AspNetCore.Mvc;
using static ExcelExportExamples.ExcelExampleData;

namespace FineUI.Core.Examples.MVC.Areas.GridExport.Controllers
{
    [Area("GridExport")]
    [Route("GridExport/ExistingFile")]
    public sealed class ExistingFileController : FineUI.Core.Examples.MVC.Controllers.BaseController
    {
        [HttpGet]
        public IActionResult Index() => View();

        [HttpPost("Download")]
        [ValidateAntiForgeryToken]
        public IActionResult Download()
        {
            var stream = System.IO.File.OpenRead(ResourcePath(HttpContext, "res/menu.xml"));
            return File(stream, "text/xml", "示例菜单.xml");
        }
    }
}
