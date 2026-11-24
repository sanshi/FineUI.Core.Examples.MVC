using Microsoft.AspNetCore.Mvc;

namespace FineUI.Core.Examples.MVC.Areas.DropDownList.Controllers
{
    [Area("DropDownList")]
    public class AutoCompleteMultiValuesRemoteController : FineUI.Core.Examples.MVC.Controllers.BaseController
    {
        // GET: DropDownList/AutoCompleteMultiValuesRemote
        public IActionResult Index()
        {
            return View();
        }
    }
}
