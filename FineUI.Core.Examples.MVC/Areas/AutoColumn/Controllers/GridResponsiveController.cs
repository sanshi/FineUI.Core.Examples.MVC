using Microsoft.AspNetCore.Mvc;


namespace FineUI.Core.Examples.MVC.Areas.AutoColumn.Controllers
{
    [Area("AutoColumn")]
    public class GridResponsiveController : FineUI.Core.Examples.MVC.Controllers.BaseController
    {
        // 查看两个表格按各自宽度切换显示方式。
        public IActionResult Index()
        {
            return View();
        }


    }
}
