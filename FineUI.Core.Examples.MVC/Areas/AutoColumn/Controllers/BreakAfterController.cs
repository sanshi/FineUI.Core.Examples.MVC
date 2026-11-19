using Microsoft.AspNetCore.Mvc;

namespace FineUI.Core.Examples.MVC.Areas.AutoColumn.Controllers
{
    [Area("AutoColumn")]
    public class BreakAfterController : FineUI.Core.Examples.MVC.Controllers.BaseController
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
