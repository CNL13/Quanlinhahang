using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using Quanlinhahang.Data;

namespace Quanlinhahang.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ThongKeController : Controller
    {
        private readonly QlnhContext _ctx;
        public ThongKeController(QlnhContext ctx) => _ctx = ctx;

        public IActionResult Index() => View();

        [HttpGet]
        [HttpGet]
        public async Task<IActionResult> CustomerAccountPercent()
        {
            var total = await _ctx.KhachHangs.CountAsync();

            // Tạm coi "có tài khoản" là có Email trùng với Email trong bảng TaiKhoan
            var haveAccount = await _ctx.KhachHangs
                .Where(k => k.Email != null && _ctx.TaiKhoans.Any(t => t.Email == k.Email))
                .Select(k => k.KhachHangID)
                .Distinct()
                .CountAsync();

            var percent = total == 0 ? 0 : (haveAccount * 100.0 / total);
            return Json(new { totalKH = total, coTaiKhoan = haveAccount, percent = Math.Round(percent, 2) });
        }


        [HttpGet]
        public async Task<IActionResult> RevenueLast12Months()
        {
            var data = await _ctx.HoaDons
                .Where(h => h.TrangThaiThanhToan == "Đã thanh toán")
                .GroupBy(h => new { h.NgayLap.Year, h.NgayLap.Month })
                .Select(g => new {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    Total = g.Sum(x => x.TongTien)
                })
                .ToListAsync();

            var points = new List<object>();
            for (int i = 0; i < 12; i++)
            {
                var d = DateTime.Today.AddMonths(-11 + i);
                var found = data.FirstOrDefault(x => x.Year == d.Year && x.Month == d.Month);
                points.Add(new { label = $"{d:MM/yyyy}", value = found?.Total ?? 0 });
            }
            return Json(points);
        }

        [HttpGet]
        public async Task<IActionResult> CustomerUsedAccountPercent()
        {
            var totalKH = await _ctx.KhachHangs.CountAsync();
            var khDaMua = await _ctx.HoaDons
                .Include(h => h.DatBan)
                .Where(h => h.DatBan != null)
                .Select(h => h.DatBan.KhachHangID)
                .Distinct()
                .CountAsync();

            var percent = totalKH == 0 ? 0 : (khDaMua * 100.0 / totalKH);
            return Json(new { totalKH, khDaMua, percent = Math.Round(percent, 2) });
        }
    }
}
