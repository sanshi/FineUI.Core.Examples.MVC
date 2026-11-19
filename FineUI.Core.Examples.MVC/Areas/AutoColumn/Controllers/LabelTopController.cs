using Microsoft.AspNetCore.Mvc;

namespace FineUI.Core.Examples.MVC.Areas.AutoColumn.Controllers
{
    [Area("AutoColumn")]
    public class LabelTopController : FineUI.Core.Examples.MVC.Controllers.BaseController
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
