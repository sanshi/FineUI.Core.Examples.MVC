using Microsoft.AspNetCore.Mvc;

namespace FineUI.Core.Examples.MVC.Areas.AutoColumn.Controllers
{
    [Area("AutoColumn")]
    public class FormController : FineUI.Core.Examples.MVC.Controllers.BaseController
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult btnSubmitForm1_Click()
        {
            ShowNotify("表单 1 验证通过。");
            return UIHelper.Result();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult btnSubmitForm2_Click()
        {
            ShowNotify("表单 2 验证通过。");
            return UIHelper.Result();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult btnSubmitForm3_Click()
        {
            ShowNotify("表单 3 验证通过。");
            return UIHelper.Result();
        }
    }
}
