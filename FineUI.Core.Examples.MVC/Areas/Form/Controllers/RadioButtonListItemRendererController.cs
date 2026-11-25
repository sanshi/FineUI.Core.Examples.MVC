using Microsoft.AspNetCore.Mvc;

namespace FineUI.Core.Examples.MVC.Areas.Form.Controllers
{
    [Area("Form")]
    public class RadioButtonListItemRendererController : FineUI.Core.Examples.MVC.Controllers.BaseController
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult btnReadSelection_Click(string selected)
        {
            string value = selected;
            UIHelper.Label("labResult").Text("选中值：" + (string.IsNullOrEmpty(value) ? "无" : value));
            return UIHelper.Result();
        }
    }
}
