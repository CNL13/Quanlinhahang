using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Quanlinhahang.Data;
using Quanlinhahang.Models;

namespace Quanlinhahang.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class HoaDonsController : Controller
    {
        private readonly QlnhContext _ctx;
        public HoaDonsController(QlnhContext ctx) => _ctx = ctx;

        // Danh sách hóa đơn + lọc trạng thái
        public async Task<IActionResult> Index(string? status)
        {
            var query = _ctx.HoaDons
                .Include(h => h.DatBan).ThenInclude(db => db.KhachHang)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(status))
                query = query.Where(h => h.TrangThaiThanhToan == status);

            var list = await query.OrderByDescending(h => h.NgayLap).ToListAsync();
            ViewBag.Status = status;
            return View(list);
        }

        // Sửa VAT và Loại dịch vụ
        public async Task<IActionResult> Edit(int id)
        {
            var hd = await _ctx.HoaDons.FindAsync(id);
            if (hd == null) return NotFound();
            return View(hd);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("HoaDonID,VAT,LoaiDichVu")] HoaDon model)
        {
            if (id != model.HoaDonID) return BadRequest();
            var hd = await _ctx.HoaDons.FindAsync(id);
            if (hd == null) return NotFound();
            hd.VAT = model.VAT;
            hd.LoaiDichVu = model.LoaiDichVu;
            await _ctx.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // Đánh dấu thanh toán
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkPaid(int id)
        {
            var hd = await _ctx.HoaDons.FindAsync(id);
            if (hd == null) return NotFound();
            hd.TrangThaiThanhToan = "Đã thanh toán";
            await _ctx.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkUnpaid(int id)
        {
            var hd = await _ctx.HoaDons.FindAsync(id);
            if (hd == null) return NotFound();
            hd.TrangThaiThanhToan = "Chưa thanh toán";
            await _ctx.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}