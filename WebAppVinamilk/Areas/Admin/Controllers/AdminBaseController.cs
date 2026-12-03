using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace WebAppVinamilk.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AdminBaseController : Controller
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var quyen = HttpContext.Session.GetString("Quyen");
            if (quyen != "Admin")
            {
                TempData["Error"] = "Bạn không có quyền truy cập khu vực Quản trị (Admin).";
                context.Result = new RedirectToActionResult("Login", "Account", new { area = "" });
                return;
            }
            base.OnActionExecuting(context);
        }
    }
}
