using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Quanlinhahang.Data;
using Quanlinhahang.Models;

namespace Quanlinhahang.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class NhanViensController : Controller
    {
        private readonly QlnhContext _ctx;
        public NhanViensController(QlnhContext ctx) => _ctx = ctx;

        public async Task<IActionResult> Index()
        {
            var data = await _ctx.NhanViens
                .Include(n => n.TaiKhoan)
                .ToListAsync();
            return View(data);
        }

        public IActionResult Create() => View(new NhanVien { TrangThai = "Đang làm" });

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TaiKhoanID,HoTen,SoDienThoai,ChucVu,NgayVaoLam,TrangThai")] NhanVien model)
        {
            if (!ModelState.IsValid) return View(model);
            _ctx.NhanViens.Add(model);
            await _ctx.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var nv = await _ctx.NhanViens.FindAsync(id);
            if (nv == null) return NotFound();
            return View(nv);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("NhanVienID,TaiKhoanID,HoTen,SoDienThoai,ChucVu,NgayVaoLam,TrangThai")] NhanVien model)
        {
            if (id != model.NhanVienID) return BadRequest();
            if (!ModelState.IsValid) return View(model);
            _ctx.Entry(model).State = EntityState.Modified;
            await _ctx.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var nv = await _ctx.NhanViens.FindAsync(id);
            if (nv == null) return NotFound();
            _ctx.NhanViens.Remove(nv);
            await _ctx.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}