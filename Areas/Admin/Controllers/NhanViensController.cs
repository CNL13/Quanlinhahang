using System;
using System.Linq;
using System.Threading.Tasks;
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
            var data = await _ctx.NhanViens.AsNoTracking().ToListAsync();
            return View(data);
        }

        // GET: /Admin/NhanViens/Create
        public IActionResult Create()
        {
            var nv = new NhanVien
            {
                // ⛳️ Đổi DateTime.Today -> DateOnly.FromDateTime(...)
                NgayVaoLam = DateOnly.FromDateTime(DateTime.Today),
                TrangThai = "Đang làm"
            };
            return View(nv);
        }

        // POST: /Admin/NhanViens/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("HoTen,SoDienThoai,ChucVu,NgayVaoLam,TrangThai")] NhanVien nv)
        {
            if (!ModelState.IsValid) return View(nv);
            _ctx.NhanViens.Add(nv);
            await _ctx.SaveChangesAsync();
            TempData["ok"] = "Đã thêm nhân viên.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Admin/NhanViens/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var nv = await _ctx.NhanViens.FindAsync(id);
            if (nv == null) return NotFound();
            return View(nv);
        }

        // POST: /Admin/NhanViens/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("NhanVienID,HoTen,SoDienThoai,ChucVu,NgayVaoLam,TrangThai")] NhanVien nv)
        {
            if (id != nv.NhanVienID) return NotFound();
            if (!ModelState.IsValid) return View(nv);

            try
            {
                _ctx.Update(nv);
                await _ctx.SaveChangesAsync();
                TempData["ok"] = "Đã cập nhật nhân viên.";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _ctx.NhanViens.AnyAsync(x => x.NhanVienID == id)) return NotFound();
                throw;
            }
            return RedirectToAction(nameof(Index));
        }

        // POST: /Admin/NhanViens/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var nv = await _ctx.NhanViens.FindAsync(id);
            if (nv == null) return NotFound();
            _ctx.NhanViens.Remove(nv);
            await _ctx.SaveChangesAsync();
            TempData["ok"] = "Đã xóa nhân viên.";
            return RedirectToAction(nameof(Index));
        }
    }
}
