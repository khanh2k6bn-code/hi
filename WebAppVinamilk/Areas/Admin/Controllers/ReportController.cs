using Microsoft.AspNetCore.Mvc;
using WebAppVinamilk.Services;

namespace WebAppVinamilk.Areas.Admin.Controllers
{
    public class ReportController : AdminBaseController
    {
        private readonly IThongKeService _thongKeService;
        public ReportController(IThongKeService thongKeService) => _thongKeService = thongKeService;

        public async Task<IActionResult> Index(DateTime? tuNgay, DateTime? denNgay)
        {
            DateTime start = tuNgay ?? new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            DateTime end = denNgay ?? DateTime.Today;
            var vm = await _thongKeService.LayBaoCaoThongKeAsync(start, end);
            return View(vm);
        }
    }
}
