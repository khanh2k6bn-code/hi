using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace WebAppVinamilk.Areas.User.Controllers
{
    [Area("User")]
    public class UserBaseController : Controller
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var quyen = HttpContext.Session.GetString("Quyen");
            if (quyen != "BanHang" && quyen != "Kho" && quyen != "Admin")
            {
                context.Result = new RedirectToActionResult("Login", "Account", new { area = "" });
                return;
            }
            base.OnActionExecuting(context);
        }
    }
}
