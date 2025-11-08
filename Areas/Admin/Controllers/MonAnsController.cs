using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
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
        private const string UploadRoot = "uploads";
        private const string MonDir = "monan";

        public MonAnsController(QlnhContext ctx, IWebHostEnvironment env)
        {
            _ctx = ctx;
            _env = env;
        }

        // GET: /Admin/MonAns
        public async Task<IActionResult> Index()
        {
            // Giữ nguyên view Index hiện có của bạn
            var data = await _ctx.MonAns
                .AsNoTracking()
                .ToListAsync();
            ViewBag.DanhMuc = await _ctx.DanhMucMons.AsNoTracking()
                .ToDictionaryAsync(x => x.DanhMucID, x => x.TenDanhMuc);
            return View(data);
        }

        // GET: /Admin/MonAns/Create
        public async Task<IActionResult> Create()
        {
            await LoadDanhMuc();
            return View(new MonAn { TrangThai = "Bán" });
        }

        // POST: /Admin/MonAns/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MonAn model, IFormFile? imageFile)
        {
            await LoadDanhMuc();

            if (!ModelState.IsValid) return View(model);

            if (imageFile != null && imageFile.Length > 0)
            {
                model.HinhAnhURL = await SaveImage(imageFile);
            }

            _ctx.MonAns.Add(model);
            await _ctx.SaveChangesAsync();
            TempData["ok"] = "Đã thêm món.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Admin/MonAns/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var mon = await _ctx.MonAns.FindAsync(id);
            if (mon == null) return NotFound();

            await LoadDanhMuc();
            return View(mon);
        }

        // POST: /Admin/MonAns/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, MonAn model, IFormFile? imageFile)
        {
            if (id != model.MonAnID) return NotFound();

            await LoadDanhMuc();

            if (!ModelState.IsValid) return View(model);

            var db = await _ctx.MonAns.FirstOrDefaultAsync(x => x.MonAnID == id);
            if (db == null) return NotFound();

            db.TenMon = model.TenMon;
            db.MoTa = model.MoTa;
            db.DonGia = model.DonGia;
            db.DanhMucID = model.DanhMucID;
            db.LoaiMon = model.LoaiMon;
            db.TrangThai = model.TrangThai;

            if (imageFile != null && imageFile.Length > 0)
            {
                // xóa ảnh cũ nếu có
                DeleteImage(db.HinhAnhURL);
                db.HinhAnhURL = await SaveImage(imageFile);
            }

            await _ctx.SaveChangesAsync();
            TempData["ok"] = "Đã cập nhật món.";
            return RedirectToAction(nameof(Index));
        }

        // POST: /Admin/MonAns/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var mon = await _ctx.MonAns.FindAsync(id);
            if (mon == null) return NotFound();

            try
            {
                DeleteImage(mon.HinhAnhURL);
                _ctx.MonAns.Remove(mon);
                await _ctx.SaveChangesAsync();
                TempData["ok"] = "Đã xóa món.";
            }
            catch (DbUpdateException)
            {
                // Nếu bị khóa bởi CTHD, chuyển trạng thái thay vì xóa cứng
                mon.TrangThai = "Ngừng bán";
                _ctx.Update(mon);
                await _ctx.SaveChangesAsync();
                TempData["ok"] = "Món đang được tham chiếu, đã chuyển sang 'Ngừng bán'.";
            }

            return RedirectToAction(nameof(Index));
        }

        // ===== helpers =====
        private async Task LoadDanhMuc()
        {
            ViewBag.DanhMucList = new SelectList(
                await _ctx.DanhMucMons.AsNoTracking().ToListAsync(),
                "DanhMucID", "TenDanhMuc");
        }

        private async Task<string> SaveImage(IFormFile file)
        {
            var ext = Path.GetExtension(file.FileName);
            var name = $"{Guid.NewGuid():N}{ext}";
            var folder = Path.Combine(_env.WebRootPath, UploadRoot, MonDir);
            Directory.CreateDirectory(folder);
            var fullPath = Path.Combine(folder, name);

            // giới hạn ~5MB
            if (file.Length > 5 * 1024 * 1024)
                throw new InvalidOperationException("Ảnh quá lớn (>5MB).");

            using (var fs = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(fs);
            }
            // URL trả về dạng /uploads/monan/xxx.jpg
            return "/" + Path.Combine(UploadRoot, MonDir, name).Replace("\\", "/");
        }

        private void DeleteImage(string? url)
        {
            if (string.IsNullOrWhiteSpace(url)) return;
            var localPath = url.TrimStart('/').Replace("/", Path.DirectorySeparatorChar.ToString());
            var full = Path.Combine(_env.WebRootPath, localPath);
            if (System.IO.File.Exists(full))
                System.IO.File.Delete(full);
        }
    }
}
