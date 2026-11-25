using Microsoft.AspNetCore.Mvc;

namespace FineUI.Core.Examples.MVC.Areas.Form.Controllers
{
    [Area("Form")]
    public class CheckBoxListItemRendererController : FineUI.Core.Examples.MVC.Controllers.BaseController
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult btnReadSelection_Click(string[] selected)
        {
            string value = string.Join(", ", selected ?? System.Array.Empty<string>());
            UIHelper.Label("labResult").Text("选中值：" + (string.IsNullOrEmpty(value) ? "无" : value));
            return UIHelper.Result();
        }
    }
}
