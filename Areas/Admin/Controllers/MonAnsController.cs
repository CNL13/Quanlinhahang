using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Quanlinhahang.Data;
using Quanlinhahang.Models;

namespace Quanlinhahang.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class MonAnsController : Controller
    {
        private readonly QlnhContext _ctx;
        private readonly IWebHostEnvironment _env;

        public MonAnsController(QlnhContext ctx, IWebHostEnvironment env)
        {
            _ctx = ctx;
            _env = env;
        }

        // Danh sách món ăn
        public async Task<IActionResult> Index(int? danhMucId, string? q)
        {
            ViewBag.DanhMucs = await _ctx.DanhMucMons.OrderBy(x => x.TenDanhMuc).ToListAsync();

            var query = _ctx.MonAns.Include(m => m.DanhMuc).AsQueryable();

            if (danhMucId.HasValue)
                query = query.Where(m => m.DanhMucID == danhMucId);

            if (!string.IsNullOrWhiteSpace(q))
                query = query.Where(m => m.TenMon.Contains(q));

            var data = await query.OrderByDescending(m => m.MonAnID).ToListAsync();
            return View(data);
        }

        // GET: thêm
        public async Task<IActionResult> Create()
        {
            ViewBag.DanhMucs = await _ctx.DanhMucMons.OrderBy(x => x.TenDanhMuc).ToListAsync();
            return View();
        }

        // POST: thêm
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("DanhMucID,TenMon,MoTa,DonGia,LoaiMon,TrangThai")] MonAn model, IFormFile? image)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.DanhMucs = await _ctx.DanhMucMons.ToListAsync();
                return View(model);
            }

            // upload ảnh
            if (image != null && image.Length > 0)
            {
                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(image.FileName)}";
                var savePath = Path.Combine(_env.WebRootPath, "uploads", "monan", fileName);
                using (var stream = System.IO.File.Create(savePath))
                    await image.CopyToAsync(stream);
                model.HinhAnhURL = $"/uploads/monan/{fileName}";
            }

            _ctx.MonAns.Add(model);
            await _ctx.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: sửa
        public async Task<IActionResult> Edit(int id)
        {
            var mon = await _ctx.MonAns.FindAsync(id);
            if (mon == null) return NotFound();
            ViewBag.DanhMucs = await _ctx.DanhMucMons.OrderBy(x => x.TenDanhMuc).ToListAsync();
            return View(mon);
        }

        // POST: sửa
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MonAnID,DanhMucID,TenMon,MoTa,DonGia,LoaiMon,TrangThai,HinhAnhURL")] MonAn model, IFormFile? image)
        {
            if (id != model.MonAnID) return NotFound();
            if (!ModelState.IsValid)
            {
                ViewBag.DanhMucs = await _ctx.DanhMucMons.ToListAsync();
                return View(model);
            }

            var mon = await _ctx.MonAns.FindAsync(id);
            if (mon == null) return NotFound();

            mon.DanhMucID = model.DanhMucID;
            mon.TenMon = model.TenMon;
            mon.MoTa = model.MoTa;
            mon.DonGia = model.DonGia;
            mon.LoaiMon = model.LoaiMon;
            mon.TrangThai = model.TrangThai;

            if (image != null && image.Length > 0)
            {
                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(image.FileName)}";
                var savePath = Path.Combine(_env.WebRootPath, "uploads", "monan", fileName);
                using (var stream = System.IO.File.Create(savePath))
                    await image.CopyToAsync(stream);
                mon.HinhAnhURL = $"/uploads/monan/{fileName}";
            }

            await _ctx.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // Xóa
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var mon = await _ctx.MonAns.FindAsync(id);
            if (mon == null) return NotFound();
            _ctx.MonAns.Remove(mon);
            await _ctx.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
